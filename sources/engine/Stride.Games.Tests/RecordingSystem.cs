// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core;

namespace Stride.Games.Tests;

/// <summary>A game system that appends one entry per lifecycle call to a shared log.</summary>
internal sealed class RecordingSystem : GameSystemBase
{
    private readonly string label;
    private readonly List<string> log;

    public RecordingSystem(string label, List<string> log)
        : this(new ServiceRegistry(), label, log)
    {
    }

    public RecordingSystem(IServiceRegistry registry, string label, List<string> log)
        : base(registry)
    {
        this.label = label;
        this.log = log;
    }

    /// <summary>Creates a system with <c>Enabled</c> and <c>Visible</c> set to true.</summary>
    public static RecordingSystem Create(string label, List<string> log, int updateOrder = 0, int drawOrder = 0)
    {
        return new RecordingSystem(label, log)
        {
            Enabled = true,
            Visible = true,
            UpdateOrder = updateOrder,
            DrawOrder = drawOrder,
        };
    }

    public bool ThrowOnLoadContent { get; set; }

    public bool BeginDrawResult { get; set; } = true;

    public Action<GameTime>? OnUpdate { get; set; }

    public object? ExposedContent => Content;

    public object? ExposedGraphicsDevice => GraphicsDevice;

    /// <summary>Registers a resource that is disposed together with this system.</summary>
    public void OwnDisposable(string resourceName)
    {
        new LogDisposable(resourceName, log).DisposeBy(this);
    }

    public override void Initialize() => log.Add($"Initialize:{label}");

    protected override void LoadContent()
    {
        log.Add($"LoadContent:{label}");
        if (ThrowOnLoadContent)
        {
            throw new InvalidOperationException("LoadContent failed");
        }
    }

    protected override void UnloadContent() => log.Add($"UnloadContent:{label}");

    public override void Update(GameTime gameTime)
    {
        log.Add($"Update:{label}");
        OnUpdate?.Invoke(gameTime);
    }

    public override bool BeginDraw()
    {
        log.Add($"BeginDraw:{label}");
        return BeginDrawResult;
    }

    public override void Draw(GameTime gameTime) => log.Add($"Draw:{label}");

    public override void EndDraw() => log.Add($"EndDraw:{label}");

    protected override void Destroy()
    {
        log.Add($"Dispose:{label}");
        base.Destroy();
    }
}

/// <summary>A game system that is neither updateable nor drawable nor contentable.</summary>
internal sealed class PlainSystem : ComponentBase, IGameSystemBase
{
    private readonly string label;
    private readonly List<string> log;

    public PlainSystem(string label, List<string> log)
    {
        this.label = label;
        this.log = log;
    }

    public void Initialize() => log.Add($"Initialize:{label}");
}

/// <summary>A disposable that appends an entry to a shared log when disposed.</summary>
internal sealed class LogDisposable : IDisposable
{
    private readonly string name;
    private readonly List<string> log;

    public LogDisposable(string name, List<string> log)
    {
        this.name = name;
        this.log = log;
    }

    public void Dispose() => log.Add($"DisposeResource:{name}");
}
