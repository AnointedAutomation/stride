# Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
# Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
"""Tests of mutation-gate.py."""

import json
import os
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parent.parent / "mutation-gate.py"

MAPPING = {
    "lib/Widget/": {"project": "lib/Widget/Widget.csproj", "tests": "lib/Widget.Tests/Widget.Tests.csproj"},
    "lib/Other/": {"project": "lib/Other/Other.csproj", "tests": "lib/Widget.Tests/Widget.Tests.csproj"},
}

BASE = {
    ".github/mutation-map.json": json.dumps(MAPPING, indent=2) + "\n",
    "lib/Widget/Widget.csproj": "<Project />\n",
    "lib/Widget/Widget.cs": (
        "using System;\n"
        "namespace Widget;\n"
        "\n"
        "public class Widget\n"
        "{\n"
        "    public int A() => 1;\n"
        "\n"
        "    public int B() => 2;\n"
        "    public int C() => 3;\n"
        "}\n"),
    "lib/Widget/Form.Designer.cs": "// form\n",
    "lib/Widget/Gen.g.cs": "// generated\n",
    "lib/Widget.Tests/Widget.Tests.csproj": "<Project />\n",
    "lib/Widget.Tests/WidgetTests.cs": "// test\n",
    "lib/Other/Other.cs": "// other\n",
    "src/Unmapped/Thing.cs": "// unmapped\n",
}

# Two added lines after line 2, one after line 8 of the base: new lines 3-4 and 11
CHANGED = {
    "lib/Widget/Widget.cs": (
        "using System;\n"
        "namespace Widget;\n"
        "// added\n"
        "// added\n"
        "\n"
        "public class Widget\n"
        "{\n"
        "    public int A() => 1;\n"
        "\n"
        "    public int B() => 2;\n"
        "    public int D() => 4;\n"
        "    public int C() => 3;\n"
        "}\n"),
    "lib/Widget/Tests/Helper.cs": "// test in a directory of tests\n",
    "lib/Widget/Form.Designer.cs": "// form, changed\n",
    "lib/Widget/Gen.g.cs": "// generated, changed\n",
    "lib/Widget.Tests/WidgetTests.cs": "// test, changed\n",
    "src/Unmapped/Thing.cs": "// unmapped, changed\n",
}


def git(directory, *arguments):
    """Run git in directory, and return its standard output."""
    result = subprocess.run(
        ["git", "-c", "user.name=Tests", "-c", "user.email=tests@example.com", *arguments],
        cwd=directory, check=True, capture_output=True, text=True)
    return result.stdout


def write(directory, path, text, encoding="utf-8"):
    file = Path(directory, path)
    file.parent.mkdir(parents=True, exist_ok=True)
    file.write_text(text, encoding=encoding)


def commit(directory, files, message):
    for path, text in files.items():
        write(directory, path, text)
    git(directory, "add", "-A")
    git(directory, "commit", "-q", "-m", message)
    return git(directory, "rev-parse", "HEAD").strip()


def mutant(status, line, mutator, replacement):
    return {
        "id": f"{line}-{status}",
        "mutatorName": mutator,
        "replacement": replacement,
        "status": status,
        "location": {"start": {"line": line, "column": 1}, "end": {"line": line, "column": 10}},
    }


def write_report(directory, files):
    with open(os.path.join(directory, "mutation-report.json"), "w", encoding="utf-8") as file:
        json.dump({"schemaVersion": "1", "files": files}, file)


class PlanTest(unittest.TestCase):
    def test_plan_mapped_production_files_only(self):
        with tempfile.TemporaryDirectory() as directory:
            git(directory, "init", "-q", "-b", "main")
            base = commit(directory, BASE, "base")
            head = commit(directory, CHANGED, "change")
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "plan", "--base", base, "--head", head, "--out", "plan.json"],
                cwd=directory, capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)
            with open(os.path.join(directory, "plan.json"), encoding="utf-8") as file:
                # Character offsets, not line numbers: Stryker reads {start..end} as a TextSpan.FromBounds.
                # Lines 3-4 are characters 32..50 of the head file, line 11 is characters 124..149.
                self.assertEqual(json.load(file), [{
                    "project": "lib/Widget/Widget.csproj",
                    "tests": "lib/Widget.Tests/Widget.Tests.csproj",
                    "mutate": ["Widget.cs{32..50}", "Widget.cs{124..149}"],
                }])

    def test_plan_offsets_strip_the_byte_order_mark_and_count_utf16(self):
        head_text = (
            "namespace Widget;\n"
            "\n"
            "// 😀\n"
            "public class Unicode\n"
            "{\n"
            "    public int A() => 1;\n"
            "    public int B() => 2;\n"
            "}\n")
        base_text = head_text.replace("    public int B() => 2;\n", "")
        with tempfile.TemporaryDirectory() as directory:
            git(directory, "init", "-q", "-b", "main")
            base = commit(directory, {**BASE, "lib/Widget/Unicode.cs": base_text}, "base")
            # utf-8-sig: both versions start with a byte order mark, like many tracked .cs files
            write(directory, "lib/Widget/Unicode.cs", base_text, encoding="utf-8-sig")
            git(directory, "add", "-A")
            git(directory, "commit", "-q", "--amend", "--no-edit")
            base = git(directory, "rev-parse", "HEAD").strip()
            write(directory, "lib/Widget/Unicode.cs", head_text, encoding="utf-8-sig")
            git(directory, "add", "-A")
            git(directory, "commit", "-q", "-m", "change")
            head = git(directory, "rev-parse", "HEAD").strip()
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "plan", "--base", base, "--head", head, "--out", "plan.json"],
                cwd=directory, capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)
            with open(os.path.join(directory, "plan.json"), encoding="utf-8") as file:
                # The mark is not counted, and the emoji on line 3 counts as two UTF-16 code units:
                # line 7 starts at 73 and line 8 at 98.
                self.assertEqual(json.load(file), [{
                    "project": "lib/Widget/Widget.csproj",
                    "tests": "lib/Widget.Tests/Widget.Tests.csproj",
                    "mutate": ["Unicode.cs{73..98}"],
                }])


class CheckTest(unittest.TestCase):
    def test_failing_mutants(self):
        with tempfile.TemporaryDirectory() as directory:
            write_report(directory, {
                "lib/Widget/Other.cs": {"mutants": [
                    mutant("Survived", 7, "Boolean", "false"),
                    mutant("Pending", 8, "ReturnValue", "null"),
                ]},
                "lib/Widget/Widget.cs": {"mutants": [
                    mutant("Killed", 1, "Arithmetic", "1 + 1"),
                    mutant("Survived", 2, "String", "\"x\""),
                    mutant("Timeout", 3, "Block", "{}"),
                    mutant("NoCoverage", 4, "Equality", "!="),
                    mutant("CompileError", 5, "Logical", "||"),
                    mutant("Ignored", 6, "Arithmetic", "-"),
                ]},
            })
            plan = os.path.join(directory, "plan.json")
            with open(plan, "w", encoding="utf-8") as file:
                json.dump([], file)
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", directory, "--plan", plan],
                capture_output=True, text=True)
            self.assertEqual(result.returncode, 1)
            self.assertEqual(result.stdout.splitlines(), [
                "lib/Widget/Other.cs:7: Survived: Boolean -> false",
                "lib/Widget/Widget.cs:2: Survived: String -> \"x\"",
                "lib/Widget/Widget.cs:4: NoCoverage: Equality -> !=",
                "::error file=lib/Widget/Other.cs,line=7::Survived: Boolean -> false",
                "::error file=lib/Widget/Widget.cs,line=2::Survived: String -> \"x\"",
                "::error file=lib/Widget/Widget.cs,line=4::NoCoverage: Equality -> !=",
            ])

    def test_killed_and_timeout_pass(self):
        with tempfile.TemporaryDirectory() as directory:
            write_report(directory, {
                "lib/Widget/Widget.cs": {"mutants": [
                    mutant("Killed", 1, "Arithmetic", "1 + 1"),
                    mutant("Timeout", 2, "Block", "{}"),
                ]},
            })
            plan = os.path.join(directory, "plan.json")
            with open(plan, "w", encoding="utf-8") as file:
                json.dump([], file)
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", directory, "--plan", plan],
                capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)
            self.assertEqual(result.stdout, "")

    def test_non_empty_plan_with_no_report_fails_fast(self):
        with tempfile.TemporaryDirectory() as directory:
            plan = os.path.join(directory, "plan.json")
            with open(plan, "w", encoding="utf-8") as file:
                json.dump([{"project": "lib/Widget/Widget.csproj", "tests": "t.csproj", "mutate": ["Widget.cs{0..5}"]}],
                          file)
            empty = os.path.join(directory, "reports")
            os.makedirs(empty)
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", empty, "--plan", plan],
                capture_output=True, text=True)
            self.assertNotEqual(result.returncode, 0)
            self.assertIn("no mutation-report.json", result.stderr)

    def test_report_with_nothing_to_mutate_passes(self):
        with tempfile.TemporaryDirectory() as directory:
            write_report(directory, {"lib/Widget/Widget.cs": {"mutants": []}})
            plan = os.path.join(directory, "plan.json")
            with open(plan, "w", encoding="utf-8") as file:
                json.dump([{"project": "lib/Widget/Widget.csproj", "tests": "t.csproj", "mutate": ["Widget.cs{0..5}"]}],
                          file)
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", directory, "--plan", plan],
                capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)
            self.assertEqual(result.stdout, "")

    def test_empty_plan_with_no_report_passes(self):
        with tempfile.TemporaryDirectory() as directory:
            plan = os.path.join(directory, "plan.json")
            with open(plan, "w", encoding="utf-8") as file:
                json.dump([], file)
            empty = os.path.join(directory, "reports")
            os.makedirs(empty)
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", empty, "--plan", plan],
                capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)

    def test_missing_plan_file_fails_fast(self):
        with tempfile.TemporaryDirectory() as directory:
            write_report(directory, {
                "lib/Widget/Widget.cs": {"mutants": [mutant("Killed", 1, "Arithmetic", "1 + 1")]},
            })
            missing = os.path.join(directory, "does-not-exist.json")
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", directory, "--plan", missing],
                capture_output=True, text=True)
            self.assertNotEqual(result.returncode, 0)
            self.assertIn("does-not-exist.json", result.stderr)

    def test_malformed_report_fails_fast(self):
        with tempfile.TemporaryDirectory() as directory:
            with open(os.path.join(directory, "mutation-report.json"), "w", encoding="utf-8") as file:
                json.dump({"schemaVersion": "1"}, file)  # no "files" key
            plan = os.path.join(directory, "plan.json")
            with open(plan, "w", encoding="utf-8") as file:
                json.dump([], file)
            result = subprocess.run(
                [sys.executable, str(SCRIPT), "check", "--report-dir", directory, "--plan", plan],
                capture_output=True, text=True)
            self.assertNotEqual(result.returncode, 0)
            self.assertIn("malformed", result.stderr)


if __name__ == "__main__":
    unittest.main()
