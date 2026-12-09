# Upstream Stride issue triage, 2026-12-07

Every open issue of the upstream Stride repository, as ranked on 2026-12-05 (644 issues), with what our triage did with each, after the full review of 2026-12-07. Upstream is named in plain text only; nothing was posted upstream.

The whole ranking is below, in the four sections issue #83 of this fork records: S1 in its body, S2, S3 and S4 in its comments, copied unchanged apart from the rank range in each heading. A few statuses in those comments stop mid-sentence; they are kept as they are.

## What the statuses mean

| Status | Meaning |
|---|---|
| `filed #N` | An issue on this fork. The ones marked `on-hold` must not be started. |
| `fixed` | Already fixed on master, nothing filed. |
| `park: ...` | A local draft with the reason, in `.triage/drafts/<n>.md` on the owner's machine. |
| `park (triage columns only, not individually reviewed)` | Sorted by the ranking columns, nobody read the issue. |
| `feature idea`, `rejected`, `closed locally` | Owner decisions of 2026-12-07. |

## S1 (ranks 1 to 57)

| Rank | Upstream | Area | Title | Status |
|---|---|---|---|---|
| 1 | `stride3d/stride 1425` | Graphics | `Virtual Reality template example doesn't work using vulkan renderer` | park: needs Windows |
| 2 | `stride3d/stride 2005` | Physics | `Can't change CharacterComponent's collider shape properties` | fixed |
| 3 | `stride3d/stride 2161` | GameStudio | `Crash or main scene window goes black when drag it or dock it.` | park: needs Windows |
| 4 | `stride3d/stride 2928` | GameStudio | `Avalonia editor crashes when reopening a solution` | fixed |
| 5 | `stride3d/stride 3599` | Core | `Game Studio freezes under Wine/Proton: GC cannot suspend Dispatcher.ForBatched busy-wait (.NET 9+)` | filed #5 |
| 6 | `stride3d/stride 198` | GameStudio | `[Editor] Lack of DirectX 10 support crashing the editor` | filed #30 |
| 7 | `stride3d/stride 220` | GameStudio | `[Editor] Async method within ScriptComponent constructor crashes editor` | filed #31 |
| 8 | `stride3d/stride 584` | Graphics | `[Rendering] Mult blending causes crash` | filed #32 |
| 9 | `stride3d/stride 1851` | Graphics | `SpotLight Shadow & Instacing crash` | park: needs Windows |
| 10 | `stride3d/stride 2455` | Build | `Trimmable - Winforms crash on startup` | park: needs Windows |
| 11 | `stride3d/stride 2656` | GameStudio | `A Crash Report, Happened When Adjusting The Scene Editor` | park: needs Windows |
| 12 | `stride3d/stride 2725` | GameStudio | `Stride Game Studio crash on nugget dependencies change` | fixed |
| 13 | `stride3d/stride 2823` | Physics | `Game Studio crash when copying a collider` | filed #35 |
| 14 | `stride3d/stride 3246` | Asset | `regression: Silk.NET 2.23 fails to import certain gltf files` | filed #8 |
| 15 | `stride3d/stride 1891` | GameStudio | `Refactoring a used ScriptComponent into a regular object crashes the editor` | filed #36 |
| 16 | `stride3d/stride 2900` | GameStudio | `Launcher / GameStudio - Unable to start Game Studio when JetBrains Fleet is installed alongside 4.2.1.2442` | fixed |
| 17 | `stride3d/stride 652` | Core | `[Concurrency] Support concurrent operations with entities` | filed #6 |
| 18 | `stride3d/stride 680` | Core | `Static constructor of PlatformFolders crashes` | filed #7 |
| 19 | `stride3d/stride 761` | Graphics | `Crash when using shadow maps and light shafts` | filed #37 (removes 970e1bd0e fallback, reviewer check) |
| 20 | `stride3d/stride 932` | Graphics | `Game issues when switching window between fullscreen and windowed mode` | fixed |
| 21 | `stride3d/stride 1075` | GameStudio | `Create Prefab from selection crashes if component order is different from the parent prefab` | filed #38 |
| 22 | `stride3d/stride 1143` | Build | `[Android] 'Value cannot be null. Parameter name: path1' exception for new created android app` | fixed |
| 23 | `stride3d/stride 1175` | Graphics | `[Android] System.DllNotFoundException: libfreetype.so.6 for new created project in Stride 4.0.1.1428` | fixed |
| 24 | `stride3d/stride 1597` | Graphics | `Android Application Crash at startup` | fixed |
| 25 | `stride3d/stride 1885` | GameStudio | `[Crash] Editor crashes on launch after installing just .NET 6 SDK on a brand new OS` | park |
| 26 | `stride3d/stride 1917` | GameStudio | `Crash on Save` | park: no repro, null root asset source unknown |
| 27 | `stride3d/stride 2008` | Graphics | `[Engine] Calling game.Exit() in a game running in Fullscreen mode causes an unhandled exception error on exit.` | fixed |
| 28 | `stride3d/stride 2079` | Build | `JumpyJet Sample Crashes on Android Device When Built in Debug` | park: Android device only, no root cause |
| 29 | `stride3d/stride 2090` | GameStudio | `One Of Two Errors when duplicating an Entity in the Stride Editor` | filed #70 on-hold |
| 30 | `stride3d/stride 2241` | GameStudio | `Non-existing shader crashes Game Studio` | filed #71 on-hold |
| 31 | `stride3d/stride 2269` | Graphics | `Projects with graphics level 9 1 and level 9 graphics compositor crash at startup` | closed locally (UWP / 9_x dropped) |
| 32 | `stride3d/stride 2434` | Graphics | `Crash when changing material type + crash reporter crash` | park: no stack trace, needs Windows GPU repro |
| 33 | `stride3d/stride 2445` | GameStudio | `Game Studio crashes when loading HTTP abstractions` | park: design choice on shared framework loading |
| 34 | `stride3d/stride 2470` | GameStudio | `Crash when docking tab side by side.` | park: WPF docking, no trace, Avalonia studio replaces it |
| 35 | `stride3d/stride 2509` | GameStudio | `DataMemberRangeAttribute causes crash with invalid params` | filed #1 |
| 36 | `stride3d/stride 2539` | GameStudio | `Particle Updater Failing to load in Stride 4.2.0.2267` | park: design choice, strip proxies vs inert proxies |
| 37 | `stride3d/stride 2797` | Asset | `FBX Hang Freeze` | park: no repro model, link dead |
| 38 | `stride3d/stride 2810` | Graphics | `FastTextRenderer crashes on Vulkan` | fixed |
| 39 | `stride3d/stride 2907` | GameStudio | `Custom SceneRendererBase cannot be cast to IIdentifiable when reloading assemblies` | park: stack only in attachment, Windows GameStudio repro |
| 40 | `stride3d/stride 2919` | GameStudio | `Assembly reload crashes when two different components on the same entity have identically named properties of different types` | filed #39 |
| 41 | `stride3d/stride 3066` | Samples | `Intermediate tutorials are missing models in model components.` | fixed |
| 42 | `stride3d/stride 3096` | Asset | `Empty SDSL file crashes AssetCompiler` | filed #3 |
| 43 | `stride3d/stride 3257` | GameStudio | `[Vulkan] Game Studio crashes when closing a scene` | park: needs Windows Vulkan repro and stack |
| 44 | `stride3d/stride 3320` | Graphics | `Linux/X11 (compositing WM): any window change after device creation wedges the Vulkan presenter inside 'CreateSwapChain', fullscreen toggle, border removal, even a bare 'SDL_SetWindowPosition'` | park: needs Linux X11 compositing WM repro, cause unconfirmed |
| 45 | `stride3d/stride 3315` | Graphics | `Vulkan: 'vkAllocateMemory' failure is ignored; the recorded copy then writes to an unbound resource → machine-wide GPU fault (NVIDIA Xid 31)` | filed #40 |
| 46 | `stride3d/stride 3314` | Audio | `Linux/OpenAL: 'xnAudioSourceStop' self-deadlocks on a global spinlock, permanently freezing all audio (plus two contributing defects in the same subsystem)` | filed #4 |
| 47 | `stride3d/stride 3632` | Core | `Unconstrained type instantiation via YAML tag resolution in asset deserializer` | filed #9 |
| 48 | `stride3d/stride 4164` | Graphics | `Scene with VideoComponent exits the application with STATUS_HEAP_CORRUPTION(0xc0000374)` | park: needs Windows D3D11 repro (Media Foundation heap corruption) |
| 49 | `stride3d/stride 4241` | GameStudio | `Game Studio freezes when launching a game with Effect Compiler log generation enabled` | park: needs Windows Game Studio repro and UI-thread dump |
| 50 | `stride3d/stride 1950` | GameStudio | `GameStudio resets files on file movement / order restructuring` | park: needs Windows, Game Studio repro only |
| 51 | `stride3d/stride 2635` | Core | `Large CPU Hang due to Stride.Core.Threading on Windows` | park: needs Windows, single-machine CPU spin, no repro |
| 52 | `stride3d/stride 1332` | Graphics | `AssetCompiler hanged on rebuild with GraphicsApi change` | park: no repro, needs a hang dump |
| 53 | `stride3d/stride 2595` | GameStudio | `Stride crashed while alt-tabbing from a script (in-engine editor)` | fixed |
| 54 | `stride3d/stride 2645` | GameStudio | `Crash due to null assembly reference.` | fixed |
| 55 | `stride3d/stride 2727` | UI | `Grid UI somtimes fails to SumStripAutoAndFixedSize with definitions was null` | filed #2 |
| 56 | `stride3d/stride 1785` | GameStudio | `Crash From Streaming` | park: not reproducible on master or release, native crash with no stack |
| 57 | `stride3d/stride 884` | GameStudio | `The built in IDE crashes if unable to compile on saving (Random Occurance)` | park: needs Windows, likely fixed upstream |

## S2 (ranks 58 to 134)

| Rank | Upstream | Area | Title | Status |
|---|---|---|---|---|
| 58 | `stride3d/stride 2496` | Other | `[Linux] Issue tracker for Stride Engine Samples` | park: needs GPU sample runs, tracker |
| 59 | `stride3d/stride 2268` | GameStudio | `Editor Scene Hierarchy Memory Leak` | park: needs Windows memory profile |
| 60 | `stride3d/stride 94` | GameStudio | `Editor camera stutters/does not process inputs` | park: needs Windows editor testing |
| 61 | `stride3d/stride 743` | GameStudio | `[Asset] Slightly complex prefabs and scenes are effectively unusable` | park: needs Windows, editor perf with no root cause |
| 62 | `stride3d/stride 201` | Asset | `[Request] Re-enable support for Asset Bundles` | feature idea, kept local (owner) |
| 63 | `stride3d/stride 325` | Graphics | `Black Black probably NaN error` | park: needs Windows/GPU RenderDoc, several NaN sources |
| 64 | `stride3d/stride 734` | Physics | `Thin collider shape passes through HeightfieldColliderShape` | filed #79 |
| 65 | `stride3d/stride 831` | Graphics | `No screen modes found error.` | park: needs Windows, hardware-specific no repro |
| 66 | `stride3d/stride 913` | GameStudio | `Game Studio spiking to 100% CPU usage every few minutes.` | park: needs Windows, root cause unknown |
| 67 | `stride3d/stride 1141` | GameStudio | `Error when starting from local build` | park: needs Windows, unreproducible VS debugger lock |
| 68 | `stride3d/stride 1883` | Launcher | `[Installer] Stride Installer fails to install required .NET Runtimes/SDKs` | feature idea, kept local (owner) |
| 69 | `stride3d/stride 2028` | Asset | `Moving the "Game Settings" asset` | feature idea, kept local (owner) |
| 70 | `stride3d/stride 2459` | Build | `Stride.Physics.Test.Windows and Stride.Engine.Test.Windows projects fail to build on branch master` | fixed |
| 71 | `stride3d/stride 2787` | Launcher | `Cannot install Stride 4.2` | park: Windows-only launcher install, no repro or root cause |
| 72 | `stride3d/stride 2862` | UI | `[UI] Button click events are raised inside of Draw()` | fixed |
| 73 | `stride3d/stride 2785` | Asset | `AddReferenceViewModel duplicate key exception when viewing entity` | filed #41 |
| 74 | `stride3d/stride 553` | Build | `Android Resource error` | park: needs Windows/Android, fix 68feaeb7a on master but unverified |
| 75 | `stride3d/stride 1711` | GameStudio | `Unexpected large memory usage when using large images` | park: needs Windows, no repro |
| 76 | `stride3d/stride 477` | Graphics | `[Material] Tesselation and displacement compatibility` | feature idea, kept local (owner) |
| 77 | `stride3d/stride 1316` | Physics | `Weird behavior of the physics CharacterComponent - SetVelocity()` | park: needs Windows, no measurable repro |
| 78 | `stride3d/stride 1492` | GameStudio | `Memory leak in navigation mesh builder` | filed #42 |
| 79 | `stride3d/stride 2516` | Asset | `Model importer regression with Collada file` | park: needs Windows, visual-only repro on upstream file |
| 80 | `stride3d/stride 2520` | Asset | `CompilerApp cannot build textures in OpenGLES (Android)` | fixed |
| 81 | `stride3d/stride 167` | Build | `Android Release mode build failure` | filed #73 on-hold |
| 82 | `stride3d/stride 252` | Graphics | `GraphicsCompositor is broken in some cases` | park: needs Windows, Game Studio repro |
| 83 | `stride3d/stride 794` | Audio | `AssetCompiler throws for ogg file with with unusual sampling rate` | filed #43 |
| 84 | `stride3d/stride 1915` | GameStudio | `Error when spamming Ctrl + S in integrated error (UPDATE: it's on whole stride, not only editor)` | fixed |
| 85 | `stride3d/stride 2382` | Shaders | `Shader Key Files not being generated due to System.IO.IOException: Pipe is broken` | park: needs Windows, not reproducible, VS package only |
| 86 | `stride3d/stride 2882` | Input | `There is a probability that the input cannot be read` | park: needs Windows, intermittent input, video-only report |
| 87 | `stride3d/stride 98` | Audio | `Issues with media library` | park: umbrella of 3 media bugs, needs split and Windows repro |
| 88 | `stride3d/stride 119` | Graphics | `Compressed cubemap textures end up black on Android` | fixed |
| 89 | `stride3d/stride 144` | Build | `UWP launch error for template project "System.TypeInitializationException"` | closed locally (UWP / 9_x dropped) |
| 90 | `stride3d/stride 206` | GameStudio | `Game Studio fails to build project for Android.` | park: needs Android device; deployer rewritten, likely obsolete |
| 91 | `stride3d/stride 290` | Graphics | `AO posteffect is broken on Intel GPU` | park: needs Windows (Intel iGPU only, no root cause) |
| 92 | `stride3d/stride 318` | Physics | `Processing large convex hulls causes error code -300` | filed #72 on-hold |
| 93 | `stride3d/stride 404` | Build | `Errors building appx package for UWP project` | fixed |
| 94 | `stride3d/stride 582` | Input | `No input/pointer events for touch devices via UWP` | park: needs Windows UWP touch device |
| 95 | `stride3d/stride 631` | Graphics | `[Vulkan] Memory management and object sharing issues` | fixed |
| 96 | `stride3d/stride 657` | Build | `[Build] Android build fails when trying to create default database` | park: needs Android device, reported frame gone on master |
| 97 | `stride3d/stride 684` | Graphics | `[UI] Support for OpenType text layout.` | rejected (owner: no new deps or native rebuilds) |
| 98 | `stride3d/stride 806` | GameStudio | `Asset references not restored correctly on editor hot reload` | park: needs Windows editor hot reload |
| 99 | `stride3d/stride 822` | GameStudio | `Stable memory leaks` | park: needs Windows profiler, no repro |
| 100 | `stride3d/stride 832` | Core | `[Core] EntityCloner Clone() should not clone references outsides of his tree` | filed #44 |
| 101 | `stride3d/stride 880` | Asset | `Single project game - RootRenderFeature cannot get properly deserialized` | park: needs Windows Game Studio repro, unverified on master |
| 102 | `stride3d/stride 905` | Graphics | `[Serializer] Error when instantiating a prefab with a Material with Transparency set` | park: error message lost (screenshot), no repro |
| 103 | `stride3d/stride 1079` | Graphics | `Video with FFMpeg cannot be played multiple times` | fixed |
| 104 | `stride3d/stride 1524` | Graphics | `Light probes break with multiple light bounces` | park: needs Windows (visual GPU bug, no headless repro) |
| 105 | `stride3d/stride 1635` | Core | `EntityComponent not getting values when being deserialized` | filed #45 |
| 106 | `stride3d/stride 1876` | Build | `[Runtime Build] Missing Dependencies: Stride.Graphics.RenderDocPlugin & Stride.Core.Tasks.exe` | fixed |
| 107 | `stride3d/stride 1882` | Asset | `[Asset] List mixing refs and inline values can fail to deserialize properly` | park: needs Windows, editor reload, no stack trace |
| 108 | `stride3d/stride 2024` | Audio | `Exception when entity with two references to the same sound is assigned a parent` | fixed |
| 109 | `stride3d/stride 2032` | Physics | `Rigidbody option "can sleep" disables collision checking after multiple alt-tabbing in and out of window` | park: needs Windows, alt-tab Bullet sleep repro |
| 110 | `stride3d/stride 2107` | GameStudio | `Using undo on an assembly reload causes various problems` | park: needs Windows, undo design choice |
| 111 | `stride3d/stride 2219` | iOS | `iOS Projects Fail to Build` | park: needs Mac (iOS build) |
| 112 | `stride3d/stride 2282` | Asset | `Can't load assets when the root asset/folder name has # prefix` | filed #46 |
| 113 | `stride3d/stride 2326` | Physics | `Nagivation doesnt work with static meshes` | park: needs Windows editor repro |
| 114 | `stride3d/stride 2361` | Asset | `Error when assets in different projects with the same relative path` | filed #47 |
| 115 | `stride3d/stride 2387` | GameStudio | `UI page with multiple buttons cause error` | park: needs Windows, logs only in upstream attachments |
| 116 | `stride3d/stride 2413` | Graphics | `Fullscreen is broken (sometimes?)` | park: needs Windows multi-monitor D3D11 |
| 117 | `stride3d/stride 2446` | Asset | `Model import failing 'Can only merge simple MeshDrawData'` | park: needs Windows (FBX repro model, FBX SDK) |
| 118 | `stride3d/stride 2485` | Graphics | `[ANDROID] Black skybox when "Generate mipmaps" is checked in Skybox texture` | park: needs Android device |
| 119 | `stride3d/stride 2566` | Shaders | `Shader extension does not work in 4.2.0.2282` | park: needs Windows VSIX rebuild |
| 120 | `stride3d/stride 2590` | Launcher | `Current Installer will not install studio` | park: needs Windows, likely user nuget.config |
| 121 | `stride3d/stride 2709` | Asset | `Moved/renamed Assets dont update UrlReference references` | filed #86 |
| 122 | `stride3d/stride 2729` | GameStudio | `Property Grid only updates properties that are directly touched by the user` | park: needs owner decision (grid refresh design, dependent properties) |
| 123 | `stride3d/stride 2918` | Graphics | `Velocity Buffer are broken on Instancing and Bepu Entities` | park: no repro (one-line report, video only) |
| 124 | `stride3d/stride 3026` | Graphics | `Frustrum culling with displacement issue` | filed #68 on-hold |
| 125 | `stride3d/stride 3310` | Build | `Android AssetCompiler fails to load android-arm64 assembly during build on Windows host` | park: needs Android |
| 126 | `stride3d/stride 3424` | GameStudio | `bug:Scene viewport goes blank after re-docking a floated scene editor` | fixed (0866ceef1, 03405ecea GameEngineHost) |
| 127 | `stride3d/stride 3487` | Asset | `Linux: Sub-scenes are not loaded after being added from the editor` | park: no repro or log, root cause unknown |
| 128 | `stride3d/stride 3503` | Core | `UPath equality and hashing disagree for Unicode paths, breaking settings lookup` | filed #54 |
| 129 | `stride3d/stride 4014` | Graphics | `Texture.GetData fails on a depth-stencil texture on Direct3D 12 and Vulkan` | filed #127 |
| 130 | `stride3d/stride 4103` | Graphics | `[Vulkan] A texture left in Common or UnorderedAccess by an earlier command list is sampled with the wrong descriptor layout` | park: needs owner decision (Vulkan layout tracking design, author asked to agree first) |
| 131 | `stride3d/stride 4142` | Graphics | `LocalReflections adds screen-space reflections on top of the environment specular` | park: needs owner decision (SSLR vs env specular pipeline design) |
| 132 | `stride3d/stride 630` | Graphics | `[Vulkan] WriteDiscard support` | filed #119 (buffer part fixed d54e27a60 CommandList.Vulkan.cs:2045; Dynamic texture WriteDiscard still vkMapMemory on DeviceLocal memory Com |
| 133 | `stride3d/stride 895` | GameStudio | `Stride can't find .Net Framework even when Visual Studio can and use it successfully` | fixed (.NET Framework no longer used: MSBuild comes from .NET SDK via MSBuildLocator, assets/Stride.Core.Assets/PackageSessionPublicHelper.c |
| 134 | `stride3d/stride 1004` | GameStudio | `GameStudio Fails to Display Components With Serialization Errors and Cannot Recover from Such Errors` | park: no repro (contributor could not reproduce on master; get/set collection props are descriptor members core/Stride.Core.Reflection/TypeD |

## S3 (ranks 135 to 343)

| Rank | Upstream | Area | Title | Status |
|---|---|---|---|---|
| 135 | `stride3d/stride 3374` | Shaders | `Voxel cone tracing doesn't work on 4.4.0-beta 5` | fixed |
| 136 | `stride3d/stride 672` | Launcher | `Unable to install Visual Studio plugin/Unable to fetch documentation` | fixed (launcher URLs on stride3d.net domains launcher/Stride.Launcher/Assets/Localization/Urls.resx:124,134,153, all return 200; VSIX packag |
| 137 | `stride3d/stride 1638` | Graphics | `[Graphics] Vertex buffers cannot be bound to compute shaders` | park: needs owner decision (feature: default raw views on vertex/index buffers; opt-in already exists via additionalFlags engine/Stride.Grap |
| 138 | `stride3d/stride 1493` | Graphics | `Exception when switching window from fullscreen to windowed mode` | fixed (reload lambdas that threw on device reset removed in e2b82657b; engine/Stride.Graphics/Data/TextureContentSerializer.cs has no reload |
| 139 | `stride3d/stride 2953` | GameStudio | `Copy/Paste of prefabs or archetypes loses overrides` | filed #129 |
| 140 | `stride3d/stride 301` | Asset | `EffectCompileLog is compiled into the Windows project` | fixed (existing log found in referenced projects, 87608ec61, editor/Stride.Assets.Editor.Wpf/EffectCompilerServerSession.cs:178-186) |
| 141 | `stride3d/stride 580` | Physics | `GameSettings and Xenko.Navigation settings` | park: no repro (editor no longer auto-adds Navigation settings; configurations only via user AddNewItemCommand editor/Stride.Assets.Editor/Q |
| 142 | `stride3d/stride 852` | Build | `Stride.Core.Shaders.dll access denied when running local build from launcher` | fixed (locked extracted package folder no longer aborts restore: assets/Stride.Core.Packages/NugetStore.cs:548-551 skips it; note that catch |
| 143 | `stride3d/stride 879` | Build | `Executable project is not considered for serialization type resolution` | filed #69 on-hold |
| 144 | `stride3d/stride 1496` | Graphics | `Discrepancy in type and size of parameters during (animation) updates` | filed #58 |
| 145 | `stride3d/stride 32` | Shaders | `Duplicate Shader Key Files` | fixed (shaders auto-discovered by the SDK, no csproj include or custom tool: sources/sdk/Stride.Build.Sdk/Sdk/Sdk.targets:171-181) |
| 146 | `stride3d/stride 168` | Graphics | `Poor performance on Android` | park: needs Android (perf of a desktop-tuned template on a low-end phone; FXAA and post effects in samples/Templates/TopDownRPG; enhancement |
| 147 | `stride3d/stride 187` | Shaders | `Low performance of shader compilation` | park: needs owner decision (shader compile perf is an enhancement; runtime compile path sources/shaders/Stride.Shaders.Compilers/EffectCompi |
| 148 | `stride3d/stride 215` | Launcher | `Remove Xenko from Visual Studio` | filed #121 (VSIX package never in removal list launcher/Stride.Launcher/Launcher.cs:259-267) |
| 149 | `stride3d/stride 223` | GameStudio | `[Editor] Missing field " Name " for Custom Vertex Stream in Material Property Editor` | duplicate of #112 |
| 150 | `stride3d/stride 317` | GameStudio | `[ProjCreation] Invalid project name generated (locale issue?)` | park: no repro (VS2017 MSBuild target missing; MSBuild now from .NET SDK assets/Stride.Core.Assets/PackageSessionPublicHelper.cs:105; report |
| 151 | `stride3d/stride 402` | Launcher | `[Launcher] Update conflict with locally compiled version` | park: no repro; NugetStore.cs:91-96 loads all enabled sources by design; upstream log shows the official package missing from nuget.org at t |
| 152 | `stride3d/stride 493` | Launcher | `[Launcher] Missing MSBuild installation` | fixed: MSBuild now comes from the .NET SDK, not VS Build Tools; PackageSessionPublicHelper.cs:90-119 (commit ac6e5afca) with a clear message |
| 153 | `stride3d/stride 597` | GameStudio | `[Gamestudio] Open asset file does not work` | fixed (rereview): Open asset file errors now show a dialog, SessionViewModel.Explore.cs:237-253 (missing file message, catch shows error box |
| 154 | `stride3d/stride 615` | GameStudio | `Game Studio scene error memory leak on closing sub-window` | filed #126 |
| 155 | `stride3d/stride 678` | Input | `[Input] Direct input controller OutOfRange` | fixed (rereview): bounds now clamped in sources/engine/Stride.Input/Windows/GameControllerDirectInput.cs:175 (buttons), :187 (axes), :196 (P |
| 156 | `stride3d/stride 707` | Graphics | `discrete GPU is skipped on laptops (with optimus dual-graphics?)` | fixed (5575f2733 Games: stop skipping the discrete GPU of a hybrid laptop; 9503c922a GPU preference; GraphicsAdapterFactory.Direct3D.cs:191 |
| 157 | `stride3d/stride 715` | Graphics | `can't scroll ScrollView of buttons (with mouse)` | park: needs owner decision (reporter solved: ScrollViewer in a Canvas has no height limit; mouse wheel scrolling is a new feature, plugins/U |
| 158 | `stride3d/stride 756` | Build | `Cannot Start Stride: Could not find a compatible version of MSBuild` | fixed: same as 493, PackageSessionPublicHelper.cs:90-119 resolves the .NET SDK MSBuild (commit ac6e5afca); VS 16+ no longer needed |
| 159 | `stride3d/stride 783` | Asset | `[Asset] Valid default UrlReference prevent building` | park: needs owner decision (pure logic, Linux-testable, but maintainers never chose a fix: accept code defaults vs non-public ctor vs lenien |
| 160 | `stride3d/stride 937` | Build | `Asset Compiler race condition at build time` | park: no repro (error fires only when two effects produce different bytecode for one URL; no repro project, root cause unknown) |
| 161 | `stride3d/stride 1051` | Build | `[Build] Stride.Core.Tasks fails on pack-assets on multiple projects` | park: no repro (2021 preview SDK build env issue) |
| 162 | `stride3d/stride 1147` | Graphics | `Game Window not resizing correctly (when AdaptBackBufferToScreen is set)` | park: needs Windows (window resize with AdaptBackBufferToScreen; fix also wants a property rename = API change) |
| 163 | `stride3d/stride 1370` | Asset | `AssetCompiler - allow TABS in sdpkg` | filed #57 |
| 164 | `stride3d/stride 1404` | Shaders | `[Shaders] SV_SampleIndex causes shader error` | filed #84 |
| 165 | `stride3d/stride 1453` | GameStudio | `Script editor seems broken, no syntax highlight` | park: needs Windows (GameStudio script editor, missing VC++ runtime) |
| 166 | `stride3d/stride 1484` | Build | `[Build] Core packages are not .NET Standard 2.0 anymore` | rejected (owner: netstandard2.0 downgrade) |
| 167 | `stride3d/stride 1559` | GameStudio | `Panel Clip To Bounds cause its content to not be rendered in worldspace UI and Editor` | park: needs owner decision (UI clip stencil vs read-only depth in ResourceResolver; no agreed fix design, needs GPU/editor check) |
| 168 | `stride3d/stride 2087` | Build | `Could not load file or assembly 'Stride.Core.AssemblyProcessor.dll'.` | park: needs Windows (UsingTask path escaping with parentheses in Windows user name) |
| 169 | `stride3d/stride 2154` | Build | `Stride's new library projects target uap10.0.16299 which causes build issues until manually fixed` | fixed: T4 ProjectLibrary template removed (commits 19008e819, d5cdd069d); library made by the stride-library template, StrideConfig.cs:56-11 |
| 170 | `stride3d/stride 2417` | GameStudio | `FSharp projects are removed from the solution when building from the engine` | fixed (rereview): solution writer now reconciles instead of rewriting, SolutionSerialization.cs:170-185 removes only projects the session dr |
| 171 | `stride3d/stride 2502` | Graphics | `Screen artifact from Light sources with shadow map PCF filter enabled` | filed #117 |
| 172 | `stride3d/stride 2672` | Core | `Plane constructors inconsistent` | filed #80 |
| 173 | `stride3d/stride 2908` | VSPackage | `[VS] Locally built VS extension does not probe for local nuget sources when retrieving Stride.VisualStudio.Commands version` | fixed (rereview): the in-proc extension path StrideCommandsProxy.FindStrideSdkDir is gone (commit 90eda1678); sources/tools/Stride.VisualStu |
| 174 | `stride3d/stride 2972` | Shaders | `Shader debug should turn off optimizations` | filed #116 |
| 175 | `stride3d/stride 3322` | Build | `Linux packaging: 'Stride.FreeImage' and 'Stride.Importer.3D' ship no Linux natives, asset compile fails until undocumented 'apt' packages are installed` | fixed (FreeImage removed 5c55d8b53/aff5b68c6; libassimp linux-x64 native deps/assimp/Stride.Dependencies.Assimp.nuspec:15, MeshConverter.cs: |
| 176 | `stride3d/stride 3482` | Input | `InputManager does not detect any gamepads` | park: needs Windows (DirectInput part fixed by 76b14b80c, GameControllerDirectInput.cs:53 SetCooperativeLevel(IntPtr.Zero, Background); Stea |
| 177 | `stride3d/stride 321` | Launcher | `tag the unlabeled buttons in the launcher` | feature idea, kept local (not filed) |
| 178 | `stride3d/stride 996` | Build | `Error: An exception occurred while generating the template.` | park: no repro; reporter never answered on a 4.0 beta, FPS template now in sources/templates/Stride.Templates.Games, no exception text to tr |
| 179 | `stride3d/stride 1084` | Build | `errors with uwp` | park: needs Windows (UWP build, Windows-only platform) |
| 180 | `stride3d/stride 1152` | Graphics | `[Math] Investigate possible near clip plane issues` | park: not a bug on master, near plane matches [0,1] depth projections |
| 181 | `stride3d/stride 1435` | Launcher | `Stride not starting.` | park: needs Windows (launcher VS plugin download, no repro) |
| 182 | `stride3d/stride 1533` | Build | `Allow overriding nuget config used by Stride` | feature idea, kept local (not filed) |
| 183 | `stride3d/stride 1555` | Graphics | `Suspicious code in Lambertian prefiltering compute` | filed #85 |
| 184 | `stride3d/stride 2940` | Launcher | `Install Version` | park: needs Windows (launcher nuget lock access, no repro) |
| 185 | `stride3d/stride 938` | Build | `Warning on asset build` | park: needs owner decision (SDL2-CS gone since Silk.NET switch f982b42cc, but warning still fires for any unprocessed class library at YamlA |
| 186 | `stride3d/stride 2938` | Graphics | `Make StrideCleanUI the default compositor setup` | feature idea, kept local (not filed) |
| 187 | `stride3d/stride 1468` | GameStudio | `Shader Reload Bug` | park: needs Windows (Game Studio shader reload in editor) |
| 188 | `stride3d/stride 1792` | Core | `Dispatcher.Sort is slower than Array.Sort (for expected uses)` | filed #66 on-hold |
| 189 | `stride3d/stride 336` | Asset | `Impossible to open blend files created in Blender 2.8` | park: needs owner decision (Blender .blend import is native Assimp; fix needs native rebuild, ruled out; export FBX/glTF is the workaround) |
| 190 | `stride3d/stride 480` | Physics | `Convex physics shapes do not scale along with the model when the model is scaled` | park: needs owner decision (Bullet asset colliders skip entity scale by design, CanScaleShape in PhysicsComponent.cs:480; asset shapes are s |
| 191 | `stride3d/stride 1321` | GameStudio | `[Build] Assembly processor issues should dump exception to editor build modal` | filed #96 |
| 192 | `stride3d/stride 1506` | Graphics | `Subsurface Scattering post process not correctly aligned with camera view` | filed #132 |
| 193 | `stride3d/stride 1541` | Graphics | `Native dependencies of 'Stride.Graphics' fail to get copied if 'StrideGraphicsAPI != "Direct3D11"'` | fixed |
| 194 | `stride3d/stride 1791` | Build | `Setting the .net SDK of a project to "net6.0" results in inconsistent controller behavior` | park: needs Windows (SDL path matches Xbox pads only by the "xinput" GUID prefix, GamePadLayoutXInput.cs:47-50 via GamePadLayouts.cs:45 and |
| 195 | `stride3d/stride 1913` | GameStudio | `Make "Add Component" button functional with multiple entities selected` | park: new feature, not filed (multi-select Add Component, AddEntityComponentView.axaml.cs:17-19 drives one entity) |
| 196 | `stride3d/stride 2152` | GameStudio | `Stride appears to assume that no nuget package source will be authenticated and falls over when encountering one.` | park: needs owner decision (restore fails on an unauthenticated private feed, VSProjectHelper.cs:240-268; only fix is RestoreIgnoreFailedSou |
| 197 | `stride3d/stride 952` | Build | `Build fails when BaseIntermediateOutputPath is absolute path (Stride.Core.Assets.CompilerApp.targets)` | fixed (Stride.AssetCompiler.targets:77 NormalizePath, commit 9304c115e) |
| 198 | `stride3d/stride 1666` | GameStudio | `glb import` | fixed |
| 199 | `stride3d/stride 2101` | Graphics | `Buffers of Models created by PrimitiveProceduralModelBase are not automatically collected` | filed #97 |
| 200 | `stride3d/stride 2354` | GameStudio | `Editor bug import asset warning bug within the game project` | filed #95 |
| 201 | `stride3d/stride 2498` | Graphics | `Point lights with light probes causes warning and performance degradation.` | filed #90 |
| 202 | `stride3d/stride 3016` | GameStudio | `Feature Request: support for projects with CPM enabled when Add Dependency is used in editor` | park: needs owner decision, CPM support is a feature request; cause PackageSession.cs:468 always writes Version on the PackageReference |
| 203 | `stride3d/stride 3171` | Core | `TrackingCollection.CollectionChanged fired too early when removing items` | filed #81 |
| 204 | `stride3d/stride 3301` | Graphics | `GraphicsProfile.Level_11_2 is unusable on Direct3D (invalid feature-level mapping)` | filed #55 |
| 205 | `stride3d/stride 3393` | Core | `TrackingDictionary.Remove(KeyValuePair) removes entries without notifying subscribers` | filed #56 |
| 206 | `stride3d/stride 69` | Build | `Error building Xenko.Assets.Tests2` | park: no repro, Xenko-era VS2017 x86 mismatch; Stride.Assets.Tests2.csproj:5 now pins win-x64 and the project is WPF/Windows-only |
| 207 | `stride3d/stride 134` | Graphics | `Multiple Instances of the same sprite flicker` | fixed, SpriteRenderFeature.cs:35 and :69 now use a ThreadLocal batch context per thread |
| 208 | `stride3d/stride 344` | Shaders | `[Build] Shader key files should not be generated for .xksl in contentFiles folder of nuget` | fixed, shader keys come from a Roslyn source generator (EffectGenerator.cs:38 AddSource), glob limited to the project folder (Stride.Shaders |
| 209 | `stride3d/stride 346` | GameStudio | `Undo Shortcut "Ctrl+Z" doesn't work on split Scene Editor` | park: needs Windows, WPF only; Undo is bound on the main window only (GameStudioWindow.xaml:187), floating AvalonDock windows do not get it |
| 210 | `stride3d/stride 388` | Launcher | `[Nuget] Weird working directory state when updating to xenko 3.0` | fixed, lock path is now LocalApplicationData/stride/nuget.lock (NugetStore.cs:602-604), not the working directory |
| 211 | `stride3d/stride 395` | Physics | `PhysicsComponent.UpdatePhysicsTransformation() adds extra offset to physics debug model` | filed #91 |
| 212 | `stride3d/stride 543` | Build | `[Mobile] Opening *.Android.sln / *.iOS.sln freezes visual studio` | fixed: build/Xenko.Android.sln and .iOS.sln gone; Android builds via sources/Stride.Android.slnf on SDK-style slnx, iOS solution removed |
| 213 | `stride3d/stride 540` | Build | `[Build] Gamestudio must build samples to generate them` | fixed: GameStudio imports sources/templates/Stride.Templates.GameStudioReferences.targets (Stride.GameStudio.csproj:160) which references Te |
| 214 | `stride3d/stride 653` | Build | `Xenko cant install bec of visual studio ERROR 1` | fixed: upstream commit 065b78b61 (Correct VS workload name and fix VS installer arguments) is in master history |
| 215 | `stride3d/stride 660` | Launcher | `Stride Installer use Xenko path` | fixed: sources/launcher/Setup/setup.aip:27 ProductName=Stride, 0 Xenko strings in setup.aip; installer path from APPDIR (setup.aip:48) |
| 216 | `stride3d/stride 681` | GameStudio | `UNDO script asset create can lose data if file is unsaved` | park: needs owner decision: asks for a new confirm dialog on undo of asset create (new feature, maintainers rejected); no bug in undo stack |
| 217 | `stride3d/stride 689` | Samples | `Sample game not working in release build` | park: no repro: x86 Windows is not a shipped target now, deps/BulletPhysics/dotnet has only win-x64 and win-arm64 libbulletc.dll (Stride.Phy |
| 218 | `stride3d/stride 702` | GameStudio | `GameStudio clean build fails at run.` | park: no repro: reporter fixed it by clearing .vs and NuGet cache; message thrown at sources/shared/Stride.NuGetResolver/NuGetAssemblyResolv |
| 219 | `stride3d/stride 708` | Graphics | `ModalElement "Overlay Rectangle" doesn't fill whole screen when window is resized` | park: no repro: sources/plugins/UI/Stride.UI/Renderers/DefaultModalElementRenderer.cs:32-34 draws overlay sized to context.Resolution, which |
| 220 | `stride3d/stride 717` | Graphics | `Lens flares gets screwed up when using GI Probes and setting Bounce to 2 when calculating GI.` | park: likely fixed, needs Windows GPU check |
| 221 | `stride3d/stride 730` | Build | `Follow Readme.md "Building from source" lead to slow build (due to test projects) and contains an error when Stride.sln is initially opened (because of a test project).` | fixed |
| 222 | `stride3d/stride 770` | Input | `MouseSDL does not update 'SurfaceSize' if window size changed` | fixed |
| 223 | `stride3d/stride 774` | GameStudio | `Unable to open scene separately in editor once added as a child scene by drag and drop.` | park: no repro (contributor cannot repro on master); AssetEditorsManager.cs:313-323 routes a child scene to the parent's multi-asset editor |
| 224 | `stride3d/stride 792` | Graphics | `DebugText.Print causes a GraphicsException at graphics profile Level_9_1` | park: needs Windows (D3D feature level 9_1 only; GraphicsDeviceFeatures.Direct3D11.cs:70,123-133; no Linux path) |
| 225 | `stride3d/stride 814` | Audio | `Click on short sound effect SoundInstance.Stop()` | park: no repro (thin report; SoundInstance.cs:277-281 is a plain native SourceStop, a de-click fade would be a new feature) |
| 226 | `stride3d/stride 827` | GameStudio | `Cannot create android project` | fixed |
| 227 | `stride3d/stride 833` | GameStudio | `[Editor] Opening source files inside *.Windows breaks the builtin text editor` | fixed |
| 228 | `stride3d/stride 975` | Graphics | `UI Strange Issues` | filed #87 |
| 229 | `stride3d/stride 1019` | Build | `Net5.0 game builds do not use Game.LaunchParameters (Command line arguments)` | park: no repro, LaunchParameters.cs:39 reads Environment.GetCommandLineArgs with nothing framework-specific (GameBase.cs:95) |
| 230 | `stride3d/stride 1047` | Build | `[AssemblyProcessor] Generic subclass of a generic class doesn't have a parent serializer` | filed #63 |
| 231 | `stride3d/stride 1056` | Build | `Assets compiler produce errors if nuget cache directory was changed` | filed #88 |
| 232 | `stride3d/stride 1133` | UI | `UI Library requires name to show in UI Page's library sidebar` | park: needs owner decision, unnamed roots are skipped by design (UILibraryEditorViewModel.cs:119-127, runtime UILibrary keyed by name UILibr |
| 233 | `stride3d/stride 1130` | UI | `Ui does not properly handle mouse-out from the ui itself.` | fixed |
| 234 | `stride3d/stride 1164` | Launcher | `Project in Launcher window sometimes disappears when selected` | fixed: launcher no longer writes the MRU on open and debounces reloads (GameStudioSettings.cs:93-101, commit c73b97395) |
| 235 | `stride3d/stride 1337` | GameStudio | `Opening project fails when property getter returns property instead of attribute` | park: no repro, user code infinite recursion; StackOverflow is uncatchable in .NET, getter call at PropertyDescriptor.cs:41-43 |
| 236 | `stride3d/stride 1378` | GameStudio | `Navigation-related stuff references Nav. groups when Nav. settings are missing` | filed #89 |
| 237 | `stride3d/stride 1403` | Graphics | `[PostFX] Fog blending with backgroung incorrect when MSAA enabled` | park: needs owner decision, post-MSAA fog reads one resolved depth sample against averaged color (FogEffect.sdsl:23-24, PostProcessingEffect |
| 238 | `stride3d/stride 1407` | Physics | `When the physical simulation frequency is reduced, the object starts to collapse into the collider (continuous collision detection enabled)` | park: no repro, video only; Bullet fixed-step loop Simulation.cs:1105-1107, no settings given |
| 239 | `stride3d/stride 1413` | Build | `Native UWP Build causes issues with nutc_driver.exe` | park: needs Windows (UWP .NET Native nutc_driver; uap10.0.16299 at sources/sdk/Stride.Build.Sdk/Sdk/Stride.Frameworks.props:8, Stride.Platfo |
| 240 | `stride3d/stride 1419` | Build | `TeamCity Android/iOS build` | fixed (TeamCity gone; CI installs workloads via .github/actions/stride-workload: .github/workflows/build-android.yml:54-56, build-ios.yml:42 |
| 241 | `stride3d/stride 1439` | Asset | `Additive animation 'both writing Animation_source_clip at the same time'` | park: no repro (attached log shows AdditiveAnimationCommand flagged writing Animation_source_clip, sources/engine/Stride.Assets.Models/Anima |
| 242 | `stride3d/stride 1508` | Graphics | `Clean UI with no post FX broken when no model present in the scene.` | park: no repro (depends on a third-party compositor recipe; warning is SceneCameraRenderer.cs:100 when the slot is empty after a scene switc |
| 243 | `stride3d/stride 1576` | Launcher | `Unable to connect to Stride server. Switching to offline mode…` | park: no repro (offline is inferred from zero packages, sources/launcher/Stride.Launcher/ViewModels/MainViewModel.cs:706-715, dialog now inc |
| 244 | `stride3d/stride 1695` | Physics | `Problem eliminating entities who happend to have more than one Collider` | filed #64 |
| 245 | `stride3d/stride 1728` | Input | `TextInputEvent.Text encoding for different languages` | park: needs Windows (default SDL path decodes UTF-8, sources/engine/Stride.Input/SDL/KeyboardSDL.cs:91; WinForms path uses W APIs, sources/e |
| 246 | `stride3d/stride 1753` | Launcher | `Stride Launcher Directs Users to Runtime Install When SDK is Missing` | fixed (missing SDK now reported by Stride with an SDK download link: sources/shared/Stride.NuGetResolver/DotNetHostSelector.cs:85, shown at |
| 247 | `stride3d/stride 1787` | GameStudio | `Session Creator does not properly clean up after it fails due to missing workload` | filed #94 |
| 248 | `stride3d/stride 1794` | Build | `Assets selected for custom bundle which aren't included in the build throw exception` | filed #65 |
| 249 | `stride3d/stride 1828` | GameStudio | `Zoom in the Assetpreview has no limits` | filed #92 |
| 250 | `stride3d/stride 1855` | Input | `Keys.NumpadEnter [Input]` | park: needs Windows. WinForms gives no separate VK for numpad Enter; fix is the extended-bit check in GetCorrectExtendedKey (sources/engine/ |
| 251 | `stride3d/stride 1884` | GameStudio | `[Launcher] When creating a new project, Stride doesn't allow you to unselect the Windows platform` | fixed: new-project platforms are free checkboxes, host pre-checked (sources/editor/Stride.Assets.Editor.Wpf/Templates/DotNetNewTemplateParam |
| 252 | `stride3d/stride 1935` | Input | `Spaming Mouse Rigthclick moves mouse by (-1, -1) coordinates` | park: needs Windows. Likely cause ClipCursor with zero-size rect Rect(x,y,x,y) (exclusive right/bottom) in MouseWinforms.cs:103 and :130 pul |
| 253 | `stride3d/stride 1945` | Graphics | `InstancingComponent: InstancingUserArray does work when using object initializer syntax` | filed #93 |
| 254 | `stride3d/stride 1944` | Asset | `[Assets] AssetCompiler uses spatialized flag for channel count` | rejected (owner: no new deps or native rebuilds) |
| 255 | `stride3d/stride 1975` | Input | `The KeyInput Event while a key is pressed and held are not available in the Input.KeyEvents collection.` | park: needs owner decision. WinForms drops auto-repeat on purpose (InputSourceWinforms.cs:102 MessageIsDownAutoRepeat return) while SDL forw |
| 256 | `stride3d/stride 2020` | Asset | `Assets not findable by Content.FileProvider.ListFiles(...)` | park: needs owner decision. By design per member: scene-placed prefabs are compile-time only, not in the bundle index that DatabaseFileProvi |
| 257 | `stride3d/stride 2029` | GameStudio | `Weird bug with using System.Text.Json for extended classes directly in projects with the Stride3d nuggets.` | park: no repro. User System.Text.Json converters in a game project break build and GameStudio load; screenshot only, no message or sample. A |
| 258 | `stride3d/stride 2035` | Physics | `ColliderShape.Offset setter does nothing` | park: no repro: offset path looks correct (Stride.Physics/ColliderShape.cs:64-69 UpdateLocalTransformations, Engine/PhysicsComponent.cs:489- |
| 259 | `stride3d/stride 2040` | Graphics | `Got Error when enable the GameProfiling` | fixed |
| 260 | `stride3d/stride 2076` | Physics | `Rigidbody sinks kinetic rigidbody when it moves randomly` | park: no repro: kinematic body is driven through the motion state (BulletPhysics Stride.Physics/Elements/RigidbodyComponent.cs:420 RigidBody |
| 261 | `stride3d/stride 2117` | Build | `build error if AssemblyOriginatorKeyFile property is set` | fixed |
| 262 | `stride3d/stride 2174` | Graphics | `Font Rendering: Inconsistent Kerning and Tracking between Offline and Runtime Rasterized Fonts` | fixed |
| 263 | `stride3d/stride 2173` | Graphics | `Font Rendering: Inconsistent Kerning between Dynamic and SDF fonts` | fixed |
| 264 | `stride3d/stride 2172` | Graphics | `Font Rendering: SDF Kerning and vertical Tracking incorrect` | fixed |
| 265 | `stride3d/stride 2171` | Graphics | `Font Rendering: Inconsistent Blending between font types` | filed #130 |
| 266 | `stride3d/stride 2190` | GameStudio | `Stride 4.2 built in Code Editor not able to find assemblies or defenitions` | park: needs Windows (WPF script editor on RoslynPad 5.0.0, sources/Directory.Packages.props:156-158, sources/editor/Stride.Assets.Editor.Wpf |
| 267 | `stride3d/stride 2260` | Graphics | `DebugPhysicsShapes not rendering in layers other than group0+ flickering` | park: needs GPU (no clear code cause; debug shapes stage set up in sources/plugins/BulletPhysics/Stride.Physics.Assets/Templates/Assets/Scri |
| 268 | `stride3d/stride 2275` | Audio | `Overflow Exception when getting SoundInstance position` | filed #123 |
| 269 | `stride3d/stride 2312` | Asset | `FBX Import Child Of Modifier is ignored` | park: no repro (fbx link dead; importer only reads node hierarchy, sources/tools/Stride.Importer.3D/MeshConverter.cs:995-1019; FBX has no Ch |
| 270 | `stride3d/stride 2324` | UI | `UI Stack panels in Visual Tree not updating order` | filed #98 |
| 271 | `stride3d/stride 2341` | GameStudio | `Empty classes break the editor instantiation dropdown` | park: no repro ('class X : I;' and '{ }' compile to identical IL; no source-level path found in sources/core/Stride.Core.CompilerServices/Ge |
| 272 | `stride3d/stride 2395` | Other | `Test Failures in Stride.Samples.Tests related to Missing Packages` | fixed (samples harness rewritten: tests/enduser/Stride.Samples.Tests/Generator/SampleGenerator.cs:27,72 uses TemplateManager, no package-fol |
| 273 | `stride3d/stride 2480` | Asset | `[ANDROID] Build for Android platform fails when using Graphic Profile other than Direct3D 9.2 or Direct3D 9.3` | fixed (likely: Android profile >= 10 now ASTC via astcenc, sources/engine/Stride.Assets/Textures/TextureHelper.cs:224-250, 7a26ab8e6; PVRTT |
| 274 | `stride3d/stride 2508` | Graphics | `Ignore Depth only works with a Alpha layer` | filed #111 |
| 275 | `stride3d/stride 2523` | Build | `Unable to build project with latest Visual Studio` | fixed |
| 276 | `stride3d/stride 2569` | UI | `EditText UI element IsSelectionActive throws object reference error` | filed #118 (replaces earlier "fixed": master drops the request silently) |
| 277 | `stride3d/stride 2580` | Physics | `Bepu colliders dont allow you to select meshes without colliders in the scene.` | park: needs owner decision (collider gizmo in picking group, CollidableGizmo.cs:181, wins over closer mesh; keep or drop gizmo picking) |
| 278 | `stride3d/stride 2584` | UI | `Improve SDF Font Outlines Rendering for Better Compatibility with Various Font Styles` | park: needs owner decision (outline = 8 offset redraws, DefaultTextBlockRenderer.cs:56-70; real fix is SDF shader redesign, enhancement) |
| 279 | `stride3d/stride 2587` | Core | `Heavy GC pressure with default GameProfiler script` | park: needs owner decision (perf, allocations in GameProfilingSystem.cs:110-191 not traced to a leak; on-hold class) |
| 280 | `stride3d/stride 2594` | GameStudio | `Material Vertex Stream Index and Name property are missing in editor` | filed #112 |
| 281 | `stride3d/stride 2602` | UI | `UI Element Delayed positioning when just parented` | park: no repro (one-frame layout path UIRenderFeature.cs:218-227, UIElement.cs:1240, Panel.cs:169-182 looks correct; reporter code only in i |
| 282 | `stride3d/stride 2646` | Asset | `Custom Assets wont create if not registered in the 'AssemblyRegistry'` | filed #125 |
| 283 | `stride3d/stride 2713` | Asset | `Custom Assets can't use inherited types as parameters.` | feature idea, kept local (not filed) |
| 284 | `stride3d/stride 2732` | GameStudio | `Can't properly reload text files after changes was made in Visual Studio.` | filed #104 |
| 285 | `stride3d/stride 2766` | Graphics | `Directional Light intensity cant handle max input value` | filed #131 |
| 286 | `stride3d/stride 2811` | Graphics | `Vulkan is not usable due to low/inconsistant FPS` | park: needs Windows/GPU: Vulkan FPS on Windows, no cause in code; present mode pick looks right (SwapChainGraphicsPresenter.Vulkan.cs:484-49 |
| 287 | `stride3d/stride 2814` | Physics | `CharacterController.IsGrounded seems buggy` | rejected (owner: no new deps or native rebuilds) |
| 288 | `stride3d/stride 2843` | GameStudio | `Recently added script not showing up in list of scripts` | park: needs Windows: new script missing from Add component needs VS2022 + WPF editor; may share the rename root cause filed for 2732 (Projec |
| 289 | `stride3d/stride 2856` | GameStudio | `Move to Resource popup doesn't show when importing via +Asset menu` | filed #103 |
| 290 | `stride3d/stride 2865` | Build | `Custom Asset library needs to be referenced directly or 'AssetCompiler' cant find assets.` | filed #125 |
| 291 | `stride3d/stride 2910` | Build | `Android 16 KB page size warning` | filed #122 |
| 292 | `stride3d/stride 2956` | Graphics | `Shadowmap rendering incorrect on D3D10.0 graphics profile` | park: needs Windows (D3D10.0-only shadow skew; directional caster at sources/engine/Stride.Rendering/Rendering/Shadows/ShadowMapCaster.sdfx: |
| 293 | `stride3d/stride 2979` | GameStudio | `Public variables are not updated on editor when changed on script` | park: needs owner decision (by design: editor keeps serialized values per instance; overrides reconciled only against a base asset, AssetPro |
| 294 | `stride3d/stride 3003` | Asset | `Sprite Sheet Asset Doesn’t Update After Modifying Source PNG` | fixed (commit 60e312401 added GetInputFiles, SpriteSheetAssetCompiler.cs:134-153, so source PNG changes rebuild the sheet) |
| 295 | `stride3d/stride 3019` | Graphics | `UI (Unicode font show result bug)` | park: needs owner decision (Myanmar needs complex-script shaping; SpriteFont maps one char to one glyph, sources/engine/Stride.Graphics/Spri |
| 296 | `stride3d/stride 3024` | Physics | `Collision size is affected by the parent object scale` | park: needs Windows (editor-only repro, cause unknown) |
| 297 | `stride3d/stride 3061` | Graphics | `Fog PostProcess Overwrites ParticleSystem and anything not in the depth buffer` | filed #133 |
| 298 | `stride3d/stride 3068` | Graphics | `Fix the VR Renderer For Worldspace UI Elements` | park: needs owner decision (labelled enhancement; VR world-space UI, UIRenderFeature.cs:118-189 single view path; new feature and needs VR G |
| 299 | `stride3d/stride 3083` | GameStudio | `[Editor] Thumbnail generation race condition with concurrent duplicate builds on asset import` | filed #61 |
| 300 | `stride3d/stride 3101` | Build | `Project Build Failed on a folder with spaces inside the folder name` | park: no repro (our own clone path contains spaces and builds on Linux; grep of Exec commands in .targets/.props/.csproj found no unquoted p |
| 301 | `stride3d/stride 3108` | UI | `UI Slider with a non-zero minimum value and Snap To Tick checked incorrectly subtracts the minimum value from any entered value` | fixed |
| 302 | `stride3d/stride 3119` | Shaders | `SDSL does not support Texture2D arrays as shader resources (array-of-texture)` | feature idea, kept local (owner) |
| 303 | `stride3d/stride 3175` | Physics | `BepuConfiguration.NewInstance - inconsistent behaviour` | fixed |
| 304 | `stride3d/stride 3213` | GameStudio | `Archetypes and Collection Ids not supported for arrays` | park: needs owner decision (known limitation guarded on purpose, sources/assets/Stride.Core.Assets/CollectionIdGenerator.cs:113-117; support |
| 305 | `stride3d/stride 3227` | Graphics | `Sprite disappears with non standard Center` | filed #59 |
| 306 | `stride3d/stride 3269` | Physics | `Make BepuSimulation.ThreadCount actually configurable` | fixed |
| 307 | `stride3d/stride 3319` | Graphics | `'Fog.SkipBackground' only exempts pixels at cleared depth exactly 1.0, any real sky dome is fogged flat; flag silently does nothing` | rewritten as bug fix, fork #99 edited in place |
| 308 | `stride3d/stride 3316` | Graphics | `'PostProcessingEffects' renders a garbage frame when FXAA is enabled over 'GraphicsCompositorHelper.CreateDefault' (disabled private range passes leave FXAA reading an unwritten render target)` | filed #60 |
| 309 | `stride3d/stride 3363` | Asset | `Repeated glb file updates in resources cause materials to be assigned incorrectly` | fixed |
| 310 | `stride3d/stride 3367` | GameStudio | `Engine complains about the project directory not existing, despite the fact it should create it.` | park: needs Windows (DotNetNewTemplateGenerator.cs:220 Directory.CreateDirectory is correct; FileNotFoundException only in Documents points |
| 311 | `stride3d/stride 3384` | Physics | `BepuPhysics: ConvexHullCollider applies the hull recentering offset without rotating it` | filed #62 |
| 312 | `stride3d/stride 3416` | Build | `NuGet upload loop can report success after an earlier package push fails` | fixed (.github/workflows/release.yml:449-452 checks $LASTEXITCODE after each dotnet nuget push and exits 1) |
| 313 | `stride3d/stride 3695` | Graphics | `Vulkan swap chain images lack MUTABLE_FORMAT_BIT, validation error on UNORM view of sRGB image` | filed #115 |
| 314 | `stride3d/stride 3815` | Input | `A released stick can stay deflected while the game is unfocused, when it settles just past a noisy rest value` | feature idea, kept local (owner) |
| 315 | `stride3d/stride 3936` | Graphics | `Improve terrain rendering` | park: needs owner decision (new feature: height-aware terrain tessellator for HeightfieldModelComponent.cs:24 uniform plane; not filed per o |
| 316 | `stride3d/stride 27` | GameStudio | `GameStudioThumbnailService.cs Debugger diagnostics break` | fixed (Debugger.Break removed, commit b51c850ab; GameStudioThumbnailService.cs:316 now just sets continuation) |
| 317 | `stride3d/stride 2283` | Graphics | `OpenGL ES 2 support dropped without official notice` | fixed (OpenGL and OpenGL ES backend removed, commit d332a5761; Stride.Graphics has only Direct3D11/12 and Vulkan) |
| 318 | `stride3d/stride 2327` | Launcher | `An error occurred while updating the launche` | park: no repro (launcher Newtonsoft GetSignature failure from 2024 build, MainViewModel.cs:424 catch path; no stack into our code, launcher |
| 319 | `stride3d/stride 1255` | GameStudio | `[Shader] Changes to shader in GameStudio are not always properly reloaded` | park: no repro; reload path EffectSystem.cs:298-362 debounces via recentlyModifiedShaders set and ChangesMissed reconcile, no clear defect f |
| 320 | `stride3d/stride 1322` | GameStudio | `[Serialization] Non-DataContract types should be shown differently in editor` | park: new feature (inspector hint for non-serialized members), not filed; serialization rule at Stride.Core.Reflection/TypeDescriptors/Objec |
| 321 | `stride3d/stride 2037` | Asset | `Blender file Import not working` | filed #124 |
| 322 | `stride3d/stride 2134` | UI | `When there are multiple identical UIs in my scene, why do all UIs respond when I click on different UIs?` | park: no repro; works as designed, a shared UIPage asset gives one RootElement to every entity (Stride.UI/Engine/UIComponent.cs:40, UIRender |
| 323 | `stride3d/stride 2334` | GameStudio | `[GameStudio] Investigate Quantum issue handled in PR #2307` | filed #107 |
| 324 | `stride3d/stride 2394` | GameStudio | `Issues with transforms/object selection/camera movement` | park: no repro (video only); camera Alt handling EditorGameEntityCameraService.cs:228, needs Windows editor repro |
| 325 | `stride3d/stride 2449` | Asset | `Grayscale textures for Non-windows platform` | fixed (7fbbd587c cross-platform DirectXTex; TextureTool.cs:40, TextureHelper.cs:309-312) |
| 326 | `stride3d/stride 2959` | GameStudio | `Scene that in included in "NewLibrary" can't change internal camera's slot` | filed #101 |
| 327 | `stride3d/stride 3010` | Build | `can not find metadata(.dll) file` | park: no repro; local VS install missing MSVC components, documented in docs/build/README.md:13-18 |
| 328 | `stride3d/stride 3017` | Build | `build in vs2026 error` | filed #102 |
| 329 | `stride3d/stride 3157` | Graphics | `Vsync frame latency issues` | park: needs Windows (desktop DXGI never sets frame latency, only UWP: SwapChainGraphicsPresenter.Direct3D.cs:700-710; D3D only, no Linux-tes |
| 330 | `stride3d/stride 3205` | Asset | `Importer does not apply all texture types to materials` | feature idea, kept local (not filed) |
| 331 | `stride3d/stride 3580` | Plugins | `Plugin stack: follow-ups before 4.5` | park: needs owner decision: upstream pre-4.5 checklist for the plugin stack, mostly API/package-layout calls; fork only partly has it (sourc |
| 332 | `stride3d/stride 3588` | GameStudio | `Game Studio: lists show only what the edited project can use` | park: needs owner decision (session-wide editor lists, multi-surface scoping design: AddAssetTemplateCollectionViewModel.cs:50, PackageTypeS |
| 333 | `stride3d/stride 3700` | Shaders | `ParameterKeys: split FindByName (lookup only) and GetOrCreate` | feature idea, kept local (owner) |
| 334 | `stride3d/stride 3735` | Shaders | `Effect keys: register and unregister per assembly (assembly reload, plugin unload)` | feature idea, kept local (owner) |
| 335 | `stride3d/stride 413` | Graphics | `Models created via a script behave unexpectedly with materials that have a normal map` | filed #128 |
| 336 | `stride3d/stride 398` | Launcher | `[Launcher] Can't switch between official and locally compiled (beta) version` | fixed (launcher lists dev builds separately: StrideDevVersionViewModel.cs:18, StrideVersionViewModel.cs:238) |
| 337 | `stride3d/stride 3317` | Graphics | `Vulkan backend has no multisampling at all, five independent hardcodes, not a capability gate; enabling caps turns the silent no-op into 'NotImplementedException'` | fixed (Vulkan MSAA wired: Texture.Vulkan.cs:295, PipelineState.Vulkan.cs:155, CommandList.Vulkan.cs:1649 CopyMultisample implemented) |
| 338 | `stride3d/stride 1065` | Build | `Stride Game Studio is looking for the Xamarin.Android.CSharp.targets file under the wrong path` | fixed (Android projects target net10.0-android, StrideConfig.cs:89; no Xamarin import left, StrideConfig.cs:41 is only a VS workload check) |
| 339 | `stride3d/stride 280` | Asset | `"Build and Run" button will fail to find derived material during build` | park: no repro (Build and Run rewritten: BuildAndRunViewModel.cs:38 builds through IGameProjectBuilder; derived-material case not reproducib |
| 340 | `stride3d/stride 1459` | GameStudio | `Feature Broken: Drag and Drop of scripts in Scene.` | park: no repro (maintainer could not reproduce on 4.2.0.2232; drop path Stride.Assets.Editor/ViewModels/EntityHierarchyEditorViewModel.cs, s |
| 341 | `stride3d/stride 1600` | Build | `Android Asset Compiler InvalidOperationException "Image size different than expected." GraphicsProfile.Level_10_0 and above doesn't compile.` | fixed |
| 342 | `stride3d/stride 3321` | Graphics | `'Texture.Save' / image encode routes through GDI+ ('System.Drawing'), throws 'PlatformNotSupportedException' on Linux/.NET 7+` | fixed |
| 343 | `stride3d/stride 1772` | Build | `Assembly Processor crashs with Locked Files` | park: no repro (reporter and maintainer both could not reproduce; file lock held by Stride.NuGetLoader layout in sources/shared/LoaderToolLo |

## S4 (ranks 344 to 644)

| Rank | Upstream | Area | Title | Status |
|---|---|---|---|---|
| 344 | `stride3d/stride 367` | Samples | `[Samples] Fix samples' camera controllers` | feature idea, kept local (owner) |
| 345 | `stride3d/stride 204` | Launcher | `Xenko still shows privacy agreement popup even when running 3.0.0.5-dev` | feature idea, kept local (not filed) |
| 346 | `stride3d/stride 501` | Graphics | `CullingMask not available on light source (Point/Spot/Directional)` | feature idea, kept local (not filed) |
| 347 | `stride3d/stride 1628` | GameStudio | `classes with 2 generics create clutter in GameStudio.` | filed #100 |
| 348 | `stride3d/stride 3514` | Launcher | `Create Project` | park: needs owner decision (link list is fetched from doc.stride3d.net per version, sources/launcher/Stride.Launcher/ViewModels/Documentatio |
| 349 | `stride3d/stride 128` | GameStudio | `Easy for newcomers Epic` | feature idea, kept local (not filed) |
| 350 | `stride3d/stride 1922` | GameStudio | `Add Linux support for the Stride Game Studio` | feature idea, kept local (not filed) |
| 351 | `stride3d/stride 1394` | Build | `Getting the stride dependencies under control` | park: needs owner decision: epic to swap natives for NuGet packages, owner ruling bans new deps/native rebuilds (e.g. native LZ4 in sources/ |
| 352 | `stride3d/stride 132` | Core | `Entity Component System Epic` | feature idea, kept local (not filed) |
| 353 | `stride3d/stride 125` | Graphics | `GPU Raytracing pipeline` | feature idea, kept local (not filed) |
| 354 | `stride3d/stride 2767` | Linux | `‼️🔴𝐋 Linux support for the launcher and the editor` | feature idea, kept local (not filed) |
| 355 | `stride3d/stride 19` | GameStudio | `Visual Scripting Epic` | feature idea, kept local (not filed) |
| 356 | `stride3d/stride 39` | Graphics | `LOD: Add a LOD script` | feature idea, kept local (not filed) |
| 357 | `stride3d/stride 399` | Launcher | `[Launcher] Download and run xenko as one file` | feature idea, kept local (not filed) |
| 358 | `stride3d/stride 957` | Graphics | `OpenXR Support` | feature idea, kept local (not filed) |
| 359 | `stride3d/stride 376` | Shaders | `[Shader] Port VS plugin to open source editors or support it in gamestudio's text editor` | feature idea, kept local (not filed) |
| 360 | `stride3d/stride 986` | Build | `Making NET 5 code-only projects easier to setup.` | feature idea, kept local (not filed) |
| 361 | `stride3d/stride 1154` | Graphics | `Exclude UI from PostFx by default` | feature idea, kept local (not filed) |
| 362 | `stride3d/stride 86` | Docs | `Contributing guidelines (code style and file headers)` | fixed (code style and file header rules in AGENTS.md:30-46 plus .editorconfig:34-106; analyzer enforcement would add a dependency) |
| 363 | `stride3d/stride 3005` | Launcher | `Linux downloads when?` | feature idea, kept local (not filed) |
| 364 | `stride3d/stride 24` | Graphics | `Feature: Decals` | feature idea, kept local (not filed) |
| 365 | `stride3d/stride 18` | GameStudio | `Storyboards Epic` | feature idea, kept local (not filed) |
| 366 | `stride3d/stride 1383` | Build | `Address hundreds of compiler warnings` | filed #77 |
| 367 | `stride3d/stride 1621` | GameStudio | `Modify the concept of code assets in the editor` | feature idea, kept local (not filed) |
| 368 | `stride3d/stride 57` | GameStudio | `Android Build (F6) should not require a connected device.` | feature idea, kept local (not filed) |
| 369 | `stride3d/stride 274` | Samples | `[Template] Game Menu` | feature idea, kept local (not filed) |
| 370 | `stride3d/stride 354` | GameStudio | `Add PackageReference directly from Game Studio` | feature idea, kept local (not filed) |
| 371 | `stride3d/stride 370` | GameStudio | `[Settings] Restore Target Graphics Platform dropdown` | feature idea, kept local (not filed) |
| 372 | `stride3d/stride 856` | Launcher | `Improve installation process` | feature idea, kept local (not filed) |
| 373 | `stride3d/stride 950` | GameStudio | `Write GameStudio logs to a temporary folder` | filed #75 |
| 374 | `stride3d/stride 1570` | Other | `[RFC] Stride.Math with the new .NET 7 System.Numerics interfaces` | feature idea, kept local (owner) |
| 375 | `stride3d/stride 3283` | Other | `Force-push incident (2026-07-16): recovering the auto-closed PRs` | park: needs owner decision: upstream repo force-push/PR recovery notice, not a code bug; nothing on master to change (HEAD 935c01107) |
| 376 | `stride3d/stride 10` | Launcher | `Choose where install xenko` | feature idea, kept local (not filed) |
| 377 | `stride3d/stride 3` | Docs | `Plans on Updating your privacy policy?` | park: needs owner decision (legal rewrite of privacy policy; only link in code is sources/crashreport/Stride.CrashReport/CrashReportSender.c |
| 378 | `stride3d/stride 15` | Graphics | `Gold Image Testing Epic` | feature idea, kept local (not filed) |
| 379 | `stride3d/stride 118` | Core | `Start a script in the same frame that it was added.` | feature idea, kept local (not filed) |
| 380 | `stride3d/stride 157` | Shaders | `Shader code completion and coding experience improvements` | feature idea, kept local (not filed) |
| 381 | `stride3d/stride 147` | GameStudio | `[Enhancement] Save asset view options settings` | feature idea, kept local (not filed) |
| 382 | `stride3d/stride 240` | Samples | `Distribute sample templates as separate NuGet packages` | feature idea, kept local (not filed) |
| 383 | `stride3d/stride 239` | Samples | `Turn samples into NuGet packages` | feature idea, kept local (not filed) |
| 384 | `stride3d/stride 257` | Docs | `[Request] Video Tutorials` | park: needs owner decision (video tutorials are content, not code; docs linked from README.md:24) |
| 385 | `stride3d/stride 276` | Graphics | `Handle user defined IGraphicsDeviceManager` | feature idea, kept local (not filed) |
| 386 | `stride3d/stride 287` | Launcher | `[Launcher] Check for disabledPackageSources (in NuGet.config)` | feature idea, kept local (not filed) |
| 387 | `stride3d/stride 291` | Graphics | `Xenko matrix memory layout discussion` | feature idea, kept local (owner) |
| 388 | `stride3d/stride 474` | Asset | `Assimp Scene to Model` | feature idea, kept local (owner) |
| 389 | `stride3d/stride 962` | GameStudio | `Allow for readonly field in the inspector` | feature idea, kept local (not filed) |
| 390 | `stride3d/stride 964` | Shaders | `Add Triplanar Mapping as UV Coordinate source` | feature idea, kept local (not filed) |
| 391 | `stride3d/stride 1048` | Build | `Move codegen from AssemblyProcessor into Roslyn based solution` | park: needs owner decision: rewrite of Cecil codegen (sources/core/Stride.Core.AssemblyProcessor/SerializationProcessor.cs:37) to source gen |
| 392 | `stride3d/stride 1054` | Asset | `How can I create constraints for designer around a prefab structure?` | feature idea, kept local (not filed) |
| 393 | `stride3d/stride 1095` | Other | `[DOC] Clarify that setting entity parent to null removes it from the scene` | keep #105: docs-only is right, Parent=null detach is the invariant Entity.Scene setter relies on |
| 394 | `stride3d/stride 1197` | Asset | `Inventorise a basic UI around nuget packages 'community marketplace'` | feature idea, kept local (not filed) |
| 395 | `stride3d/stride 1208` | Shaders | `Create a source generator for shaders' cbuffer parameters generated files` | feature idea, kept local (not filed) |
| 396 | `stride3d/stride 1222` | Graphics | `(Multi)DrawIndirect support` | feature idea, kept local (not filed) |
| 397 | `stride3d/stride 1292` | Build | `Automated builds of the Visual Studio extension` | feature idea, kept local (not filed) |
| 398 | `stride3d/stride 1347` | Graphics | `How about improve usability of the SpriteComponent a little bit?` | feature idea, kept local (not filed) |
| 399 | `stride3d/stride 1372` | Build | `Please Add Simple Game Project that uses Source Code to main solution.` | feature idea, kept local (not filed) |
| 400 | `stride3d/stride 1399` | Core | `Easy One - Avoid Exception when AppSettings File is missing` | fixed |
| 401 | `stride3d/stride 1414` | Build | `[Mobile] Going forward with mobile support for Android and iOS` | feature idea, kept local (not filed) |
| 402 | `stride3d/stride 1422` | Build | `Problematic use of shared projects and code files` | park: needs owner decision: CS0436 from SharedAssemblyInfo linked into many assemblies (sources/shared/SharedAssemblyInfo.cs:3,27); real fix |
| 403 | `stride3d/stride 1518` | GameStudio | `Editor refactor: Where to store per-asset data that is editor only?` | park: needs owner decision. Design question, no bug; editor data already lives in asset-side types (sources/engine/Stride.Assets/Entities/En |
| 404 | `stride3d/stride 1568` | Graphics | `Multithreaded rendering` | feature idea, kept local (not filed) |
| 405 | `stride3d/stride 1619` | UI | `Allow "Uniform grid" properties to be reset to base value in UI editor` | park: needs Windows (WPF editor only) |
| 406 | `stride3d/stride 1815` | GameStudio | `[Legal] Tasklist for data collection opt-out` | feature idea, kept local (not filed) |
| 407 | `stride3d/stride 2895` | Launcher | `[Launcher] Make .NET version text with white colour` | feature idea, kept local (not filed) |
| 408 | `stride3d/stride 2906` | Graphics | `feat: Surface Monitor DPI Scaling in GraphicsOutput and Improve DPI Awareness` | feature idea, kept local (not filed) |
| 409 | `stride3d/stride 3428` | Graphics | `Graphics: a GPU preference API on GraphicsAdapter, and full screen on a hybrid laptop` | feature idea, kept local (not filed) |
| 410 | `stride3d/stride 3581` | Plugins | `Plugin stack: later improvements` | park: needs owner decision. Upstream umbrella of ~25 plugin-stack follow-ups, not one bug; split per item if wanted (e.g. EditorOverlay defa |
| 411 | `stride3d/stride 3582` | Launcher | `Can NOT get any version to install` | park: no repro (user-side launcher install failure, no log or OS details; reporter went silent after .NET 10 hint; launcher entry sources/la |
| 412 | `stride3d/stride 3686` | GameStudio | `[GameStudio] Add support for multiple scene views in editor` | feature idea, kept local (not filed) |
| 413 | `stride3d/stride 3976` | Core | `Proposal: use span and ref-based interop instead of 'GetPointer'` | feature idea, kept local (owner) |
| 414 | `stride3d/stride 1890` | Graphics | `why this simple shader crashes the game?` | park: no repro (user shader error: composes Texturing without the Material stream it needs; compiler reports it correctly via EffectSystem.c |
| 415 | `stride3d/stride 488` | GameStudio | `Rotation and scale should be from selection center` | feature idea, kept local (not filed) |
| 416 | `stride3d/stride 700` | GameStudio | `3d rotation gismo doesn't calculate which side you grab` | fixed (default rotation is circular, angle from grab point via Atan2 at Stride.Assets.Editor/AssetEditors/Gizmos/RotationGizmo.cs:195; linea |
| 417 | `stride3d/stride 747` | Core | `[Math] UInt -> Color might not behave as users might expect` | filed #74 |
| 418 | `stride3d/stride 771` | Graphics | `Can't RUN IN WPF` | filed #114 |
| 419 | `stride3d/stride 1338` | Build | `It generate wrong content in Resource.Designer.cs when build android project` | park: needs Android (Resource.Designer.cs is generated by the .NET Android toolchain; Stride only sets AndroidResgenNamespace at sources/eng |
| 420 | `stride3d/stride 2429` | GameStudio | `Contextual menu icons could be bigger` | park: needs Windows (WPF only: MenuItem icon ContentPresenter Margin="5,5" MaxHeight="14" at sources/presentation/Stride.Core.Presentation.W |
| 421 | `stride3d/stride 2538` | Build | `[Build] Add README to public NuGet Packages` | filed #106 |
| 422 | `stride3d/stride 2706` | Shaders | `RadiancePrefilteringGGXNoComputeEffect being unrolled in 4.2.2381` | park: needs Windows (fxc warning X3557 only from the D3D compiler; loop at sources/engine/Stride.Rendering/Rendering/ComputeEffect/GGXPrefil |
| 423 | `stride3d/stride 70` | Graphics | `Browser/Web as target platform` | feature idea, kept local (not filed) |
| 424 | `stride3d/stride 8` | GameStudio | `Is it planned to make the editor compatible with Linux and MacOS ?` | feature idea, kept local (not filed) |
| 425 | `stride3d/stride 20` | Core | `Script and Task improvements Epic` | feature idea, kept local (not filed) |
| 426 | `stride3d/stride 781` | GameStudio | `Improved F# Support` | feature idea, kept local (not filed) |
| 427 | `stride3d/stride 1629` | GameStudio | `[RFC] Migrate to AvaloniaUI` | feature idea, kept local (not filed) |
| 428 | `stride3d/stride 870` | Graphics | `Support for Custom render context` | feature idea, kept local (not filed) |
| 429 | `stride3d/stride 333` | GameStudio | `Adding a run in editor feature` | feature idea, kept local (not filed) |
| 430 | `stride3d/stride 1517` | Build | `Bring back UWP support` | feature idea, kept local (not filed) |
| 431 | `stride3d/stride 803` | Core | `Change how scripts are handled` | feature idea, kept local (not filed) |
| 432 | `stride3d/stride 1946` | Core | `'Arch-ECS' extension or integration` | feature idea, kept local (not filed) |
| 433 | `stride3d/stride 1994` | Core | `Consider moving to _privateField to follow the official C# style guide and reduce naming collisions` | feature idea, kept local (not filed) |
| 434 | `stride3d/stride 475` | GameStudio | `Suggestions for Game Studio UI` | feature idea, kept local (not filed) |
| 435 | `stride3d/stride 570` | GameStudio | `Collaboration with the AvalonStudio project ?` | feature idea, kept local (not filed) |
| 436 | `stride3d/stride 2552` | Physics | `Replace Bullet with Bepu Physics` | feature idea, kept local (not filed) |
| 437 | `stride3d/stride 103` | Animation | `[Feature Request] Build-in IK / Inverse Kinematic Solver` | feature idea, kept local (not filed) |
| 438 | `stride3d/stride 1575` | GameStudio | `Ctrl-C Ctrl-V in editor scene view for copy and paste` | feature idea, kept local (not filed) |
| 439 | `stride3d/stride 1726` | Other | `Wiki - Add the below so we know how to update contributors in Readme` | park: needs owner decision (upstream wiki note on all-contributors bot workflow for stride3d README; nothing in our code, README.md is ours |
| 440 | `stride3d/stride 1762` | Input | `Implementing the support of scancodes for key input instead of key codes` | feature idea, kept local (not filed) |
| 441 | `stride3d/stride 2184` | GameStudio | `feature that make you can multiply, divide, sum, subtract on float and int on the properties section` | feature idea, kept local (not filed) |
| 442 | `stride3d/stride 2939` | Asset | `Ask to delete source file when deleting an asset` | feature idea, kept local (not filed) |
| 443 | `stride3d/stride 29` | Core | `Include more helper methods.` | feature idea, kept local (not filed) |
| 444 | `stride3d/stride 28` | Graphics | `Re-purpose 'DebugTextSystem' to be a general debug system.` | feature idea, kept local (not filed) |
| 445 | `stride3d/stride 329` | Shaders | `Built-in way to use a vertex shader in a material.` | feature idea, kept local (not filed) |
| 446 | `stride3d/stride 1412` | Other | `Deprecate Vector*.Normalize()` | filed #82 |
| 447 | `stride3d/stride 1461` | Core | `Migrate away from using 'Stride.Core.Utilities'/'Stride.Core.Interop'` | feature idea, kept local (not filed) |
| 448 | `stride3d/stride 1487` | Core | `Stride.HostBuilder` | feature idea, kept local (not filed) |
| 449 | `stride3d/stride 1982` | Core | `Move to a more modern and consistent API using Spans` | feature idea, kept local (not filed) |
| 450 | `stride3d/stride 2155` | Core | `Annotate with nullable attributes` | feature idea, kept local (not filed) |
| 451 | `stride3d/stride 2378` | GameStudio | `When importing multiple assets, copy all assets to resources folder, rather than checking each asset on import.` | feature idea, kept local (not filed) |
| 452 | `stride3d/stride 2554` | Graphics | `Support Silk.NET` | feature idea, kept local (not filed) |
| 453 | `stride3d/stride 2553` | GameStudio | `Hierarchical FBX Importer` | feature idea, kept local (not filed) |
| 454 | `stride3d/stride 2576` | Core | `Major breaking changes tracking` | feature idea, kept local (not filed) |
| 455 | `stride3d/stride 2675` | GameStudio | `Solution filter ('*.slnf') support` | feature idea, kept local (not filed) |
| 456 | `stride3d/stride 2904` | UI | `[UI] Dropdown UI Element` | feature idea, kept local (not filed) |
| 457 | `stride3d/stride 3183` | Plugins | `Need ability to extend to the scene editor` | feature idea, kept local (not filed) |
| 458 | `stride3d/stride 272` | GameStudio | `[Editor] Option to open files from assets view with associated programs using double click` | feature idea, kept local (not filed) |
| 459 | `stride3d/stride 523` | GameStudio | `Option for scene editor's navigation control to match Blender viewport` | feature idea, kept local (not filed) |
| 460 | `stride3d/stride 1129` | Build | `[Build] Need to document build system` | park: needs owner decision (build system docs request; partly covered by docs/build/README.md:95 Linux section, but internals such as Stride |
| 461 | `stride3d/stride 1369` | GameStudio | `Allow including all assets as RootAsset with a flag` | feature idea, kept local (not filed) |
| 462 | `stride3d/stride 1488` | Core | `[RFC] Stride multithreading / Separate logic and windowing` | feature idea, kept local (not filed) |
| 463 | `stride3d/stride 1672` | Graphics | `Animation State Machine and Animation Mixing` | feature idea, kept local (not filed) |
| 464 | `stride3d/stride 1681` | Other | `XML Comments - Stride Docs build warnings` | park: no repro (docs warnings come from docfx build not in clone) |
| 465 | `stride3d/stride 1892` | GameStudio | `Allowing the assignment or unassignment of nullable fields in the inspector` | feature idea, kept local (not filed) |
| 466 | `stride3d/stride 1919` | GameStudio | `Very important (at least for me) - Automatically set to 0 if leaving int/float textbox empty then enter` | feature idea, kept local (not filed) |
| 467 | `stride3d/stride 2287` | Input | `Rename "Down" input methods for clarity from "Pressed"  (e.g. IsKeyDown, IsMouseButtonDown etc.)` | feature idea, kept local (not filed) |
| 468 | `stride3d/stride 2489` | Graphics | `[Discussion] What to do with Depth in Stride UI?` | feature idea, kept local (not filed) |
| 469 | `stride3d/stride 2499` | UI | `Stride.UI styling and control structure overhaul proposal` | feature idea, kept local (not filed) |
| 470 | `stride3d/stride 2655` | GameStudio | `Add clean button to gamestudio` | feature idea, kept local (not filed) |
| 471 | `stride3d/stride 2973` | Input | `XInput: Get rid of Microsoft.Management.Infrastructure` | feature idea, kept local (not filed) |
| 472 | `stride3d/stride 3182` | Build | `Audit & Harden GitHub Actions workflow permissions across stride3d org` | feature idea, kept local (not filed) |
| 473 | `stride3d/stride 138` | Physics | `Vehicle Physics (Bullet RaycastVehicle)` | feature idea, kept local (not filed) |
| 474 | `stride3d/stride 178` | GameStudio | `GameStudio: async asset loading` | feature idea, kept local (not filed) |
| 475 | `stride3d/stride 214` | Graphics | `[Graphics] Order-independent transparency support` | feature idea, kept local (not filed) |
| 476 | `stride3d/stride 253` | GameStudio | `[Editor] [Feature Request] A quick way to show/hide parts of the scene` | feature idea, kept local (not filed) |
| 477 | `stride3d/stride 357` | GameStudio | `Drag and drop material assets on entities to assign materials.` | feature idea, kept local (not filed) |
| 478 | `stride3d/stride 445` | Physics | `[Feature Request] Soft Body Physics Support` | feature idea, kept local (not filed) |
| 479 | `stride3d/stride 462` | Build | `Preprocessor directive defines for Xenko and platforms` | feature idea, kept local (not filed) |
| 480 | `stride3d/stride 516` | Launcher | `Install from Chocolatey` | feature idea, kept local (not filed) |
| 481 | `stride3d/stride 627` | Asset | `Root motion for rigged model animations exported from blender` | feature idea, kept local (not filed) |
| 482 | `stride3d/stride 802` | Launcher | `Use Directory.Build.props in project template to determine Stride version` | feature idea, kept local (not filed) |
| 483 | `stride3d/stride 820` | Graphics | `Allow shaders on skybox lights` | feature idea, kept local (not filed) |
| 484 | `stride3d/stride 1043` | Build | `Publish debug symbols to source link` | feature idea, kept local (not filed) |
| 485 | `stride3d/stride 1271` | Graphics | `Dynamic diffuse global illumination with light probes DDGI` | feature idea, kept local (not filed) |
| 486 | `stride3d/stride 1320` | Graphics | `Add AMD Fidelity FX Super Resolution shaders as PostProcess` | feature idea, kept local (not filed) |
| 487 | `stride3d/stride 1460` | GameStudio | `Show and allow editing of computed transforms in the editor` | feature idea, kept local (not filed) |
| 488 | `stride3d/stride 1471` | GameStudio | `Scene.Name = asset name by default` | feature idea, kept local (not filed) |
| 489 | `stride3d/stride 1679` | GameStudio | `[Debug] Reimplement debugger reattach` | feature idea, kept local (not filed) |
| 490 | `stride3d/stride 1760` | Audio | `API to list available audio devices` | feature idea, kept local (not filed) |
| 491 | `stride3d/stride 1835` | Build | `Roslyn analyzers and source generators (tracking)` | feature idea, kept local (not filed) |
| 492 | `stride3d/stride 1834` | Build | `Allow user projects to utilize asset packing` | feature idea, kept local (not filed) |
| 493 | `stride3d/stride 1859` | Asset | `Allow empty folders in Editor` | feature idea, kept local (not filed) |
| 494 | `stride3d/stride 2069` | Build | `NativeAOT compilation support for projects` | feature idea, kept local (not filed) |
| 495 | `stride3d/stride 2157` | Build | `Playstation and XBox?` | feature idea, kept local (not filed) |
| 496 | `stride3d/stride 2292` | Input | `Setup VirtualButtons, configs and config sets from the editor` | feature idea, kept local (not filed) |
| 497 | `stride3d/stride 2560` | GameStudio | `Editor feature: Vertex snapping when positioning objects` | feature idea, kept local (not filed) |
| 498 | `stride3d/stride 2628` | Audio | `Lazy-load audio engine` | feature idea, kept local (not filed) |
| 499 | `stride3d/stride 2770` | GameStudio | `Make the new editor online multiplayer` | feature idea, kept local (not filed) |
| 500 | `stride3d/stride 2883` | GameStudio | `About mouse hover issues` | park: needs owner decision (tooltip delay is WPF default; only AssetViewUserControl.xaml:38 sets InitialShowDelay=1; a global change is a UX |
| 501 | `stride3d/stride 3020` | GameStudio | `Feature request: Fully migrate away from Xamarin tooling` | feature idea, kept local (not filed) |
| 502 | `stride3d/stride 3145` | Serialization | `Improvements to the '[DataContract]' and '[DataContractIgnore]' attributes` | feature idea, kept local (not filed) |
| 503 | `stride3d/stride 3177` | GameStudio | `Support re-organizing components in GameStudio on Entities` | feature idea, kept local (not filed) |
| 504 | `stride3d/stride 3733` | GameStudio | `Sharing my Experimental Implementation of Custom Editors` | feature idea, kept local (not filed) |
| 505 | `stride3d/stride 21` | Graphics | `Multiscreen/Multiwindow rendering` | feature idea, kept local (not filed) |
| 506 | `stride3d/stride 16` | Build | `xUnit transition Epic` | park: needs owner decision. Epic; desktop runner exists (sources/tests/Stride.XunitRunner/StrideXunitRunner.cs), remaining iOS/Android/UWP r |
| 507 | `stride3d/stride 37` | Graphics | `LOD Epic` | feature idea, kept local (not filed) |
| 508 | `stride3d/stride 31` | GameStudio | `Be able to connect Events in Game studio.` | feature idea, kept local (not filed) |
| 509 | `stride3d/stride 106` | Graphics | `Epic Unified material system (UI, Sprites)` | feature idea, kept local (not filed) |
| 510 | `stride3d/stride 177` | GameStudio | `GameStudio: Allow external asset editing` | feature idea, kept local (not filed) |
| 511 | `stride3d/stride 193` | Launcher | `Launcher: ability to select minor version of Xenko` | feature idea, kept local (not filed) |
| 512 | `stride3d/stride 205` | Graphics | `[Request] Runtime texture quality controller` | feature idea, kept local (not filed) |
| 513 | `stride3d/stride 216` | GameStudio | `[Editor] Nodes list in skeleton properties panel is awkwardly positioned and the search feature is slow.` | feature idea, kept local (not filed) |
| 514 | `stride3d/stride 238` | Graphics | `[Rendering] Use multi view rendering for VR` | feature idea, kept local (not filed) |
| 515 | `stride3d/stride 304` | GameStudio | `When prefab instance is selected in scene view, should there be an option somewhere to quickly select the associated prefab in the Asset View/Edit prefab` | feature idea, kept local (not filed) |
| 516 | `stride3d/stride 303` | GameStudio | `Add ability to create a new prefab by dragging an object from the hierarchy into the Asset View` | feature idea, kept local (not filed) |
| 517 | `stride3d/stride 356` | GameStudio | `Box, lasso selection to select multiple entities in the scene editor` | feature idea, kept local (not filed) |
| 518 | `stride3d/stride 355` | GameStudio | `Make scene editor transformation mode shortcuts work without having to click on the viewport.` | feature idea, kept local (not filed) |
| 519 | `stride3d/stride 396` | GameStudio | `[GameStudio] Start project in release build` | feature idea, kept local (not filed) |
| 520 | `stride3d/stride 426` | Asset | `Investigate asset editing without loading .NET assemblies` | feature idea, kept local (not filed) |
| 521 | `stride3d/stride 449` | Graphics | `[Animation] Messy curve/animation/evaluator API` | feature idea, kept local (owner) |
| 522 | `stride3d/stride 454` | Input | `Pass raw keyboard information in KeyEvents` | feature idea, kept local (not filed) |
| 523 | `stride3d/stride 466` | Physics | `ColliderShape Assets from Sprite` | feature idea, kept local (not filed) |
| 524 | `stride3d/stride 467` | Physics | `Add a way to freeze specific rotations and positions in a rigidbody` | feature idea, kept local (not filed) |
| 525 | `stride3d/stride 518` | GameStudio | `[GameStudio] Add a way to clear the asset compiler cache.` | feature idea, kept local (not filed) |
| 526 | `stride3d/stride 522` | GameStudio | `Foliage editor/prefab bush.` | feature idea, kept local (not filed) |
| 527 | `stride3d/stride 560` | Asset | `Houdini engine integration` | feature idea, kept local (not filed) |
| 528 | `stride3d/stride 577` | Build | `Make Xenko.Engine.Events as an individual nugget package.` | feature idea, kept local (not filed) |
| 529 | `stride3d/stride 636` | Physics | `Tile map collision` | feature idea, kept local (not filed) |
| 530 | `stride3d/stride 647` | GameStudio | `Add validation/warning for DataContractMetadataTypeAttribute` | filed #78 |
| 531 | `stride3d/stride 675` | Graphics | `[Graphics] Clarify exceptions from selected API lacking support to run effects and other logic` | feature idea, kept local (not filed) |
| 532 | `stride3d/stride 682` | GameStudio | `Xenko window should remember monitor/window position (per project)` | feature idea, kept local (not filed) |
| 533 | `stride3d/stride 695` | GameStudio | `Clarify how to 'Select shader...' in property grid` | park: needs owner decision (UI wording/feature: placeholder "Select shader..." at Stride.Assets.Editor.Wpf/View/MaterialPropertyTemplates.xa |
| 534 | `stride3d/stride 698` | GameStudio | `single-pass-wireframes in shader` | feature idea, kept local (not filed) |
| 535 | `stride3d/stride 722` | Graphics | `Add Windows Mixed Reality support without UWP` | feature idea, kept local (not filed) |
| 536 | `stride3d/stride 758` | GameStudio | `Automatically disable gizmos` | feature idea, kept local (not filed) |
| 537 | `stride3d/stride 784` | GameStudio | `[GameStudio] Clear asset cache button` | feature idea, kept local (not filed) |
| 538 | `stride3d/stride 797` | Graphics | `Performance optimization for some cases when using instancing` | filed #67 on-hold |
| 539 | `stride3d/stride 800` | Graphics | `Polygonal lights, tube lights and lights enhancements.` | feature idea, kept local (not filed) |
| 540 | `stride3d/stride 867` | Asset | `Add "sledge-formats" as an optional module for Stride` | rejected (owner: no new deps or native rebuilds) |
| 541 | `stride3d/stride 874` | GameStudio | `Manage Component Order in Game Studio` | feature idea, kept local (not filed) |
| 542 | `stride3d/stride 886` | Linux | `linuxARM Support` | feature idea, kept local (not filed) |
| 543 | `stride3d/stride 889` | Build | `(Suggestion)Sub project defragmentation` | feature idea, kept local (not filed) |
| 544 | `stride3d/stride 948` | Build | `Fail clearly when building on unsupported frameworks, or with invalid property combinations` | feature idea, kept local (not filed) |
| 545 | `stride3d/stride 981` | GameStudio | `[Post 4.0] Use AssemblyLoadContext in AssemblyContainer` | park: needs owner decision. Partly done: AssemblyContainer already uses a per-assembly AssemblyLoadContext (sources/core/Stride.Core.Design/ |
| 546 | `stride3d/stride 1017` | Core | `Why not remove the sealed modifier from the Entity?` | feature idea, kept local (not filed) |
| 547 | `stride3d/stride 1058` | Graphics | `[Feature] Motion blur effect` | feature idea, kept local (not filed) |
| 548 | `stride3d/stride 1076` | Build | `Add F# template in samples` | feature idea, kept local (not filed) |
| 549 | `stride3d/stride 1132` | Asset | `Unhardcode font resolution` | feature idea, kept local (owner) |
| 550 | `stride3d/stride 1131` | Graphics | `Mouse cursor image unbounded from the game framerate` | feature idea, kept local (not filed) |
| 551 | `stride3d/stride 1153` | Physics | `[Physics] Simulation / Fixed Update tick` | feature idea, kept local (not filed) |
| 552 | `stride3d/stride 1216` | Graphics | `Spine integration` | feature idea, kept local (not filed) |
| 553 | `stride3d/stride 1226` | Other | `Stride contributors in README.md` | park: needs owner decision (upstream all-contributors README process, process not code; README.md and bot setup are an owner choice for the |
| 554 | `stride3d/stride 1262` | Graphics | `[Graphics] Make sure the different color spaces behave as expected` | feature idea, kept local (not filed) |
| 555 | `stride3d/stride 1270` | Graphics | `Hair strand rendering` | feature idea, kept local (not filed) |
| 556 | `stride3d/stride 1331` | Graphics | `[Graphics] Turn on 'Reconstruct Z' automatically based on texture provided` | feature idea, kept local (not filed) |
| 557 | `stride3d/stride 1398` | GameStudio | `Exception thrown during debugging as a means of conditional breakpoint in ContentManager` | fixed: debugger-only throw is gone; ContentManager.cs:679-680 ThrowAssetNotFound always logs+throws ContentManagerException, no Debugger.IsA |
| 558 | `stride3d/stride 1438` | Input | `VirtualKeyGroup Support for Modifier Type Keys` | feature idea, kept local (owner) |
| 559 | `stride3d/stride 1473` | Physics | `[Physics] Better naming scheme for PhysicsComponent.ColliderShape-s` | feature idea, kept local (not filed) |
| 560 | `stride3d/stride 1479` | Build | `Improve the building and use of the AssemblyProcessor dependency` | rejected (owner: no new deps or native rebuilds) |
| 561 | `stride3d/stride 1481` | Graphics | `[Rendering] Add DrawAuto and DrawIndirect for mesh drawing` | feature idea, kept local (not filed) |
| 562 | `stride3d/stride 1495` | Graphics | `Improve visual parity tests by adding a threshold` | feature idea, kept local (not filed) |
| 563 | `stride3d/stride 1510` | GameStudio | `Add context info to exception when MSBuild is not found` | filed #76 |
| 564 | `stride3d/stride 1534` | Graphics | `Tracking issue for mikktspace tangent generation` | feature idea, kept local (not filed) |
| 565 | `stride3d/stride 1553` | GameStudio | `[Editor] Font size option` | feature idea, kept local (not filed) |
| 566 | `stride3d/stride 1583` | GameStudio | `GameStudio to discover IProceduralModel classes from project files.` | feature idea, kept local (not filed) |
| 567 | `stride3d/stride 1602` | Build | `Drop support for 32bit architectures: armeabi-v7a and x86` | feature idea, kept local (not filed) |
| 568 | `stride3d/stride 1607` | GameStudio | `[FR] Left handed coordinate` | feature idea, kept local (not filed) |
| 569 | `stride3d/stride 1634` | GameStudio | `Centralized asset auto-export/auto-dumping for facilitating sync between team members` | feature idea, kept local (not filed) |
| 570 | `stride3d/stride 1649` | GameStudio | `Can not select Vulkan or DirectX 12 in Rendering Panel` | fixed: profile is labelled a feature level, sources/engine/Stride.Foundation/Graphics/GraphicsProfile.cs:30 Display("Level 9.1 ~ like Direct |
| 571 | `stride3d/stride 1771` | Build | `Stop failing build for unserializable assets` | feature idea, kept local (not filed) |
| 572 | `stride3d/stride 1779` | GameStudio | `Please change the "game preview" dropdown menu item to a tabbed window` | feature idea, kept local (not filed) |
| 573 | `stride3d/stride 1789` | GameStudio | `Enable panning in Editor Scene View while Alt-Keys are beeing pressed` | feature idea, kept local (not filed) |
| 574 | `stride3d/stride 1802` | Physics | `[Physics] Overlap shape test` | feature idea, kept local (not filed) |
| 575 | `stride3d/stride 1829` | Build | `Add Support for Embedding Unmanaged Assemblies using Costura.Fody` | feature idea, kept local (not filed) |
| 576 | `stride3d/stride 1836` | Core | `Use C# [ModuleInitializer]` | feature idea, kept local (not filed) |
| 577 | `stride3d/stride 1843` | Core | `ObjectDescriptor serialization support does lots of work but leaves result unused.` | fixed |
| 578 | `stride3d/stride 1870` | GameStudio | `Abstract type UX improvements` | feature idea, kept local (not filed) |
| 579 | `stride3d/stride 1914` | GameStudio | `Right click for component to find it in assets view or solution explorer` | feature idea, kept local (not filed) |
| 580 | `stride3d/stride 1947` | Build | `Hard time to find exe in game folder for players` | feature idea, kept local (not filed) |
| 581 | `stride3d/stride 1978` | Physics | `Ability to name Physics ColliderShapes` | feature idea, kept local (not filed) |
| 582 | `stride3d/stride 1985` | Build | `In CodeLibrary project, it's better to let user choose target platform` | feature idea, kept local (not filed) |
| 583 | `stride3d/stride 2018` | Build | `Windows on Arm support` | feature idea, kept local (not filed) |
| 584 | `stride3d/stride 2030` | Input | `[VR] OpenXR and WindowsMixedReality Haptic Feedback` | park: needs VR hardware |
| 585 | `stride3d/stride 2070` | Graphics | `Add support for OpenXR composition layers` | feature idea, kept local (not filed) |
| 586 | `stride3d/stride 2080` | Graphics | `How to generate shader source from material as text?` | park: no repro (usage question, works as documented: MaterialBlendLayerPerStageContext.cs:34-41 returns null when no layer added shader sour |
| 587 | `stride3d/stride 2135` | Core | `Activable equivalent of SyncScript` | feature idea, kept local (not filed) |
| 588 | `stride3d/stride 2156` | Core | `Review code annotations` | feature idea, kept local (not filed) |
| 589 | `stride3d/stride 2193` | GameStudio | `I would like the Stride engine to provide a 2D tilemap system.` | feature idea, kept local (not filed) |
| 590 | `stride3d/stride 2223` | UI | `Add a datetimepicker` | feature idea, kept local (not filed) |
| 591 | `stride3d/stride 2222` | UI | `Add some new "input type" and other additional options for EditText` | feature idea, kept local (not filed) |
| 592 | `stride3d/stride 2221` | UI | `Add a select type component (like html select or a dropdownmenu) component available to use in between the list of tools components` | feature idea, kept local (not filed) |
| 593 | `stride3d/stride 2228` | Core | `Better Mod Support` | feature idea, kept local (not filed) |
| 594 | `stride3d/stride 2234` | GameStudio | `Scope based editor window system` | feature idea, kept local (not filed) |
| 595 | `stride3d/stride 2240` | Graphics | `How to make android start full screen display` | park: needs Android (notch/cutout fill is a new feature; StrideActivity.cs:41 OnCreate sets no LayoutInDisplayCutoutMode, untestable on Linu |
| 596 | `stride3d/stride 2325` | Other | `FindName Mention that it may return the parent object of same name` | filed #108 |
| 597 | `stride3d/stride 2420` | Graphics | `Occlusion culling Feature` | feature idea, kept local (not filed) |
| 598 | `stride3d/stride 2431` | GameStudio | `Property Grid Expand Inconsistencies` | feature idea, kept local (not filed) |
| 599 | `stride3d/stride 2430` | GameStudio | `Property Grid Summary Area, user experience suggestions.` | feature idea, kept local (not filed) |
| 600 | `stride3d/stride 2438` | GameStudio | `[FEATURE REQUEST] Add a button to update navigation mesh.` | feature idea, kept local (not filed) |
| 601 | `stride3d/stride 2452` | Other | `[Docs] Update Entity.cs XML Comments` | filed #109 |
| 602 | `stride3d/stride 2462` | Physics | `[Physics] Cleanup fix for recursive reattach issue in PR #2439` | park: needs owner decision. Vague cleanup of Bullet ReAttach (sources/plugins/BulletPhysics/Stride.Physics/Engine/PhysicsComponent.cs:699, E |
| 603 | `stride3d/stride 2469` | Other | `Update the FPS template to include an example of Gun/arms Clipping` | feature idea, kept local (not filed) |
| 604 | `stride3d/stride 2478` | GameStudio | `[FEATURE REQUEST]Add Customizable Key Remapping to the Editor via a Config File` | feature idea, kept local (not filed) |
| 605 | `stride3d/stride 2495` | Physics | `BepuPhysics: Inertia Tensor-Based Rotation Lock in 2D Physics` | feature idea, kept local (not filed) |
| 606 | `stride3d/stride 2544` | Other | `Bepu: New Physics Sample Project` | feature idea, kept local (not filed) |
| 607 | `stride3d/stride 2543` | Physics | `Bepu: Bug Fixes and Advanced Integration` | feature idea, kept local (not filed) |
| 608 | `stride3d/stride 2551` | Graphics | `Open XR support` | feature idea, kept local (not filed) |
| 609 | `stride3d/stride 2561` | GameStudio | `Editor feature: Object placement on colliders` | feature idea, kept local (not filed) |
| 610 | `stride3d/stride 2572` | Core | `EventReciever method, that would return all the latest event asynchronously. (ReceiveAllAsync() wanted)` | feature idea, kept local (owner) |
| 611 | `stride3d/stride 2641` | UI | `New UI Layout System` | feature idea, kept local (not filed) |
| 612 | `stride3d/stride 2652` | UI | `Generic UIElement.FindName` | feature idea, kept local (owner) |
| 613 | `stride3d/stride 2677` | Physics | `Bepu: Default values for constraints.` | feature idea, kept local (not filed) |
| 614 | `stride3d/stride 2679` | Other | `[Docs] Update year in LICENSE.md` | filed #110 |
| 615 | `stride3d/stride 2708` | Physics | `Bepu : BodyComponent binding to Bone for Ragdoll` | feature idea, kept local (not filed) |
| 616 | `stride3d/stride 2750` | GameStudio | `❕🟠𝐋 Improve test coverage of presentation projects` | park: needs owner decision. Empty-body coverage task, no scope (sources/presentation/Stride.Core.Presentation*.Tests exist) |
| 617 | `stride3d/stride 2748` | Core | `❕🟠𝐋 Improve test coverage of core design projects` | park: needs owner decision. Empty-body coverage task, no scope (core design projects e.g. sources/core/Stride.Core.Design) |
| 618 | `stride3d/stride 2769` | GameStudio | `Make the new editor look nice` | feature idea, kept local (not filed) |
| 619 | `stride3d/stride 2891` | Core | `[Chore] - Stride.Graphics - Upgrade/Remove SharpDX` | fixed (SharpDX.Direct3D11/12/D3DCompiler gone: sources/Directory.Packages.props:31-32 keeps only DirectInput/XInput, removed in 6aeea31f0) |
| 620 | `stride3d/stride 2960` | GameStudio | `Editor rewrite: clean up sdpkg management workflow` | feature idea, kept local (not filed) |
| 621 | `stride3d/stride 3065` | GameStudio | `Feature Request: Support re-orderable list property values in GameStudio` | feature idea, kept local (not filed) |
| 622 | `stride3d/stride 3064` | GameStudio | `Feature Request: Support palettes in color picker outside recompiling source` | feature idea, kept local (not filed) |
| 623 | `stride3d/stride 3086` | UI | `Feature request: Unknown design resolution of the Page` | feature idea, kept local (not filed) |
| 624 | `stride3d/stride 3123` | Build | `Remove Nuget for smoother development (Does not mean abandon Nuget for getting packages)` | feature idea, kept local (not filed) |
| 625 | `stride3d/stride 3185` | GameStudio | `Support conditional DataMembers in GameStudio` | feature idea, kept local (not filed) |
| 626 | `stride3d/stride 3191` | GameStudio | `Better way of adding an 'Enabled' property on a component.` | feature idea, kept local (not filed) |
| 627 | `stride3d/stride 3225` | Core | `future: Review and modernize 'ProcessStartInfo' usage for .NET 11/12 process API improvements` | park: needs owner decision (.NET 11 not adopted, global.json:3 is SDK 10.0.100; modernization only, e.g. sources/shared/Stride.DotNetEnviron |
| 628 | `stride3d/stride 3299` | Graphics | `[RFC] A safe, blessed way for game systems to draw outside the render pipeline` | feature idea, kept local (not filed) |
| 629 | `stride3d/stride 3386` | Samples | `feat: Add ImplicitUsings and Nullable to default game templates` | feature idea, kept local (not filed) |
| 630 | `stride3d/stride 3419` | Linux | `Proton/Steam Deck compatibility` | feature idea, kept local (not filed) |
| 631 | `stride3d/stride 3489` | GameStudio | `Game Studio caption buttons not returning correct HT values on Windows` | feature idea, kept local (not filed) |
| 632 | `stride3d/stride 3499` | Input | `EditText implement copy/paste shortcuts (clipboard feat)` | feature idea, kept local (not filed) |
| 633 | `stride3d/stride 3589` | GameStudio | `Editor panels and toolbar buttons from a plugin` | feature idea, kept local (not filed) |
| 634 | `stride3d/stride 3587` | GameStudio | `Game Studio: plugin browser (find and add plugins from NuGet)` | feature idea, kept local (not filed) |
| 635 | `stride3d/stride 3675` | Graphics | `[Graphics] Switch to physical light units & Physical camera units` | feature idea, kept local (not filed) |
| 636 | `stride3d/stride 3778` | Physics | `Navigation support for Bepu` | feature idea, kept local (not filed) |
| 637 | `stride3d/stride 3794` | Asset | `Provide default behavior for asset compiler dependencies` | feature idea, kept local (not filed) |
| 638 | `stride3d/stride 3813` | Graphics | `Let blended materials use straight-alpha textures` | feature idea, kept local (not filed) |
| 639 | `stride3d/stride 3825` | Asset | `Research: import FBX with ufbx instead of Assimp` | feature idea, kept local (not filed) |
| 640 | `stride3d/stride 4199` | Build | `Research: how should the asset compiler get its dependencies?` | park: needs owner decision (research/design of asset compiler restore, sources/shared/Stride.NuGetResolver.UI/NuGetAssemblyResolver.private. |
| 641 | `stride3d/stride 339` | Graphics | `Morph Target Animation (blend shapes, shape keys)` | feature idea, kept local (not filed) |
| 642 | `stride3d/stride 2768` | UI | `Nine Slice support` | feature idea, kept local (not filed) |
| 643 | `stride3d/stride 80` | Samples | `Add a code-only sample` | feature idea, kept local (not filed) |
| 644 | `stride3d/stride 2224` | GameStudio | `Button in VisualStudio to open the GameEditor` | feature idea, kept local (not filed) |

## What the triage came to

| Outcome | S1 | S2 | S3 | S4 | Total |
|---|---:|---:|---:|---:|---:|
| `filed` | 20 | 15 | 53 | 13 | 101 |
| `fixed` | 13 | 12 | 56 | 7 | 88 |
| `park` | 23 | 44 | 86 | 31 | 184 |
| `feature idea` | 0 | 4 | 9 | 247 | 260 |
| `rejected` | 0 | 1 | 3 | 2 | 6 |
| `closed locally` | 1 | 1 | 0 | 0 | 2 |
| `other` | 0 | 0 | 2 | 1 | 3 |
| **Total** | **57** | **77** | **209** | **301** | **644** |

The `other` statuses are one-off notes: `duplicate of #112` and `rewritten as bug fix, fork #99 edited in place` in S3, and `keep #105` in S4.

Eight of the filed issues are on hold and must not be started: #70 (rank 29, S1), #71 (rank 30, S1), #73 (rank 81, S2), #72 (rank 92, S2), #68 (rank 124, S2), #69 (rank 143, S3), #66 (rank 188, S3) and #67 (rank 538, S4).
