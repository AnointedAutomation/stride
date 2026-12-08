#!/usr/bin/env python3
"""Coverage report of a CI run, for coverage-report.yml.

Tests of the branch coverage of the changed lines: the "Branch coverage of changed lines" line, the check conclusion
under CHANGED_BRANCH_THRESHOLD, and the warning on a changed line with branches no test takes. The fixtures are the
coverage-<lane>/Cobertura.xml layout that load() reads, and the diff and project list that read_diff() and
read_projects() read.
"""

import importlib.util
import json
import os
import sys
import tempfile
import unittest
from unittest import mock

SCRIPT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "coverage-report.py")
spec = importlib.util.spec_from_file_location("coverage_report", SCRIPT)
coverage_report = importlib.util.module_from_spec(spec)
spec.loader.exec_module(coverage_report)

# The first lane of the report, the one the fixtures write
LANE = next(iter(coverage_report.LANES))
FILE = "sources/engine/Stride.Engine/Fixture.cs"
ASSEMBLY = "Stride.Engine"


def cobertura(filename, lines):
    """Cobertura of one class of one assembly: lines is [(number, hits, condition-coverage or None)]."""
    rendered = "\n".join(
        f'            <line number="{number}" hits="{hits}"'
        + (f' branch="True" condition-coverage="{condition}"' if condition else "")
        + " />"
        for number, hits, condition in lines)
    return f"""<?xml version="1.0" encoding="utf-8"?>
<coverage line-rate="0.5" branch-rate="0.5" version="1.9" timestamp="0">
  <packages>
    <package name="{ASSEMBLY}" line-rate="0.5" branch-rate="0.5">
      <classes>
        <class name="{ASSEMBLY}.Fixture" filename="{filename}" line-rate="0.5" branch-rate="0.5">
          <methods>
            <method name="Method" signature="()">
              <lines>
{rendered}
              </lines>
            </method>
          </methods>
          <lines>
{rendered}
          </lines>
        </class>
      </classes>
    </package>
  </packages>
</coverage>
"""


def diff(first, count):
    """A diff that adds count lines, the first of them at line first, in FILE."""
    added = "".join(f"+    changed({number});\n" for number in range(first, first + count))
    return (f"diff --git a/{FILE} b/{FILE}\n"
            f"--- a/{FILE}\n"
            f"+++ b/{FILE}\n"
            f"@@ -{first},{count} +{first},{count} @@\n" + added)


class BranchCoverageTest(unittest.TestCase):
    def report(self, lanes, diff_text):
        """Runs the script over the fixtures: one lane of LANES per (filename, lines) of lanes, in the order of
        LANES, and returns its result.json."""
        with tempfile.TemporaryDirectory() as directory:
            current = os.path.join(directory, "current")
            for index, (filename, lines) in enumerate(lanes):
                artifact = os.path.join(current, f"coverage-{list(coverage_report.LANES)[index]}")
                os.makedirs(artifact)
                with open(os.path.join(artifact, "Cobertura.xml"), "w", encoding="utf-8") as file:
                    file.write(cobertura(filename, lines))
            diff_path = os.path.join(directory, "pr.diff")
            with open(diff_path, "w", encoding="utf-8") as file:
                file.write(diff_text)
            projects_path = os.path.join(directory, "tree.txt")
            with open(projects_path, "w", encoding="utf-8") as file:
                file.write(f"sources/engine/{ASSEMBLY}/{ASSEMBLY}.csproj\n")
            out = os.path.join(directory, "out")
            argv = ["coverage-report.py", "--current", current, "--diff", diff_path, "--projects", projects_path,
                    "--out", out]
            with mock.patch.object(sys, "argv", argv):
                coverage_report.main()
            with open(os.path.join(out, "result.json"), encoding="utf-8") as file:
                return json.load(file)

    def test_changed_line_below_threshold_fails(self):
        result = self.report([(FILE, [(10, 1, "50% (1/2)")])], diff(10, 1))
        check = result["check"]
        self.assertIn("1 of 2 branches", check["summary"])
        self.assertEqual("failure", check["conclusion"])
        self.assertTrue(check["title"].startswith("Changed branches under 80%: "), check["title"])
        self.assertEqual([{"path": FILE, "start_line": 10, "end_line": 10, "annotation_level": "warning",
                           "title": "Branch not covered",
                           "message": "1 of 2 branches not taken by any test."}], check["annotations"])

    def test_eighty_percent_is_neutral(self):
        result = self.report([(FILE, [(10, 1, "80% (4/5)")])], diff(10, 1))
        check = result["check"]
        self.assertIn("4 of 5 branches", check["summary"])
        self.assertEqual("neutral", check["conclusion"])
        self.assertFalse(check["title"].startswith("Changed branches"), check["title"])

    def test_no_branch_on_changed_lines(self):
        result = self.report([(FILE, [(10, 1, None)])], diff(10, 1))
        check = result["check"]
        self.assertIn("no branch in the changed lines", check["summary"])
        self.assertEqual("neutral", check["conclusion"])
        self.assertEqual([], check["annotations"])

    def test_branch_line_not_changed_is_ignored(self):
        result = self.report([(FILE, [(10, 1, "100% (2/2)"), (20, 0, "0% (0/2)")])], diff(10, 1))
        check = result["check"]
        self.assertIn("2 of 2 branches", check["summary"])
        self.assertEqual("neutral", check["conclusion"])
        self.assertEqual([], check["annotations"])

    def test_line_no_test_runs_gets_one_warning(self):
        result = self.report([(FILE, [(10, 0, "0% (0/2)")])], diff(10, 1))
        check = result["check"]
        # Its branches still count towards the changed lines
        self.assertIn("0 of 2 branches", check["summary"])
        self.assertEqual(["Not covered by tests"], [a["title"] for a in check["annotations"]])

    def test_ranges_come_before_branch_warnings(self):
        other = "sources/engine/Stride.Engine/Other.cs"
        text = (f"diff --git a/{FILE} b/{FILE}\n--- a/{FILE}\n+++ b/{FILE}\n@@ -10,1 +10,1 @@\n+    changed(10);\n"
                f"diff --git a/{other} b/{other}\n--- a/{other}\n+++ b/{other}\n@@ -10,1 +10,1 @@\n+    changed(10);\n")
        result = self.report([(FILE, [(10, 1, "50% (1/2)")]), (other, [(10, 0, None)])], text)
        check = result["check"]
        self.assertEqual(["Not covered by tests", "Branch not covered"], [a["title"] for a in check["annotations"]])

    def test_same_line_in_two_lanes_counts_the_best(self):
        result = self.report([(FILE, [(10, 1, "50% (1/2)")]), (FILE, [(10, 1, "100% (2/2)")])], diff(10, 1))
        check = result["check"]
        self.assertIn("2 of 2 branches", check["summary"])
        self.assertEqual("neutral", check["conclusion"])
        self.assertEqual([], check["annotations"])


if __name__ == "__main__":
    unittest.main()
