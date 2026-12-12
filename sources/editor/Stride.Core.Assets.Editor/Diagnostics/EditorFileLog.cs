// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Globalization;
using Stride.Core.Diagnostics;

namespace Stride.Core.Assets.Editor.Diagnostics;

/// <summary>
/// The log file of one editor session, in <see cref="EditorPath.LogsPath"/>, and the deletion of the log files older than <see cref="Retention"/>.
/// </summary>
/// <remarks>Each message of <see cref="LogMessageType.Info"/> and above gets one line, followed by the text of its exception when it has one.</remarks>
public sealed class EditorFileLog : LogListener
{
    /// <summary>The age from which <see cref="DeleteOldLogs"/> deletes a log file.</summary>
    public static readonly TimeSpan Retention = TimeSpan.FromDays(7);

    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";
    private const string FileNameFormat = "yyyyMMdd-HHmmss";
    private const string LoggerName = "EditorFileLog";

    private readonly object writerLock = new();
    private StreamWriter? writer;

    private EditorFileLog(string filePath, StreamWriter writer)
    {
        FilePath = filePath;
        this.writer = writer;
        MinimumLevel = LogMessageType.Info;
    }

    /// <summary>Gets the path of the file that this session writes.</summary>
    public string FilePath { get; }

    /// <summary>
    /// Deletes the <c>*.log</c> files of <paramref name="folder"/> whose last write time is earlier than <paramref name="nowUtc"/>
    /// minus <see cref="Retention"/>.
    /// </summary>
    /// <param name="folder">The folder to clean, which does not need to exist.</param>
    /// <param name="nowUtc">The current time, in UTC.</param>
    /// <returns>The number of files that were deleted.</returns>
    /// <remarks>A file that cannot be deleted, because another editor holds it, is logged as a Warning and skipped.</remarks>
    public static int DeleteOldLogs(string folder, DateTime nowUtc)
    {
        if (!Directory.Exists(folder))
            return 0;

        DateTime cutoff = nowUtc - Retention;
        int deletedCount = 0;
        foreach (string path in Directory.EnumerateFiles(folder, "*.log"))
        {
            try
            {
                if (File.GetLastWriteTimeUtc(path) >= cutoff)
                    continue;

                File.Delete(path);
                deletedCount++;
            }
            catch (Exception e) when (IsFileAccessFailure(e))
            {
                GlobalLogger.GetLogger(LoggerName).Warning($"Could not delete the old log file {path}.", e);
            }
        }

        return deletedCount;
    }

    /// <summary>
    /// Creates <paramref name="folder"/> if needed, deletes the log files older than <see cref="Retention"/> and opens the file of this session.
    /// </summary>
    /// <param name="folder">The folder of the log files, usually <see cref="EditorPath.LogsPath"/>.</param>
    /// <param name="nowLocal">The current local time, which names the file.</param>
    /// <param name="processId">The identifier of this process, which tells the files of two editors apart.</param>
    /// <returns>The log file, which the caller disposes on shutdown.</returns>
    /// <exception cref="IOException">The folder or the file cannot be created.</exception>
    /// <exception cref="UnauthorizedAccessException">The folder or the file cannot be created.</exception>
    public static EditorFileLog Open(string folder, DateTime nowLocal, int processId)
    {
        Directory.CreateDirectory(folder);
        DeleteOldLogs(folder, DateTime.UtcNow);

        string fileName = $"GameStudio-{nowLocal.ToString(FileNameFormat, CultureInfo.InvariantCulture)}-{processId.ToString(CultureInfo.InvariantCulture)}.log";
        string filePath = Path.Combine(folder, fileName);
        // FileShare.Read: another process can still copy or read the log of a running editor.
        FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
        StreamWriter streamWriter = new StreamWriter(stream) { AutoFlush = true };
        return new EditorFileLog(filePath, streamWriter);
    }

    /// <summary>Writes one line for a message of <see cref="LogMessageType.Info"/> and above, with the text of its exception after it.</summary>
    /// <param name="message">The message to write; lower levels are skipped.</param>
    public void OnMessageLogged(ILogMessage message)
    {
        if (message.Type < LogMessageType.Info)
            return;

        WriteMessage(message);
    }

    /// <inheritdoc/>
    protected override void OnLog(ILogMessage logMessage)
    {
        WriteMessage(logMessage);
    }

    /// <inheritdoc/>
    protected override string GetDefaultText(ILogMessage logMessage)
    {
        // The default text of the base class ends with the exception, which the file writes on a line of its own.
        string module = logMessage.Module != null ? $" [{logMessage.Module}]:" : string.Empty;
        return $"{DateTime.Now.ToString(TimestampFormat, CultureInfo.InvariantCulture)}{module} {logMessage.Type}: {logMessage.Text}";
    }

    /// <summary>Flushes the lines that are still buffered and closes the file.</summary>
    public override void Dispose()
    {
        lock (writerLock)
        {
            if (writer == null)
                return;

            writer.Flush();
            writer.Dispose();
            writer = null;
        }
    }

    private void WriteMessage(ILogMessage message)
    {
        string line = GetDefaultText(message);
        string exceptionText = GetExceptionText(message);

        // Messages arrive from many threads; one write at a time keeps the lines whole.
        lock (writerLock)
        {
            if (writer == null)
                return;

            writer.WriteLine(line);
            if (exceptionText.Length > 0)
                writer.WriteLine(exceptionText);
        }
    }

    // A file that cannot be deleted stays in the folder, so the old logs pile up: the warning tells why.
    private static bool IsFileAccessFailure(Exception exception)
    {
        Type type = exception.GetType();
        return typeof(IOException).IsAssignableFrom(type) || typeof(UnauthorizedAccessException).IsAssignableFrom(type);
    }
}
