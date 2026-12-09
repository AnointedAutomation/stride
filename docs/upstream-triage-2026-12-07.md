# Upstream Stride issue triage, 2026-12-07

Every open issue of the upstream Stride repository, as ranked on 2026-12-05 (644 issues), with what our triage did with each, after the full review of 2026-12-07. Upstream is named in plain text only; nothing was posted upstream.

This file holds S1, the 57 highest-ranked issues. S2, S3 and S4 follow the same columns for the rest of the ranking.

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

## What S1 came to

| Outcome | Issues |
|---|---:|
| `filed` | 20 |
| `fixed` | 13 |
| `park` | 23 |
| `closed locally` | 1 |
| **Total** | **57** |

Two of the filed issues are on hold and must not be started: #70 (rank 29) and #71 (rank 30).
