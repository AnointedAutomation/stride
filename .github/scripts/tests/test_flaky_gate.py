# Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
# Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

import json
import pathlib
import subprocess
import sys
import tempfile
import unittest

SCRIPT = pathlib.Path(__file__).resolve().parent.parent / "flaky-gate.py"
A_PROJECT = "sources/core/A.Tests/A.Tests.csproj"

ADDED = """namespace A.Tests;

public class AddedTests
{
    [Fact]
    public void Passes()
    {
    }
}
"""

CHANGED = """namespace A.Tests
{
    public class ChangedTests
    {
        [Theory]
        [InlineData(1)]
        public void Passes(int value)
        {
        }
    }
}
"""

CHANGED_MORE = """namespace A.Tests
{
    public class ChangedTests
    {
        [Theory]
        [InlineData(1)]
        public void Passes(int value)
        {
        }

        [SkippableFact]
        public void PassesAgain()
        {
        }
    }
}
"""

NOT_A_TEST = """namespace A.Tests;

public class Helper
{
    public static int Value => 1;
}
"""

NESTED = """namespace A.Tests;

public class Outer
{
    [Fact]
    public void Passes()
    {
    }

    public class Inner
    {
        [Fact]
        public void Passes()
        {
        }
    }
}
"""

OUTSIDE = """namespace T.Tests;

public class OutsideTests
{
    [Fact]
    public void Passes()
    {
    }
}
"""

IN_B = """namespace B.Tests;

public class IgnoredTests
{
    [Fact]
    public void Passes()
    {
    }
}
"""

DELETED = """namespace A.Tests;

public class DeletedTests
{
    [Fact]
    public void Passes()
    {
    }
}
"""

COMMENTED = """namespace A.Tests;

// class CommentedTests { [Fact] public void Passes() { } }
public class RealTests
{
    private const string Example = "public class StringTests { }";

    [Fact]
    public void Passes()
    {
    }
}
"""

BLOCK_COMMENT = """namespace A.Tests;

/*
class BlockTests
{
    [Fact]
    public void Passes()
    {
    }
}
*/
public class RealTests
{
    [Fact]
    public void Passes()
    {
    }
}
"""


def slnf(projects):
    """A solution filter whose project entries use the backslashes a JSON string escapes."""
    return json.dumps({"solution": {"path": "..\\Stride.slnx",
                                    "projects": [project.replace("/", "\\") for project in projects]}},
                      indent=2) + "\n"


def entry(classes, project=A_PROJECT):
    return {"project": project, "classes": classes}


class FlakyGateTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.root = pathlib.Path(directory.name)
        self.write("sources/Stride.Tests.Simple.Linux.slnf",
                   slnf(["sources/core/A.Tests/A.Tests.csproj", "tests/enduser/T.Tests/T.Tests.csproj"]))
        self.write("sources/core/A.Tests/A.Tests.csproj", "<Project />\n")
        self.write("sources/core/B.Tests/B.Tests.csproj", "<Project />\n")
        self.write("tests/enduser/T.Tests/T.Tests.csproj", "<Project />\n")
        self.git("init", "-q", "-b", "main")
        self.git("config", "user.email", "flaky-gate@example.com")
        self.git("config", "user.name", "Flaky Gate")

    def write(self, path, text):
        file = self.root / path
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text(text, encoding="utf-8")

    def commit(self, message):
        """Commits the working tree and returns the commit sha."""
        self.git("add", "-A")
        self.git("commit", "-q", "-m", message)
        return self.git("rev-parse", "HEAD").strip()

    def git(self, *args):
        return subprocess.run(["git", *args], cwd=self.root, check=True, capture_output=True, text=True).stdout

    def run_script(self, *args):
        return subprocess.run([sys.executable, str(SCRIPT), *args], cwd=self.root, check=True, capture_output=True,
                              text=True)

    def run_script_fails(self, *args):
        """Runs the script and returns the result of a run that must fail."""
        return subprocess.run([sys.executable, str(SCRIPT), *args], cwd=self.root, capture_output=True, text=True)

    def write_trx(self, name, outcomes):
        """A trx of the results a run recorded, one per outcome, in the namespace the test logger writes."""
        rows = "\n".join(f'    <UnitTestResult outcome="{outcome}" />' for outcome in outcomes)
        self.write(name, '<?xml version="1.0" encoding="utf-8"?>\n'
                         '<TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">\n'
                         f"  <Results>\n{rows}\n  </Results>\n</TestRun>\n")

    def plan(self, base):
        head = self.git("rev-parse", "HEAD").strip()
        self.run_script("plan", "--base", base, "--head", head, "--out", "plan.json")
        return json.loads((self.root / "plan.json").read_text(encoding="utf-8"))

    def test_added_test_class_with_file_scoped_namespace(self):
        base = self.commit("base")
        self.write("sources/core/A.Tests/AddedTests.cs", ADDED)
        self.commit("add a test class")
        self.assertEqual(self.plan(base), [entry(["A.Tests.AddedTests"])])

    def test_changed_test_class_with_block_namespace(self):
        self.write("sources/core/A.Tests/ChangedTests.cs", CHANGED)
        base = self.commit("base")
        self.write("sources/core/A.Tests/ChangedTests.cs", CHANGED_MORE)
        self.commit("change the test class")
        self.assertEqual(self.plan(base), [entry(["A.Tests.ChangedTests"])])

    def test_class_without_test_attributes_is_not_planned(self):
        base = self.commit("base")
        self.write("sources/core/A.Tests/Helper.cs", NOT_A_TEST)
        self.commit("add a helper class")
        self.assertEqual(self.plan(base), [])

    def test_nested_test_class(self):
        base = self.commit("base")
        self.write("sources/core/A.Tests/Outer.cs", NESTED)
        self.commit("add a nested test class")
        self.assertEqual(self.plan(base), [entry(["A.Tests.Outer", "A.Tests.Outer+Inner"])])

    def test_test_file_outside_the_lane_is_ignored(self):
        base = self.commit("base")
        self.write("sources/core/B.Tests/IgnoredTests.cs", IN_B)
        self.commit("add a test class of another project")
        self.assertEqual(self.plan(base), [])

    def test_deleted_test_file_is_ignored(self):
        self.write("sources/core/A.Tests/DeletedTests.cs", DELETED)
        base = self.commit("base")
        (self.root / "sources/core/A.Tests/DeletedTests.cs").unlink()
        self.commit("delete the test class")
        self.assertEqual(self.plan(base), [])

    def test_class_name_in_a_comment_is_not_planned(self):
        base = self.commit("base")
        self.write("sources/core/A.Tests/RealTests.cs", COMMENTED)
        self.commit("add a test class with decoys in a comment and a string")
        self.assertEqual(self.plan(base), [entry(["A.Tests.RealTests"])])

    def test_block_comment_hides_a_class(self):
        base = self.commit("base")
        self.write("sources/core/A.Tests/RealTests.cs", BLOCK_COMMENT)
        self.commit("add a test class with a decoy in a block comment")
        self.assertEqual(self.plan(base), [entry(["A.Tests.RealTests"])])

    def test_test_file_in_a_lane_project_outside_sources(self):
        base = self.commit("base")
        self.write("tests/enduser/T.Tests/OutsideTests.cs", OUTSIDE)
        self.commit("add a test class in a lane project outside sources")
        self.assertEqual(self.plan(base),
                         [entry(["T.Tests.OutsideTests"], "tests/enduser/T.Tests/T.Tests.csproj")])

    def test_filter_expression_fails_when_project_is_not_in_the_plan(self):
        self.write("plan.json", json.dumps([entry(["A.Tests.AddedTests"])]))
        result = subprocess.run([sys.executable, str(SCRIPT), "filter", "--plan", "plan.json",
                                 "--project", "sources/core/Missing.Tests/Missing.Tests.csproj"],
                                cwd=self.root, capture_output=True, text=True)
        self.assertNotEqual(result.returncode, 0)

    def test_filter_expression_of_two_classes(self):
        self.write("plan.json", json.dumps([entry(["A.Tests.AddedTests", "A.Tests.Outer+Inner"])]))
        result = self.run_script("filter", "--plan", "plan.json", "--project", A_PROJECT)
        self.assertEqual(result.stdout,
                         "FullyQualifiedName~A.Tests.AddedTests.|FullyQualifiedName~A.Tests.Outer+Inner.\n")

    def test_count_reports_the_tests_of_the_trx(self):
        self.write_trx("results/run-1.trx", ["Passed", "Passed", "Failed"])
        result = self.run_script("count", "--results", "results", "--prefix", "run-1")
        self.assertEqual(result.stdout, "3\n")

    def test_count_ignores_the_trx_of_another_run(self):
        self.write_trx("results/run-1.trx", ["Passed", "Passed"])
        self.write_trx("results/run-10.trx", ["Passed"])
        result = self.run_script("count", "--results", "results", "--prefix", "run-1")
        self.assertEqual(result.stdout, "2\n")

    def test_count_fails_when_the_filter_selected_no_test(self):
        self.write_trx("results/run-1.trx", [])
        result = self.run_script_fails("count", "--results", "results", "--prefix", "run-1")
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("selected no test", result.stderr)

    def test_count_fails_when_the_run_wrote_no_trx(self):
        result = self.run_script_fails("count", "--results", "missing", "--prefix", "run-1")
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("no trx", result.stderr)


if __name__ == "__main__":
    unittest.main()
