# Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
# Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
"""Plan and filter the test classes a pull request changes, for flaky-gate.yml.

plan: the test classes the PR adds or changes in the projects of the Simple Linux lane, which are the ones the gate
runs 20 times:
  python3 .github/scripts/flaky-gate.py plan --base <sha> --head <sha> --out plan.json
filter: the dotnet test --filter expression of one project of a plan:
  python3 .github/scripts/flaky-gate.py filter --plan plan.json --project <csproj>
count: the number of tests the run wrote to its trx, and a failure when it wrote none, because a --filter that
selects no test still exits 0:
  python3 .github/scripts/flaky-gate.py count --results <dir> --prefix run-1
Standard library only.
"""

import argparse
import json
import os
import posixpath
import re
import subprocess
from xml.etree import ElementTree

SLNF = "sources/Stride.Tests.Simple.Linux.slnf"

# A class declaration, a namespace, and the attributes that make a class hold tests (Fact covers SkippableFact).
CLASS = re.compile(r"\bclass\s+([A-Za-z_]\w*)")
NAMESPACE = re.compile(r"^\s*namespace\s+([\w.]+)\s*[;{]", re.MULTILINE)
TEST_ATTRIBUTE = re.compile(r"\[\s*(?:global::)?[\w.]*(?:Fact|Theory|Property)\b")


def git(*args):
    """The standard output of a git command, as text."""
    return subprocess.run(["git", *args], check=True, capture_output=True).stdout.decode("utf-8", "replace")


def lane_projects():
    """The repo paths of the projects of the Simple Linux lane."""
    with open(SLNF, encoding="utf-8-sig") as file:
        entries = json.load(file)["solution"]["projects"]
    # Each entry is relative to the solution it lists (sources/../Stride.slnx, i.e. the repo root), so a path
    # outside sources/ (for example tests/enduser/...) is kept as written.
    return {posixpath.normpath(entry.replace("\\", "/")) for entry in entries}


def project_of(path, projects):
    """The project the file belongs to when it is in the lane, else None: the csproj of the nearest folder, up from
    the file, that holds one."""
    directory = posixpath.dirname(path)
    while True:
        names = sorted(name for name in os.listdir(directory or ".") if name.endswith(".csproj"))
        if names:
            here = [posixpath.join(directory, name) if directory else name for name in names]
            return next((project for project in here if project in projects), None)
        if not directory:
            return None
        directory = posixpath.dirname(directory)


def mask(text):
    """The text with comments and the contents of strings and character literals blanked, so that their braces and
    words don't count. Line breaks and lengths stay."""
    masked = list(text)

    def blank(start, end):
        for position in range(start, min(end, len(text))):
            if masked[position] != "\n":
                masked[position] = " "

    length = len(text)
    position = 0
    while position < length:
        char = text[position]
        if text.startswith("//", position):
            end = text.find("\n", position)
            end = length if end < 0 else end
            blank(position, end)
            position = end
        elif text.startswith("/*", position):
            end = text.find("*/", position + 2)
            end = length if end < 0 else end + 2
            blank(position, end)
            position = end
        elif text.startswith('"""', position):
            quotes = len(text[position:]) - len(text[position:].lstrip('"'))
            end = text.find('"' * quotes, position + quotes)
            end = length if end < 0 else end + quotes
            blank(position, end)
            position = end
        elif char == '"':
            verbatim = position > 0 and text[position - 1] == "@"
            end = position + 1
            while end < length:
                if verbatim and text.startswith('""', end):
                    end += 2
                elif not verbatim and text[end] == "\\":
                    end += 2
                elif text[end] == '"':
                    end += 1
                    break
                else:
                    end += 1
            blank(position, end)
            position = end
        elif char == "'":
            end = position + 1
            while end < length:
                if text[end] == "\\":
                    end += 2
                elif text[end] in "'\n":
                    end += 1
                    break
                else:
                    end += 1
            blank(position, end)
            position = end
        else:
            position += 1
    return "".join(masked)


def declarations(masked):
    """(start, opening brace, closing brace, name) of every class with a body, in file order."""
    found = []
    for match in CLASS.finditer(masked):
        opening = masked.find("{", match.end())
        if opening < 0:
            continue
        depth = 0
        for position in range(opening, len(masked)):
            if masked[position] == "{":
                depth += 1
            elif masked[position] == "}":
                depth -= 1
                if depth == 0:
                    found.append((match.start(), opening, position, match.group(1)))
                    break
    return sorted(found, key=lambda declaration: declaration[0])


def test_classes(text):
    """The fully qualified names of the classes of the file that hold tests, a nested class named Outer+Inner.
    Sorted."""
    masked = mask(text)
    namespace = NAMESPACE.search(masked)
    prefix = namespace.group(1) + "." if namespace else ""
    names = set()
    enclosing = []
    for start, opening, closing, name in declarations(masked):
        while enclosing and enclosing[-1][0] < start:
            enclosing.pop()
        full = (enclosing[-1][1] + "+" if enclosing else "") + name
        enclosing.append((closing, full))
        if TEST_ATTRIBUTE.search(masked[start:closing]):
            names.add(prefix + full)
    return sorted(names)


def plan(base, head, out):
    """Writes the plan of the test classes the two commits change, and prints nothing."""
    projects = lane_projects()
    files = git("diff", "--name-only", "--diff-filter=AM", f"{base}...{head}", "--", "*.cs").split()
    by_project = {}
    for path in files:
        project = project_of(path, projects)
        if project is None:
            continue
        by_project.setdefault(project, set()).update(test_classes(git("show", f"{head}:{path}")))
    # A project whose changed files hold no test class has nothing to run.
    data = [{"project": project, "classes": sorted(classes)}
            for project, classes in sorted(by_project.items()) if classes]
    if os.path.dirname(out):
        os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, "w", encoding="utf-8") as file:
        json.dump(data, file, indent=1)
        file.write("\n")


def filter_expression(plan_path, project):
    """The dotnet test --filter expression of one project of a plan; fails when the project is not in the plan.
    Each name ends with a dot so that FooTests doesn't also select FooTestsExtra."""
    with open(plan_path, encoding="utf-8") as file:
        projects = json.load(file)
    entry = next((entry for entry in projects if entry["project"] == project), None)
    if entry is None:
        raise SystemExit(f"flaky-gate: project not in the plan: {project}")
    return "|".join(f"FullyQualifiedName~{name}." for name in entry["classes"])


def count(results, prefix):
    """Prints the number of tests the run recorded in its trx; fails when the run recorded none."""
    # The logger names its file after the prefix, and adds a suffix when it writes a second file to the folder.
    names = os.listdir(results) if os.path.isdir(results) else []
    trx_files = [os.path.join(results, name) for name in names
                 if re.fullmatch(re.escape(prefix) + r"(?:[_-].*)?\.trx", name)]
    if not trx_files:
        raise SystemExit(f"flaky-gate: no trx of {prefix} in {results}")
    trx = max(trx_files, key=os.path.getmtime)
    try:
        root = ElementTree.parse(trx).getroot()
    except ElementTree.ParseError as error:
        raise SystemExit(f"flaky-gate: cannot read {trx}: {error}")
    executed = [element for element in root.iter() if element.tag.rsplit("}", 1)[-1] == "UnitTestResult"]
    if not executed:
        raise SystemExit(f"flaky-gate: the filter selected no test in {trx}")
    print(len(executed))


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    plan_command = commands.add_parser("plan", help="the test classes the commits change, per project")
    plan_command.add_argument("--base", required=True)
    plan_command.add_argument("--head", required=True)
    plan_command.add_argument("--out", required=True)
    filter_command = commands.add_parser("filter", help="the dotnet test --filter expression of one project")
    filter_command.add_argument("--plan", required=True)
    filter_command.add_argument("--project", required=True)
    count_command = commands.add_parser("count", help="the number of tests a run recorded")
    count_command.add_argument("--results", required=True)
    count_command.add_argument("--prefix", required=True)
    args = parser.parse_args()
    if args.command == "plan":
        plan(args.base, args.head, args.out)
    elif args.command == "filter":
        print(filter_expression(args.plan, args.project))
    else:
        count(args.results, args.prefix)


if __name__ == "__main__":
    main()
