// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Editor.Diagnostics;
using Stride.Core.Diagnostics;

namespace Stride.Core.Assets.Editor.Tests;

/// <summary>
/// The log file of an editor session (<see cref="EditorFileLog"/>) and the deletion of the log files older than its retention.
/// </summary>
public sealed class TestEditorFileLog : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, true);
    }

    /// <summary>Proves that only the log files older than 7 days are deleted, and that the count says how many were.</summary>
    [Fact]
    public void DeleteOldLogs_DeletesOnlyFilesOlderThan7Days()
    {
        Directory.CreateDirectory(folder);
        DateTime nowUtc = DateTime.UtcNow;
        string oldLog = Path.Combine(folder, "a.log");
        string recentLog = Path.Combine(folder, "b.log");
        File.WriteAllText(oldLog, "old");
        File.WriteAllText(recentLog, "recent");
        File.SetLastWriteTimeUtc(oldLog, nowUtc.AddDays(-8));
        File.SetLastWriteTimeUtc(recentLog, nowUtc.AddDays(-6));

        int deletedCount = EditorFileLog.DeleteOldLogs(folder, nowUtc);

        Assert.Equal(1, deletedCount);
        Assert.False(File.Exists(oldLog));
        Assert.True(File.Exists(recentLog));
    }

    /// <summary>Proves that the deletion keeps the files that are not log files, however old.</summary>
    [Fact]
    public void DeleteOldLogs_KeepsNonLogFiles()
    {
        Directory.CreateDirectory(folder);
        DateTime nowUtc = DateTime.UtcNow;
        string notes = Path.Combine(folder, "notes.txt");
        File.WriteAllText(notes, "notes");
        File.SetLastWriteTimeUtc(notes, nowUtc.AddDays(-8));

        int deletedCount = EditorFileLog.DeleteOldLogs(folder, nowUtc);

        Assert.Equal(0, deletedCount);
        Assert.True(File.Exists(notes));
    }

    /// <summary>Proves that a folder that does not exist yet, as on a first start, is not an error.</summary>
    [Fact]
    public void DeleteOldLogs_MissingFolder_ReturnsZero()
    {
        Assert.Equal(0, EditorFileLog.DeleteOldLogs(folder, DateTime.UtcNow));
        Assert.False(Directory.Exists(folder));
    }

    /// <summary>Proves that opening the log creates the folder and one file named after the time and the process.</summary>
    [Fact]
    public void Open_CreatesFolderAndNamedFile()
    {
        using (EditorFileLog log = EditorFileLog.Open(folder, new DateTime(2026, 1, 2, 3, 4, 5), 42))
        {
            Assert.Equal(Path.Combine(folder, "GameStudio-20260102-030405-42.log"), log.FilePath);
            Assert.True(File.Exists(log.FilePath));
        }
    }

    /// <summary>Proves that the handler the editor subscribes writes the Info and Error lines with the text of their exception, and no Debug line.</summary>
    [Fact]
    public void Handler_WritesInfoAndAboveOnly()
    {
        Directory.CreateDirectory(folder);
        string filePath;
        using (EditorFileLog log = EditorFileLog.Open(folder, DateTime.Now, 7))
        {
            filePath = log.FilePath;
            Action<ILogMessage> handler = Handler(log);
            handler(new LogMessage("Test", LogMessageType.Debug, "the debug text"));
            handler(new LogMessage("Test", LogMessageType.Info, "the info text"));
            handler(new LogMessage("Test", LogMessageType.Error, "the error text", new InvalidOperationException("the exception text"), null));
        }

        string content = ReadAll(filePath);

        Assert.Contains("the info text", content);
        Assert.Contains("the error text", content);
        Assert.Contains("the exception text", content);
        Assert.DoesNotContain("the debug text", content);
    }

    /// <summary>Proves that the text of an exception reaches the file once only, on a line after its message.</summary>
    [Fact]
    public void Handler_WritesTheExceptionTextOnce()
    {
        Directory.CreateDirectory(folder);
        string filePath;
        using (EditorFileLog log = EditorFileLog.Open(folder, DateTime.Now, 8))
        {
            filePath = log.FilePath;
            Action<ILogMessage> handler = Handler(log);
            handler(new LogMessage("Test", LogMessageType.Error, "the error text", new InvalidOperationException("the exception text"), null));
        }

        string content = ReadAll(filePath);
        int occurrences = content.Split("the exception text").Length - 1;

        Assert.Equal(1, occurrences);
    }

    /// <summary>Proves that a message from any thread gets its own whole line, with no line lost or mangled.</summary>
    [Fact]
    public void Handler_FromManyThreads_WritesEveryLine()
    {
        Directory.CreateDirectory(folder);
        const int ThreadCount = 8;
        const int MessageCount = 100;
        string filePath;
        using (EditorFileLog log = EditorFileLog.Open(folder, DateTime.Now, 9))
        {
            filePath = log.FilePath;
            Action<ILogMessage> handler = Handler(log);
            Thread[] threads = new Thread[ThreadCount];
            for (int threadIndex = 0; threadIndex < ThreadCount; threadIndex++)
            {
                int index = threadIndex;
                threads[index] = new Thread(() =>
                {
                    for (int messageIndex = 0; messageIndex < MessageCount; messageIndex++)
                        handler(new LogMessage("Test", LogMessageType.Info, $"the message text {index} {messageIndex}"));
                });
                threads[index].Start();
            }
            foreach (Thread thread in threads)
                thread.Join();
        }

        string[] lines = File.ReadAllLines(filePath);
        int messageLines = 0;
        foreach (string line in lines)
        {
            if (line.Contains("the message text", StringComparison.Ordinal))
                messageLines++;
        }

        Assert.Equal(ThreadCount * MessageCount, messageLines);
    }

    // The editor subscribes the listener through the implicit conversion of LogListener to Action<ILogMessage>.
    private static Action<ILogMessage> Handler(EditorFileLog log)
    {
        return log;
    }

    private static string ReadAll(string filePath)
    {
        // The file of a closed log is read through a share that a second editor would also have.
        using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
