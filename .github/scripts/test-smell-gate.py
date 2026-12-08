# Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
# Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
"""Test smell gate of a pull request, for test-smell-gate.yml.

Fails when a PR adds a test smell to a test file: a skipped, ignored or commented-out test, a Skip call, a
Thread.Sleep or a Task.Delay, or a test method without an assertion. Only added lines are checked, so a smell that is
already on the base branch is never reported. Standard library only, so it runs on any runner and locally:
  python3 .github/scripts/test-smell-gate.py --base <base sha> --head <head sha>
"""

import argparse
import os
import re
import subprocess
import sys
from collections import namedtuple

# A test file: a .cs file in a directory whose name ends with Tests, or under tests/
TEST_DIRECTORY = re.compile(r"(^|/)[^/]*Tests(/|$)")
# A test attribute whose method must assert ([Property] is left out: FsCheck properties return their verdict)
ATTRIBUTE = re.compile(r"^\s*\[\s*(Fact|Theory|SkippableFact|SkippableTheory)\b")
HUNK = re.compile(r"^@@ -\d+(?:,\d+)? \+(\d+)(?:,\d+)? @@")
ASSERTIONS = ("Assert.", ".Should", "Throws")

# Rule id, the added line it fails on, and the rule's name in plain words for the annotation
RULES = (
    ("SKIP", re.compile(r"\[\s*(Fact|Theory|SkippableFact|SkippableTheory|Property)\s*\([^\]]*\bSkip\s*="),
     "Skip parameter added to a test"),
    ("SKIPCALL", re.compile(r"\bSkip\.(If|IfNot|Unless|When)\s*\("), "Skip call added in a test"),
    ("IGNORE", re.compile(r"\[\s*Ignore\b"), "Ignore attribute added to a test"),
    ("COMMENTED", re.compile(r"^\s*//\s*\[\s*(Fact|Theory|SkippableFact|SkippableTheory|Property)\b"),
     "Commented-out test attribute added"),
    ("SLEEP", re.compile(r"\bThread\.Sleep\s*\("), "Thread.Sleep added in a test"),
    ("DELAY", re.compile(r"\bTask\.Delay\s*\("), "Task.Delay added in a test"),
)
NOASSERT = ("NOASSERT", "Test method added without an assertion")

Finding = namedtuple("Finding", "path number rule text message")


def is_test_file(path):
    """Whether a repo path is a test file, the only kind of file the gate checks."""
    if not path.endswith(".cs"):
        return False
    return path.startswith("tests/") or TEST_DIRECTORY.search(path.rpartition("/")[0]) is not None


def git(*arguments):
    """The git command's completed process, with its output decoded as UTF-8."""
    return subprocess.run(("git",) + arguments, capture_output=True, text=True, encoding="utf-8", errors="replace")


def parse_diff(diff):
    """Added lines of a unified diff as (path, new line number, text)."""
    added = []
    path = None
    number = 0
    in_hunk = False
    for line in diff.splitlines():
        if line.startswith("diff --git "):
            path, in_hunk = None, False
        elif line.startswith("+++ "):
            name = line[4:].strip()
            path = None if name == "/dev/null" else name[2:] if name.startswith("b/") else name
        elif line.startswith("@@"):
            match = HUNK.match(line)
            in_hunk = match is not None
            number = int(match.group(1)) if match else 0
        elif in_hunk and path is not None and not line.startswith("\\"):
            if line.startswith("+"):
                added.append((path, number, line[1:]))
                number += 1
            elif not line.startswith("-"):
                number += 1
    return added


def uncommented(text):
    """The text with string and character literals and comments replaced by spaces, of the same length."""
    characters = list(text)
    index, length = 0, len(text)
    while index < length:
        character = text[index]
        if character in "\"'":
            verbatim = character == '"' and index > 0 and text[index - 1] == "@"
            end = index + 1
            if verbatim:
                # In a C# verbatim string (@"..."), a backslash is literal and "" is an escaped quote.
                while end < length:
                    if text[end] == '"':
                        if text.startswith('""', end):
                            end += 2
                            continue
                        break
                    end += 1
            else:
                while end < length and text[end] != character:
                    end += 2 if text[end] == "\\" else 1
            end = min(end + 1, length)
        elif text.startswith("//", index):
            end = text.find("\n", index)
            end = length if end < 0 else end
        elif text.startswith("/*", index):
            end = text.find("*/", index + 2)
            end = length if end < 0 else end + 2
        else:
            index += 1
            continue
        characters[index:end] = " " * (end - index)
        index = end
    return "".join(characters)


def method_body(lines, declaration):
    """The body of the method declared on lines[declaration], from its first brace to the matching one, or the text
    of an expression body up to its first semicolon."""
    text = "\n".join(lines[declaration:])
    clean = uncommented(text)
    brace = clean.find("{")
    arrow = clean.find("=>")
    if brace >= 0 and (arrow < 0 or brace < arrow):
        depth = 0
        for index in range(brace, len(clean)):
            if clean[index] == "{":
                depth += 1
            elif clean[index] == "}":
                depth -= 1
                if depth == 0:
                    return text[brace + 1:index]
        return text[brace + 1:]
    if arrow >= 0:
        depth = 0
        for index in range(arrow + 2, len(clean)):
            if clean[index] in "([{":
                depth += 1
            elif clean[index] in ")]}":
                depth = max(depth - 1, 0)
            elif clean[index] == ";" and depth == 0:
                return text[arrow + 2:index]
        return text[arrow + 2:]
    return ""


def missing_assertion(lines, attribute):
    """Whether the method declared on or after lines[attribute] has no assertion."""
    # The declaration can share the attribute's line: [Fact] public void Method() { ... }
    remainder = lines[attribute]
    while remainder.lstrip().startswith("["):
        close = remainder.find("]")
        if close < 0:
            break
        remainder = remainder[close + 1:]
    declaration = attribute if "(" in remainder else None
    if declaration is None:
        for index in range(attribute + 1, len(lines)):
            if "(" in lines[index] and not lines[index].lstrip().startswith("["):
                declaration = index
                break
    if declaration is None:
        return True
    # A commented-out Assert is not an assertion.
    body = uncommented(method_body(lines, declaration))
    return not any(assertion in body for assertion in ASSERTIONS)


def summary_markdown(findings):
    """The step summary of the findings, as a Markdown table."""
    if not findings:
        return "No test smells added.\n"
    rows = ["| File | Line | Rule | Code |", "| --- | ---: | --- | --- |"]
    for finding in findings:
        shown = finding.text.replace("|", "\\|").replace("`", "'")
        rows.append(f"| {finding.path} | {finding.number} | {finding.rule} | `{shown}` |")
    return "\n".join(rows) + "\n"


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--base", required=True, help="base commit of the pull request")
    parser.add_argument("--head", required=True, help="head commit of the pull request")
    args = parser.parse_args(argv)

    diff = git("diff", "--unified=0", "--no-color", f"{args.base}...{args.head}", "--", "*.cs")
    if diff.returncode != 0:
        sys.stderr.write(diff.stderr)
        return 2

    findings = []
    heads = {}
    for path, number, text in parse_diff(diff.stdout):
        if not is_test_file(path):
            continue
        for rule, pattern, message in RULES:
            if pattern.search(text):
                findings.append(Finding(path, number, rule, text.strip(), message))
        if ATTRIBUTE.match(text):
            if path not in heads:
                shown = git("show", f"{args.head}:{path}")
                if shown.returncode != 0:
                    sys.stderr.write(shown.stderr)
                    return 2
                heads[path] = shown.stdout.splitlines()
            if missing_assertion(heads[path], number - 1):
                findings.append(Finding(path, number, NOASSERT[0], text.strip(), NOASSERT[1]))

    for finding in findings:
        print(f"{finding.path}:{finding.number}: {finding.rule}: {finding.text}")
        print(f"::error file={finding.path},line={finding.number},title={finding.rule}::{finding.message}")
    if os.environ.get("GITHUB_STEP_SUMMARY"):
        with open(os.environ["GITHUB_STEP_SUMMARY"], "a", encoding="utf-8") as summary:
            summary.write(summary_markdown(findings))
    return 1 if findings else 0


if __name__ == "__main__":
    sys.exit(main())
