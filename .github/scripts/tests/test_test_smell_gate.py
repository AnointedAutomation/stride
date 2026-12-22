# Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
# Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

import contextlib
import importlib.util
import io
import os
import subprocess
import tempfile
import unittest

SCRIPT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "test-smell-gate.py")
SPEC = importlib.util.spec_from_file_location("test_smell_gate", SCRIPT)
gate = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(gate)


def source(*lines):
    return "\n".join(lines) + "\n"


def class_with_body(*body):
    return source("public class Sample", "{", "    public void Method()", "    {", *body, "    }", "}")


def fact_with_body(*body):
    return source("public class Sample", "{", "    [Fact]", "    public void Method()", "    {", *body, "    }", "}")


class TestSmellGateTests(unittest.TestCase):
    def setUp(self):
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.repo = os.path.join(self.directory.name, "repo")
        os.mkdir(self.repo)
        previous = os.getcwd()
        os.chdir(self.repo)
        self.addCleanup(os.chdir, previous)
        self.git("init", "--quiet")
        self.git("config", "user.email", "gate@example.com")
        self.git("config", "user.name", "Test Smell Gate")
        # The tests run in CI, where the gate would otherwise append to the run's summary
        summary = os.environ.pop("GITHUB_STEP_SUMMARY", None)
        if summary is not None:
            self.addCleanup(os.environ.__setitem__, "GITHUB_STEP_SUMMARY", summary)

    def git(self, *arguments):
        return subprocess.run(("git",) + arguments, check=True, capture_output=True, text=True).stdout

    def commit(self, files, message):
        for path, text in files.items():
            full = os.path.join(self.repo, *path.split("/"))
            os.makedirs(os.path.dirname(full), exist_ok=True)
            with open(full, "w", encoding="utf-8", newline="\n") as file:
                file.write(text)
        self.git("add", "--all")
        self.git("commit", "--quiet", "-m", message)
        return self.git("rev-parse", "HEAD").strip()

    def run_gate(self, base_files, head_files):
        base = self.commit(base_files, "base")
        head = self.commit(head_files, "head")
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            status = gate.main(["--base", base, "--head", head])
        return status, output.getvalue().splitlines()

    def assert_added_line_reports(self, path, base, head, number, rule, text, message):
        status, output = self.run_gate({path: base}, {path: head, "tests/Unrelated.cs": source("public class Unrelated { }")})
        self.assertEqual(status, 1)
        self.assertEqual(output, [f"{path}:{number}: {rule}: {text}",
                                  f"::error file={path},line={number},title={rule}::{message}"])

    def assert_unchanged_is_not_reported(self, path, text):
        status, output = self.run_gate({path: text}, {path: text, "tests/Unrelated.cs": source("public class Unrelated { }")})
        self.assertEqual((status, output), (0, []))

    # One test per rule: the rule fires on an added line

    def test_skip_parameter_on_an_added_attribute(self):
        self.assert_added_line_reports(
            "tests/Sample.cs", fact_with_body("        Assert.True(true);"), source(
                "public class Sample", "{", '    [Fact(Skip = "slow")]', "    public void Method()", "    {",
                "        Assert.True(true);", "    }", "}"),
            3, "SKIP", '[Fact(Skip = "slow")]', "Skip parameter added to a test")

    def test_skip_call_on_an_added_line(self):
        self.assert_added_line_reports(
            "tests/Sample.cs", class_with_body(), class_with_body("        Skip.If(true);"),
            5, "SKIPCALL", "Skip.If(true);", "Skip call added in a test")

    def test_ignore_on_an_added_line(self):
        status, output = self.run_gate({"tests/Sample.cs": fact_with_body("        Assert.True(true);")},
                                       {"tests/Sample.cs": source(
                                           "public class Sample", "{", "    [Ignore]", "    [Fact]",
                                           "    public void Method()", "    {", "        Assert.True(true);",
                                           "    }", "}")})
        self.assertEqual(status, 1)
        self.assertEqual(output, ["tests/Sample.cs:3: IGNORE: [Ignore]",
                                  "::error file=tests/Sample.cs,line=3,title=IGNORE::Ignore attribute added to a test"])

    def test_commented_out_attribute_on_an_added_line(self):
        self.assert_added_line_reports(
            "tests/Sample.cs", class_with_body(), class_with_body("        // [Fact]"),
            5, "COMMENTED", "// [Fact]", "Commented-out test attribute added")

    def test_thread_sleep_on_an_added_line(self):
        self.assert_added_line_reports(
            "tests/Sample.cs", class_with_body(), class_with_body("        Thread.Sleep(10);"),
            5, "SLEEP", "Thread.Sleep(10);", "Thread.Sleep added in a test")

    def test_task_delay_on_an_added_line(self):
        self.assert_added_line_reports(
            "tests/Sample.cs", class_with_body(), class_with_body("        await Task.Delay(10);"),
            5, "DELAY", "await Task.Delay(10);", "Task.Delay added in a test")

    def test_fact_without_an_assertion(self):
        status, output = self.run_gate({"tests/Sample.cs": source("public class Sample", "{", "}")},
                                       {"tests/Sample.cs": source(
                                           "public class Sample", "{", "    [Fact]", "    public void Method()",
                                           "    {", "        DoSomething();", "    }", "}")})
        self.assertEqual(status, 1)
        self.assertEqual(output, [
            "tests/Sample.cs:3: NOASSERT: [Fact]",
            "::error file=tests/Sample.cs,line=3,title=NOASSERT::Test method added without an assertion"])

    def test_commented_out_assertion_is_not_an_assertion(self):
        status, output = self.run_gate({"tests/Sample.cs": source("public class Sample", "{", "}")},
                                       {"tests/Sample.cs": source(
                                           "public class Sample", "{", "    [Fact]", "    public void Method()",
                                           "    {", "        // Assert.True(true);", "        DoSomething();",
                                           "    }", "}")})
        self.assertEqual(status, 1)
        self.assertEqual(output, [
            "tests/Sample.cs:3: NOASSERT: [Fact]",
            "::error file=tests/Sample.cs,line=3,title=NOASSERT::Test method added without an assertion"])

    def test_fact_on_the_same_line_as_its_method_is_checked(self):
        # The body is the one after the attribute on its own line, not the next method's.
        status, output = self.run_gate({"tests/Sample.cs": source("public class Sample", "{", "}")},
                                       {"tests/Sample.cs": source(
                                           "public class Sample", "{",
                                           "    [Fact] public void Method() { DoSomething(); }",
                                           "    public void Other() { Assert.True(true); }", "}")})
        self.assertEqual(status, 1)
        self.assertEqual(output, [
            "tests/Sample.cs:3: NOASSERT: [Fact] public void Method() { DoSomething(); }",
            "::error file=tests/Sample.cs,line=3,title=NOASSERT::Test method added without an assertion"])

    # One test per rule: the same text already on the base, unchanged, is not reported

    def test_skip_parameter_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported(
            "tests/Sample.cs", source(
                "public class Sample", "{", '    [Fact(Skip = "slow")]', "    public void Method()", "    {",
                "        Assert.True(true);", "    }", "}"))

    def test_skip_call_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported("tests/Sample.cs", class_with_body("        Skip.If(true);"))

    def test_ignore_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported(
            "tests/Sample.cs", source(
                "public class Sample", "{", "    [Ignore]", "    [Fact]", "    public void Method()", "    {",
                "        Assert.True(true);", "    }", "}"))

    def test_commented_out_attribute_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported("tests/Sample.cs", class_with_body("        // [Fact]"))

    def test_thread_sleep_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported("tests/Sample.cs", class_with_body("        Thread.Sleep(10);"))

    def test_task_delay_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported("tests/Sample.cs", class_with_body("        await Task.Delay(10);"))

    def test_fact_without_an_assertion_on_the_base_is_not_reported(self):
        self.assert_unchanged_is_not_reported("tests/Sample.cs", fact_with_body("        DoSomething();"))

    # The files the gate checks, and the assertion rule's exceptions

    def test_non_test_file_is_not_reported(self):
        status, output = self.run_gate({"README.md": "base\n"},
                                       {"README.md": "base\n",
                                        "src/Foo.cs": class_with_body("        Thread.Sleep(10);")})
        self.assertEqual((status, output), (0, []))

    def test_expression_body_with_an_assertion_passes(self):
        # An expression body is judged like a block body: Assert. in it means the test is not reported.
        status, output = self.run_gate({"README.md": "base\n"}, {"README.md": "base\n", "tests/Sample.cs": source(
            "public class Sample", "{", "    [Fact]", "    public void Method() => Assert.True(true);", "}")})
        self.assertEqual((status, output), (0, []))

    def test_expression_body_without_an_assertion_fails(self):
        # An expression body with no Assert., .Should or Throws is reported at the attribute line.
        status, output = self.run_gate({"README.md": "base\n"}, {"README.md": "base\n", "tests/Sample.cs": source(
            "public class Sample", "{", "    [Fact]", "    public void Method() => DoSomething();", "}")})
        self.assertEqual(status, 1)
        self.assertEqual(output, [
            "tests/Sample.cs:3: NOASSERT: [Fact]",
            "::error file=tests/Sample.cs,line=3,title=NOASSERT::Test method added without an assertion"])

    def test_fact_with_an_assertion_passes(self):
        status, output = self.run_gate({"README.md": "base\n"}, {"README.md": "base\n", "tests/Sample.cs": source(
            "public class Sample", "{", "    [Fact]", "    public void Method()", "    {",
            "        Assert.Equal(1, 1);", "    }", "}")})
        self.assertEqual((status, output), (0, []))

    def test_property_without_an_assertion_passes(self):
        status, output = self.run_gate({"README.md": "base\n"}, {"README.md": "base\n", "tests/Sample.cs": source(
            "public class Sample", "{", "    [Property]", "    public bool Method(int value)", "    {",
            "        return true;", "    }", "}")})
        self.assertEqual((status, output), (0, []))

    def test_file_in_a_tests_directory_is_a_test_file(self):
        # The usual Stride layout: a directory whose name ends with Tests, not a tests/ prefix.
        self.assert_added_line_reports(
            "sources/core/Stride.Core.Tests/Sample.cs", class_with_body(),
            class_with_body("        Thread.Sleep(10);"),
            5, "SLEEP", "Thread.Sleep(10);", "Thread.Sleep added in a test")

    def test_tests_only_in_the_file_name_is_not_a_test_file(self):
        # "Tests" in the file name but not in a directory name: not a test file, so a smell is not reported.
        status, output = self.run_gate({"README.md": "base\n"},
                                       {"README.md": "base\n",
                                        "src/FooTests.cs": class_with_body("        Thread.Sleep(10);")})
        self.assertEqual((status, output), (0, []))

    def test_verbatim_string_with_trailing_backslash_does_not_hide_an_assertion(self):
        # @"C:\temp\" ends with a backslash before its closing quote; the scanner must not read that quote as escaped.
        status, output = self.run_gate({"tests/Sample.cs": source("public class Sample", "{", "}")},
                                       {"tests/Sample.cs": source(
                                           "public class Sample", "{", "    [Fact]", "    public void Method()",
                                           "    {", '        var path = @"C:\\temp\\";', "        Assert.True(true);",
                                           "    }", "}")})
        self.assertEqual((status, output), (0, []))

    # The step summary gets a Markdown table with one row per finding.
    def test_step_summary_lists_the_findings(self):
        summary = os.path.join(self.directory.name, "summary.md")
        self.addCleanup(os.environ.pop, "GITHUB_STEP_SUMMARY", None)
        os.environ["GITHUB_STEP_SUMMARY"] = summary
        status, output = self.run_gate({"tests/Sample.cs": class_with_body()},
                                       {"tests/Sample.cs": class_with_body("        Thread.Sleep(10);",
                                                                           "        Assert.True(true);")})
        self.assertEqual(status, 1)
        self.assertEqual(output, [
            "tests/Sample.cs:5: SLEEP: Thread.Sleep(10);",
            "::error file=tests/Sample.cs,line=5,title=SLEEP::Thread.Sleep added in a test"])
        with open(summary, encoding="utf-8") as file:
            self.assertEqual(file.read(), "| File | Line | Rule | Code |\n"
                                         "| --- | ---: | --- | --- |\n"
                                         "| tests/Sample.cs | 5 | SLEEP | `Thread.Sleep(10);` |\n")

    # With no findings the step summary says so instead of a table.
    def test_step_summary_when_there_are_no_findings(self):
        summary = os.path.join(self.directory.name, "summary.md")
        self.addCleanup(os.environ.pop, "GITHUB_STEP_SUMMARY", None)
        os.environ["GITHUB_STEP_SUMMARY"] = summary
        status, output = self.run_gate({"README.md": "base\n"},
                                       {"README.md": "base\n", "tests/Unrelated.cs": source("public class Unrelated { }")})
        self.assertEqual((status, output), (0, []))
        with open(summary, encoding="utf-8") as file:
            self.assertEqual(file.read(), "No test smells added.\n")


if __name__ == "__main__":
    unittest.main()
