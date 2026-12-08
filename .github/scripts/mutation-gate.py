# Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
# Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
"""Mutation gate of a pull request, for mutation-gate.yml.

plan writes the production files a PR changes in the projects of .github/mutation-map.json, with the lines it adds,
as Stryker mutation patterns. check fails when a mutant Stryker reports on those lines survived or no test covered it.

  python3 .github/scripts/mutation-gate.py plan --base <sha> --head <sha> --out plan.json
  python3 .github/scripts/mutation-gate.py check --report-dir <dir>

Standard library only, so it runs on any runner and locally.
"""

import argparse
import json
import os
import re
import subprocess
import sys

MAP = ".github/mutation-map.json"
# A directory of tests, such as "Tests" or "Stride.Core.Tests"
TEST_DIRECTORY = re.compile(r".*Tests$")
FAILING = {"Survived", "NoCoverage"}
HUNK = re.compile(r"^@@ -\d+(?:,\d+)? \+(\d+)(?:,(\d+))? @@")
NOT_PRODUCTION = (".Designer.cs", ".g.cs")


def repo_root():
    """The root of the checkout the command runs in."""
    result = subprocess.run(["git", "rev-parse", "--show-toplevel"], check=True, capture_output=True, text=True)
    return result.stdout.strip()


def load_map(root):
    with open(os.path.join(root, MAP), encoding="utf-8") as file:
        return json.load(file)


def is_production(path):
    """Whether a repo path is production code: not in a directory of tests, not designer-generated."""
    if any(TEST_DIRECTORY.match(directory) for directory in path.split("/")[:-1]):
        return False
    return not path.endswith(NOT_PRODUCTION)


def added_lines(base, head, root):
    """New-file line numbers of each file the diff adds lines to, with the file's repo path."""
    # No context: the hunk header alone gives the added lines
    result = subprocess.run(
        ["git", "diff", "--unified=0", "--no-color", f"{base}...{head}", "--", "*.cs"],
        cwd=root, check=True, capture_output=True, text=True, encoding="utf-8", errors="replace")
    added = {}
    file = None
    for line in result.stdout.splitlines():
        if line.startswith("diff --git "):
            file = None
        elif line.startswith("+++ "):
            name = line[4:].strip().strip('"')
            file = name[2:] if name.startswith("b/") else None
        elif line.startswith("@@") and file is not None:
            match = HUNK.match(line)
            if match:
                first = int(match.group(1))
                count = int(match.group(2) or 1)
                if count:
                    added.setdefault(file, set()).update(range(first, first + count))
    return added


def ranges(numbers):
    """(first, last) ranges of sorted groups of consecutive line numbers."""
    result = []
    for number in sorted(numbers):
        if result and number == result[-1][1] + 1:
            result[-1][1] = number
        else:
            result.append([number, number])
    return result


def head_text(head, path, root):
    """The head version of a repo file, as text."""
    # utf-8-sig: Stryker parses the file without its byte order mark, so the mark must not shift the offsets
    result = subprocess.run(
        ["git", "show", f"{head}:{path}"],
        cwd=root, check=True, capture_output=True, text=True, encoding="utf-8-sig", errors="replace")
    return result.stdout


def line_starts(text):
    """0-based UTF-16 offset where each line begins, and the length of text in UTF-16 code units.

    Index i is the start of line i + 1. Roslyn counts UTF-16 code units, so a character outside the BMP takes two."""
    starts = [0]
    offset = 0
    for character in text:
        offset += 2 if ord(character) > 0xFFFF else 1
        if character == "\n":
            starts.append(offset)
    return starts, offset


def character_span(starts, length, first, last):
    """The 0-based [start, end) UTF-16 offsets of lines first..last (1-based), as Stryker reads {start..end}.

    Stryker.NET parses {start..end} as a Roslyn TextSpan.FromBounds(start, end): start is the first character and
    end is one past the last, so end is the start of the line after last (or the end of the file)."""
    start = starts[first - 1]
    end = starts[last] if last < len(starts) else length
    return start, end


def build_plan(base, head, root, mapping):
    """One entry per mapped directory that the PR changes, with Stryker mutate patterns for its changed lines."""
    added = added_lines(base, head, root)
    plan = []
    for prefix, entry in mapping.items():
        patterns = []
        for path in sorted(added):
            if not path.startswith(prefix) or not is_production(path):
                continue
            relative = os.path.relpath(path, os.path.dirname(entry["project"])).replace(os.sep, "/")
            text = head_text(head, path, root)
            starts, length = line_starts(text)
            for first, last in ranges(added[path]):
                start, end = character_span(starts, length, first, last)
                patterns.append(f"{relative}{{{start}..{end}}}")
        if patterns:
            plan.append({"project": entry["project"], "tests": entry["tests"], "mutate": patterns})
    return plan


def find_reports(directory):
    """The Stryker mutation-report.json files under directory, sorted."""
    reports = []
    for current, directories, files in os.walk(directory):
        directories.sort()
        reports += [os.path.join(current, name) for name in files if name == "mutation-report.json"]
    return sorted(reports)


def failing_mutants(reports):
    """The mutants of the given Stryker JSON reports that survived or that no test covered."""
    mutants = []
    for path in reports:
        with open(path, encoding="utf-8") as file:
            report = json.load(file)
        if "files" not in report:
            raise SystemExit(f"mutation-gate: {path} has no 'files' key; the Stryker report is malformed")
        for source, source_report in sorted(report["files"].items()):
            if "mutants" not in source_report:
                raise SystemExit(f"mutation-gate: {path} has no 'mutants' for {source}; the Stryker report is malformed")
            for mutant in source_report["mutants"]:
                if mutant.get("status") in FAILING:
                    mutants.append({
                        "file": source,
                        "line": mutant["location"]["start"]["line"],
                        "status": mutant["status"],
                        "mutator": mutant["mutatorName"],
                        "replacement": mutant["replacement"],
                    })
    return mutants


def describe(mutant):
    return (f"{mutant['file']}:{mutant['line']}: {mutant['status']}: "
            f"{mutant['mutator']} -> {mutant['replacement']}")


def cell(value):
    """A Markdown table cell: no pipe to end the cell, no line break to end the row."""
    return str(value).replace("|", "\\|").replace("\r", " ").replace("\n", " ")


def markdown(mutants):
    """The step summary: a table of the failing mutants, or the line that says there are none."""
    if not mutants:
        return "All mutants on changed lines were killed.\n"
    lines = ["| File | Line | Status | Mutator | Replacement |", "| --- | --: | --- | --- | --- |"]
    lines += [f"| {cell(m['file'])} | {m['line']} | {cell(m['status'])} | {cell(m['mutator'])} | "
              f"{cell(m['replacement'])} |" for m in mutants]
    return "\n".join(lines) + "\n"


def escape_data(text):
    """Text of a workflow command message, as GitHub reads it."""
    return str(text).replace("%", "%25").replace("\r", "%0D").replace("\n", "%0A")


def escape_property(text):
    """Text of a workflow command property, as GitHub reads it."""
    return escape_data(text).replace(":", "%3A").replace(",", "%2C")


def annotation(mutant):
    message = f"{mutant['status']}: {mutant['mutator']} -> {mutant['replacement']}"
    return (f"::error file={escape_property(mutant['file'])},line={mutant['line']}::"
            f"{escape_data(message)}")


def plan(args):
    root = repo_root()
    with open(args.out, "w", encoding="utf-8") as file:
        json.dump(build_plan(args.base, args.head, root, load_map(root)), file, indent=2)
        file.write("\n")
    return 0


def check(args):
    reports = find_reports(args.report_dir)
    # Open the plan unconditionally: a missing plan is a setup error, not a reason to skip the guard.
    with open(args.plan, encoding="utf-8") as file:
        planned = json.load(file)
    if planned and not reports:
        raise SystemExit(
            f"mutation-gate: the plan has {len(planned)} project(s) to mutate but no mutation-report.json "
            f"was found under {args.report_dir}; Stryker produced no report")
    mutants = failing_mutants(reports)
    for mutant in mutants:
        print(describe(mutant))
    summary = os.environ.get("GITHUB_STEP_SUMMARY")
    if summary:
        with open(summary, "a", encoding="utf-8") as file:
            file.write(markdown(mutants))
    for mutant in mutants:
        print(annotation(mutant))
    return 1 if mutants else 0


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    plan_parser = commands.add_parser("plan", help="write the files and lines to mutate")
    plan_parser.add_argument("--base", required=True, help="base commit of the pull request")
    plan_parser.add_argument("--head", required=True, help="head commit of the pull request")
    plan_parser.add_argument("--out", required=True, help="plan JSON to write")
    plan_parser.set_defaults(run=plan)
    check_parser = commands.add_parser("check", help="fail on the mutants no test killed")
    check_parser.add_argument("--report-dir", required=True, help="directory holding the Stryker JSON reports")
    check_parser.add_argument("--plan", default="plan.json",
                              help="the plan JSON, to fail when it is non-empty but produced no report (default plan.json)")
    check_parser.set_defaults(run=check)
    args = parser.parse_args(argv)
    return args.run(args)


if __name__ == "__main__":
    sys.exit(main())
