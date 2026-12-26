// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using Xunit;

namespace Stride.Assets.Tests
{
    public sealed class TestAssemblyProcessorTempCopy : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), $"stride-ap-tempcopy-{Guid.NewGuid():N}");

        public TestAssemblyProcessorTempCopy()
        {
            Stride.Core.Assets.PackageSessionPublicHelper.FindAndSetMSBuildVersion();
            Directory.CreateDirectory(directory);
        }

        public void Dispose()
        {
            Directory.Delete(directory, recursive: true);
        }

        [Fact]
        public void StrideCoreTargets_CopiesWithEnsureFilesCopied()
        {
            var root = CheckoutRoot();
            var path = Path.Combine(directory, "MyLibrary.csproj");
            File.WriteAllText(path, $"""
                <Project>
                  <PropertyGroup>
                    <StrideRoot>{root}{Path.DirectorySeparatorChar}</StrideRoot>
                    <TargetFramework>net10.0</TargetFramework>
                  </PropertyGroup>
                  <Import Project="{Path.Combine(root, "sources", "core", "Stride.Core", "build", "Stride.Core.targets")}" />
                </Project>
                """);
            var project = new ProjectInstance(path, null, null, new ProjectCollection());
            var target = project.Targets["StrideRunAssemblyProcessor"];
            Assert.NotNull(target);
            var tasks = target.Tasks.ToList();
            Assert.Contains(tasks, t => string.Equals(t.Name, "StrideEnsureFilesCopied", StringComparison.Ordinal) &&
                t.Parameters.TryGetValue("MarkerFile", out var m) && m.EndsWith(".copy-complete", StringComparison.Ordinal));
            Assert.DoesNotContain(tasks, t => string.Equals(t.Name, "Copy", StringComparison.Ordinal));
        }

        [Fact]
        public void EnsureFilesCopied_ReplacesTruncatedFileWithoutMarker()
        {
            var srcDir = Path.Combine(directory, "src");
            var destDir = Path.Combine(directory, "dest");
            Directory.CreateDirectory(srcDir);
            Directory.CreateDirectory(destDir);
            var srcFile = Path.Combine(srcDir, "Stride.Core.AssemblyProcessor.dll");
            var destFile = Path.Combine(destDir, "Stride.Core.AssemblyProcessor.dll");
            var bytes = Enumerable.Repeat((byte)0xAB, 4096).ToArray();
            File.WriteAllBytes(srcFile, bytes);
            File.WriteAllBytes(destFile, new byte[10]);
            var marker = destDir + ".copy-complete";
            if (File.Exists(marker)) File.Delete(marker);

            var root = CheckoutRoot();
            var dll = Path.Combine(root, "deps", "Stride.Build.Tasks", "Stride.Build.Tasks.dll");
            var projectPath = Path.Combine(directory, "task.csproj");
            File.WriteAllText(projectPath, $"""
                <Project>
                  <UsingTask TaskName="StrideEnsureFilesCopied" AssemblyFile="{dll}" />
                  <Target Name="Run">
                    <StrideEnsureFilesCopied SourceFiles="{srcFile}" DestinationFolder="{destDir}" MarkerFile="{marker}" />
                  </Target>
                </Project>
                """);
            var project = new ProjectInstance(projectPath, null, null, new ProjectCollection());
            Assert.True(project.Build("Run", null));
            Assert.Equal(bytes, File.ReadAllBytes(destFile));
            Assert.True(File.Exists(marker));
        }

        [Fact]
        public void EnsureFilesCopied_WithMarker_DoesNothing()
        {
            var srcDir = Path.Combine(directory, "src2");
            var destDir = Path.Combine(directory, "dest2");
            Directory.CreateDirectory(srcDir);
            Directory.CreateDirectory(destDir);
            var srcFile = Path.Combine(srcDir, "Stride.Core.AssemblyProcessor.dll");
            var destFile = Path.Combine(destDir, "Stride.Core.AssemblyProcessor.dll");
            File.WriteAllBytes(srcFile, Enumerable.Repeat((byte)0xAB, 4096).ToArray());
            File.WriteAllBytes(destFile, new byte[] { 1, 2, 3 });
            var marker = destDir + ".copy-complete";
            File.WriteAllText(marker, "");

            var root = CheckoutRoot();
            var dll = Path.Combine(root, "deps", "Stride.Build.Tasks", "Stride.Build.Tasks.dll");
            var projectPath = Path.Combine(directory, "task2.csproj");
            File.WriteAllText(projectPath, $"""
                <Project>
                  <UsingTask TaskName="StrideEnsureFilesCopied" AssemblyFile="{dll}" />
                  <Target Name="Run">
                    <StrideEnsureFilesCopied SourceFiles="{srcFile}" DestinationFolder="{destDir}" MarkerFile="{marker}" />
                  </Target>
                </Project>
                """);
            var project = new ProjectInstance(projectPath, null, null, new ProjectCollection());
            Assert.True(project.Build("Run", null));
            Assert.Equal(new byte[] { 1, 2, 3 }, File.ReadAllBytes(destFile));
        }

        private static string CheckoutRoot()
        {
            for (var current = new DirectoryInfo(AppContext.BaseDirectory); current != null; current = current.Parent)
            {
                if (File.Exists(Path.Combine(current.FullName, "sources", "core", "Stride.Core", "build", "Stride.Core.targets")))
                    return current.FullName;
            }
            throw new InvalidOperationException("Could not find Stride.Core.targets");
        }
    }
}
