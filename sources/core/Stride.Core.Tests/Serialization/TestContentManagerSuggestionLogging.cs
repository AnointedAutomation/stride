// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Diagnostics;
using Stride.Core.IO;
using Stride.Core.Serialization.Contents;
using Stride.Core.Storage;
using Xunit;

namespace Stride.Core.Tests;

/// <summary>
/// Proves that the asset-name suggestions of <see cref="ContentManager"/> log their failure instead of swallowing it.
/// </summary>
/// <remarks>
/// The log event is static, so this class runs with the non-parallel collection.
/// </remarks>
[Collection("Non-Parallel Collection")]
public class TestContentManagerSuggestionLogging : IDisposable
{
    private readonly List<ILogMessage> messages = [];
    private readonly Action<ILogMessage> onMessageLogged;

    public TestContentManagerSuggestionLogging()
    {
        onMessageLogged = message =>
        {
            lock (messages)
                messages.Add(message);
        };
        GlobalLogger.GlobalMessageLogged += onMessageLogged;
    }

    public void Dispose()
    {
        GlobalLogger.GlobalMessageLogged -= onMessageLogged;
    }

    /// <summary>
    /// Proves that a missing asset still throws <see cref="ContentManagerException"/>, and that the index map failure that
    /// prevents the suggestions is logged as a warning that names the url and carries the exception.
    /// </summary>
    [Fact]
    public void MissingAssetLogsSuggestionFailure()
    {
        const string url = "MissingAsset";
        VirtualFileSystem.CreateDirectory(VirtualFileSystem.ApplicationDatabasePath);
        var objectDatabase = new ObjectDatabase(VirtualFileSystem.ApplicationDatabasePath, VirtualFileSystem.ApplicationDatabaseIndexName);
        using var innerIndexMap = ContentIndexMap.CreateInMemory();
        using var indexMap = new ThrowingIndexMap(innerIndexMap);
        var contentManager = new ContentManager(new StubDatabaseFileProviderService(new DatabaseFileProvider(indexMap, objectDatabase)));

        Assert.Throws<ContentManagerException>(() => contentManager.Load<object>(url));

        ILogMessage message;
        lock (messages)
        {
            message = Assert.Single(messages.Where(x => x.Module == nameof(ContentManager)
                && x.Type == LogMessageType.Warning
                && x.Text.Contains(url, StringComparison.Ordinal)));
        }
        Assert.NotNull(message.ExceptionInfo);
    }

    /// <summary>
    /// A database file provider service over one file provider.
    /// </summary>
    private sealed class StubDatabaseFileProviderService(DatabaseFileProvider fileProvider) : IDatabaseFileProviderService
    {
        public DatabaseFileProvider FileProvider { get; } = fileProvider;
    }

    /// <summary>
    /// An index map that enumerates nothing: its merged map throws, as a map that cannot be read does.
    /// </summary>
    private sealed class ThrowingIndexMap(IContentIndexMap inner) : IContentIndexMap
    {
        public ObjectId this[string url]
        {
            get => inner[url];
            set => inner[url] = value;
        }

        public bool TryGetValue(string url, out ObjectId objectId) => inner.TryGetValue(url, out objectId);

        public IEnumerable<KeyValuePair<string, ObjectId>> SearchValues(Func<KeyValuePair<string, ObjectId>, bool> predicate) => inner.SearchValues(predicate);

        public bool Contains(string url) => inner.Contains(url);

        public IEnumerable<KeyValuePair<string, ObjectId>> GetMergedIdMap() => throw new InvalidOperationException("The index map cannot be read.");

        public void Dispose()
        {
        }
    }
}
