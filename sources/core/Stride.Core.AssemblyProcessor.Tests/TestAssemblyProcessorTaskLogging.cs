// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections;
using Microsoft.Build.Framework;
using Xunit;

namespace Stride.Core.AssemblyProcessor.Tests;

public class TestAssemblyProcessorTaskLogging
{
    /// <summary>
    /// Proves that a failure inside the assembly processor reaches MSBuild as an error carrying the exception message
    /// and its stack trace, so an editor or IDE error list shows the cause and not only the two generic lines.
    /// </summary>
    [Fact]
    public void Execute_MissingInput_LogsExceptionAndStackTraceAsErrors()
    {
        var directory = Directory.CreateTempSubdirectory("stride-assembly-processor-");
        try
        {
            var inputFile = Path.Combine(directory.FullName, "MissingInput.dll");
            var buildEngine = new FakeBuildEngine();
            var task = new AssemblyProcessorTask { Arguments = $"\"{inputFile}\"", BuildEngine = buildEngine };

            Assert.False(task.Execute());

            var reportedErrors = buildEngine.Errors
                .Where(error => !error.Contains("Failed to run assembly processor") && !error.Contains("Check the previous logs"))
                .ToList();

            // The exception message names the missing file.
            Assert.Contains(reportedErrors, error => error.Contains("MissingInput.dll"));
            // Its stack trace follows the message in the same error, so the error list shows where it came from too.
            Assert.Contains(reportedErrors, error => error.Contains(" at ") && error.Contains("AssemblyProcessorApp.Run"));
            // The exception text is an error now, not a high importance message that the error list ignores.
            Assert.DoesNotContain(buildEngine.Messages, message => message.Contains("MissingInput.dll"));
        }
        finally
        {
            directory.Delete(true);
        }
    }

    /// <summary>
    /// Proves that the console path, which passes no error callback, still writes the error to the logger it was given.
    /// </summary>
    [Fact]
    public void Run_WithoutOnError_WritesErrorsToLogger()
    {
        var directory = Directory.CreateTempSubdirectory("stride-assembly-processor-");
        try
        {
            var inputFile = Path.Combine(directory.FullName, "MissingInput.dll");
            var logger = new StringWriter();

            var exitCode = new AssemblyProcessorProgram().Run([inputFile], logger);

            Assert.Equal(1, exitCode);
            Assert.Contains("MissingInput.dll", logger.ToString());
        }
        finally
        {
            directory.Delete(true);
        }
    }

    private sealed class FakeBuildEngine : IBuildEngine
    {
        public List<string> Errors { get; } = [];

        public List<string> Messages { get; } = [];

        public bool ContinueOnError => false;

        public int LineNumberOfTaskNode => 0;

        public int ColumnNumberOfTaskNode => 0;

        public string ProjectFileOfTaskNode => string.Empty;

        public bool BuildProjectFile(string projectFileName, string[] targetNames, IDictionary globalProperties, IDictionary targetOutputs) => false;

        public void LogCustomEvent(CustomBuildEventArgs e)
        {
        }

        public void LogErrorEvent(BuildErrorEventArgs e) => Errors.Add(e.Message ?? string.Empty);

        public void LogMessageEvent(BuildMessageEventArgs e) => Messages.Add(e.Message ?? string.Empty);

        public void LogWarningEvent(BuildWarningEventArgs e)
        {
        }
    }
}
