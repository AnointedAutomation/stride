# Stride unit test audit (Phase 1)

Read-only audit of the AnointedAutomation/stride fork, branch `master` at `935c011`
("Launcher: the bootstrapper's progress dialog says which step of the first start it is on").

No engine code and no test was changed by this audit. The only file written is this one.

## 0. What this audit could not do

Two inputs were not reachable from the environment the audit ran in:

- `/home/roku674/.claude/CLAUDE.md` and the rest of the Bible (`CLAUDE_TESTING.md` section 2c,
  the `testing-references/` files, `CLAUDE_LANGUAGES.md`, `CLAUDE_GIT.md`, `CLAUDE_STRIDE.md`).
- The user's local checkout at `/home/roku674/Anointed Automation LLC/stride`.

Both paths are on the user's own machine. The audit therefore ran against a fresh clone of
`https://github.com/AnointedAutomation/stride` (public fork, `master`, same commit as above) and
grades the suite against criteria stated explicitly in section 1, so that any point where the
Bible differs can be corrected rather than silently assumed. The verdicts below do not depend on
the Bible: they are counts and file references that anyone can re-run.

Nothing in here was produced by running the test suite. See section 9.

## 1. Method and what the numbers mean

Scanned: every `.csproj` under `sources/` and `tests/`, every `.cs` under every test project, and
the project reference graph.

- Test project: a project named `*.Tests`, `.Tests.*`, `*.Regression`, `*.TestRunner`, or living
  under `tests/`.
- Test method: a `[Fact]`, `[Theory]`, `[Test]`, `[TestMethod]` or `[DataTestMethod]` attribute,
  with the body extracted by brace matching over a source copy where comments and string literals
  (including C# raw strings) are masked. The first pass did not mask raw strings and overstated
  the "no assertion" count; every number below is from the corrected pass.
- "No direct assertion": the test body contains no `Assert.*`, `Assertions.*`, `.Should()` or
  `Verify(` call. This is a heuristic. Most of the 746 hits are not green theater: they delegate
  to a helper that asserts (`TestHelper.ExpectDiagnosticAsync`, `YamlTest.TestType`,
  `Helper.TestNonCollectionObjectNode`, `GameTestBase` image comparison). Every project on the
  offender list was opened by hand before being called an offender in section 6.
- "Public type never named in a test": a `public class/struct/interface/enum` in the project whose
  name appears nowhere in any test file. It is a proxy, not proof: platform-only types compiled out
  on other targets count as untested, and a name can be mentioned without being exercised.
- Risk and gap are 1 to 5 (section 3). Both are judgements, and the evidence column is what they
  rest on.

Test framework: xunit on every one of the 45 test projects that contain tests. No NUnit, no MSTest,
no mocking library anywhere in the repository (`Mock<>`, `Substitute.For`, `new Mock(` all zero).

## 2. Inventory

| Item | Count |
|---|---|
| Projects under `sources/` | 177 (139 source, 38 test) |
| Projects under `tests/` | 27 |
| Projects under `samples/` | 65, zero tests |
| Test projects with at least one test method | 45 |
| Test projects with no test methods (runners, comparators, fixtures) | 20 |
| Test methods (`[Fact]` + `[Theory]`) | 6,872 (535 theories) |
| Test source files / lines | 1,408 / 238,713 |
| Skipped tests (`[Fact(Skip = ...)]`, `[Theory(Skip = ...)]`) | 160 |
| `[Ignore]` attributes without a reason | 0 |
| Test bodies that are empty or only a `// TODO` | 23 (20 of them in `TestUPath.cs`) |
| Test bodies with no direct assertion | 746 (mostly helper-delegated, see section 1) |
| Test bodies that catch and still assert | 32 |
| Test bodies with `Thread.Sleep` / `Task.Delay` | 53 |
| Commented-out test attributes | 73 (52 of them in `Stride.Audio.Tests`) |
| Line coverage, unit lanes (CI, `tests/COVERAGE.md`) | 57.6% |
| Line coverage, all 9 lanes including samples and Game Studio | 64.6% |

Result: the suite is wide but shallow at the edges. Core data structures (math, collections, YAML,
assets) are tested heavily and often well. The engine's own runtime (rendering, game loop, shaders
parsing, input) is reached only through high-level tests, and three suites are almost entirely
switched off by `Skip`.

Lanes, from the filters in `sources/`:

- `Stride.Tests.Simple.slnf`: 12 projects (Core, Core.Design, Core.Mathematics, Core.Yaml,
  Core.Assets, Core.Assets.Quantum, BuildEngine, CompilerServices, CrashReport, Shaders,
  TextureConverter, Templates). This is the lane that runs without a graphics device.
- `Stride.Tests.Simple.Linux.slnf`: 14, the same plus Quantum and Presentation.Quantum.
- `Stride.Tests.Game.slnf`: 6 (Assets, Engine.NoAssets, Input, Audio, Navigation, Particles).
- Everything else (Graphics, Engine, UI, editor, presentation, physics) runs through the other
  filters and lanes, which need a Windows graphics device or a desktop.

## 3. Areas ranked by risk times gap

Risk: what breaks if this area is wrong (5 = crash, corruption or a hang in the engine's main
loop, concurrency or serialization; 3 = wrong rendering or content; 1 = tooling only).
Gap: how much public behavior has no test aimed at it.
Score = Risk x Gap.

| # | Area | Risk | Gap | Score | Evidence | Phase 2 action |
|---|---|---|---|---|---|---|
| 1 | `Stride.Rendering` | 5 | 5 | 25 | 48,343 lines, 2,743 public members, 555 public types, 392 (70%) never named in any test. No dedicated test project; reached only through engine and graphics tests. | New `Stride.Rendering.Tests`: render stage sorting, effect parameter keys and accessors, mesh draw batching, view/projection, culling |
| 2 | `Stride.Games` | 5 | 4 | 20 | 10,679 lines, 52 public types, 31 (59%) never named. Zero project references from any test project. Holds `GameSystemBase`, `GameSystemCollection`, `GameTime`. | New `Stride.Games.Tests`: game time, system collection ordering, update/draw scheduling, disposal order |
| 3 | `Stride.Shaders.Parsers` | 4 | 5 | 20 | 35,254 lines, 240 public types, 172 (71%) never named. Exercised only indirectly through `Stride.Shaders.Tests`. | Parser and validator tests: error positions, HLSL node coverage, malformed input |
| 4 | `Stride.Input` | 4 | 4 | 16 | 17,045 lines, 121 public types, 59 (48%) never named. 95 tests over capture, routing, settings and events; the platform backends are untested. | `Stride.Input.Tests`: axis and gesture math, device removal, event ordering, `InputManager` state machine |
| 5 | `Stride.VirtualReality` | 3 | 5 | 15 | 13,530 lines, 254 public types, 245 (96%) never named. | Device abstraction tests with a fake device; API surface tests for the VR compositor |
| 6 | `Stride.Core.MicroThreading` | 5 | 3 | 15 | 1,638 lines, 20 public types, 14 (70%) never named. `Stride.Core.Tests/TestMicroThread.cs` covers the scheduler at a high level only (2 `[Fact]` entry points, 3 commented-out async tests). This is the engine's cooperative scheduler. | Scheduler tests: yield ordering, cancellation, exception propagation, `Channel` backpressure, `SwitchTo`, re-entrancy |
| 7 | `Stride.Voxels`, `Stride.Video` | 3 | 5 | 15 | 4,483 and 4,691 lines, 87% and 75% of public types never named. | Decode and volume math tests with synthetic data; no device needed |
| 8 | `Stride.Core.IO`, `Stride.Core.Serialization`, `Stride.Core.Reflection` | 4 | 3 | 12 | 4,442 / 7,692 / 3,975 lines. 30%, 43%, 57% of public types never named. Partly covered through `Stride.Core.Tests`. | Serialization round trips, virtual file system edge cases, assembly scan behavior |
| 9 | `Stride.Core.Design` (`UPath`) | 3 | 4 | 12 | 20 `[Fact]` methods in `TestUPath.cs` have empty bodies with a `// TODO` (lines 99 to 481). `UPath` is the type every asset path goes through. | Fill all 20 tests, then falsify each against a broken `UPath` |
| 10 | `Stride.Physics` (Bullet) | 3 | 4 | 12 | 20,587 lines under `sources/plugins/BulletPhysics`, and 13 tests in `Stride.Physics.Tests`; no collision, shape or constraint tests. Bepu has 22. | Shape and collision matrix tests, constraint solving, ray casts |
| 11 | `Stride.Audio` | 3 | 4 | 12 | 27 skipped tests plus 52 commented-out test attributes; 36 of 45 remaining tests have no direct assertion. | Re-enable the skipped tests against a null audio device, add a fake device |
| 12 | `Stride.Core.BuildEngine` | 3 | 4 | 12 | 26 of 37 tests skipped. The build engine schedules the asset pipeline. | Fix the 26, then add cancellation and dependency tests |
| 13 | `Stride.Shaders` (compiler and effects) | 4 | 3 | 12 | 2,157 lines in `Stride.Shaders.Effects`, 209 public members, 11 types never named; 247 tests focus on the SPIR-V and effect compiler paths. | Effect key and reflection tests; effect parameter binding without a device |
| 14 | `Stride.UI` | 3 | 3 | 9 | 221 tests but 77 have no direct assertion: they call `UIElementLayeringTests.*` helpers. 5 skipped. | Make the layering assertions explicit; measure and arrange edge cases |
| 15 | `Stride.TextureConverter` | 2 | 5 | 10 | 74 of 122 tests skipped in 4 files, reason `"Need check"`. Their constructors start the native texture library and assert a capability on it, so the classes cannot run without that library. | Replace the skips with tests that do not need native code, or gate the class on a fixture |
| 16 | `Stride.Build.Tasks` | 2 | 5 | 10 | 2,138 lines, 117 public members, zero test project reach; runs in the build lane only. | MSBuild task tests, version and package reference validation |
| 17 | `Stride.Assets.Editor.Wpf` | 2 | 4 | 8 | 14,081 lines, 672 public members, no test project named after it. | Property editors and asset view models, headless |
| 18 | Editor screenshot tests (`tests/editor`) | 2 | 3 | 6 | One `[Theory]` orchestrator that spawns a WPF process and needs a visible desktop. | Nothing in this environment; see section 9 |

## 4. Public behavior with no test aimed at it

Ranked by lines of code. "Never named" is the share of public types in the project that no test file
mentions, as a proxy for untested surface.

| Project | Lines | Public members | Public types never named |
|---|---|---|---|
| `Stride.Rendering` | 48,343 | 2,743 | 392 of 555 (70%) |
| `Stride.Shaders.Parsers` | 35,254 | 2,117 | 172 of 240 (71%) |
| `Stride.Shaders.Spirv` | 161,847 | 13,664 | generated instruction tables; low value, do not target |
| `Stride.Core.Presentation.Wpf` | 27,129 | 1,822 | 5 test projects reach it, 201 tests in total |
| `Stride.VirtualReality` | 13,530 | 1,604 | 245 of 254 (96%) |
| `Stride.Games` | 10,679 | 487 | 31 of 52 (59%) |
| `Stride.Core.Assets.Presentation` | 6,845 | 353 | no direct test |
| `Stride.Assets.Presentation` | 5,008 | 166 | no direct test |
| `Stride.Voxels` | 4,483 | 365 | 65 of 74 (87%) |
| `Stride.Video` | 4,691 | 259 | 22 of 29 (75%) |
| `Stride.Core.IO` | 4,442 | 219 | 10 of 33 (30%) |
| `Stride.Importer.3D` | 4,191 | 83 | no test |
| `Stride.Core.Reflection` | 3,975 | 310 | 22 of 38 (57%) |
| `Stride.Core.Packages` | 3,784 | 233 | no test |
| `Stride.Core.Presentation.Wpf.Graph` | 3,033 | 142 | reached by 3 screenshot tests |
| `Stride.Heightfield` | 2,522 | 165 | no test |
| `Stride.NuGetResolver` | 1,947 | 69 | no test |
| `Stride.Assets.Templates` | 1,744 | 74 | reached only through template instantiation |

Projects with no test project in their reference graph at all: `Stride.Shaders.Spirv.Generators`,
`Stride.Build.Tasks`, `Stride.NuGetResolver`, `Stride.BepuPhysics.Navigation`,
`Stride.VisualStudio.Package`, `Stride.Launcher.Bootstrapper`, `Stride.Core.Translation.Extractor`,
`Stride.BepuPhysics.Soft`, `Stride.GameStudio.Avalonia.Desktop`, `Stride.StorageTool`,
`Stride.BepuPhysics._2D`, `Stride.PublicApiCheck`, plus several Visual Studio package assemblies.
Most are tooling and are lower priority than the runtime rows above.

Assemblies that no test loads, per `tests/COVERAGE.md`: `Stride.Cli`, `Stride.Launcher`,
`Stride.ConnectionRouter`, `Stride.EffectCompilerServer`, `Stride.Core.AssemblyProcessor`,
`Stride.Core.Tasks`, the source generators, and the Visual Studio package. A change there has no
unit-level safety net at all.

## 5. How much each area is covered

| Area | Source lines | Test projects | Test methods | Skipped |
|---|---|---|---|---|
| `sources/core` | 123,014 | 6 | 2,940 | 3 |
| `sources/engine` | 225,213 | 9 | 748 | 13 |
| `sources/shaders` | 215,029 | 1 | 247 | 0 |
| `sources/editor` | 154,811 | 8 | 1,035 | 0 |
| `sources/plugins` | 97,972 | 6 | 321 | 32 |
| `sources/presentation` | 58,474 | 4 | 343 | 4 |
| `sources/assets` | 43,466 | 2 | 740 | 6 |
| `sources/tools` | 20,520 | 1 | 122 | 74 |
| `sources/launcher` | 13,985 | 2 | 287 | 0 |
| `sources/buildengine` | 3,917 | 1 | 37 | 26 |
| `sources/crashreport` | 3,993 | 1 | 14 | 0 |
| `tests/enduser` | n/a | 3 | 37 | 2 |
| `tests/editor` | n/a | 1 | 1 | 0 |
| `samples` | 17,273 | 0 | 0 | n/a |

The engine block is the outlier: 225,213 source lines against 748 test methods, while `sources/core`
has 123,014 lines against 2,940. `sources/shaders` is 215,029 lines against 247 tests, much of it
generated tables, but `Stride.Shaders.Parsers` alone is 35,254 hand-written lines.

## 6. Tests that break the rulebook

Every item below was read in the file, not inferred from a count.

### Green theater: tests that cannot fail

1. `sources/core/Stride.Core.Design.Tests/TestUPath.cs`, 20 tests, lines 99 to 481:
   `TestUPathHasDrive`, `TestUPathIsFile`, `TestUPathPathType`, `TestUPathGetDrive`,
   `TestUPathEquals`, `TestUPathGetHashCode`, `TestUPathCompare`, `TestUPathToString`,
   `TestUPathToOSPath`, `TestUPathMakeRelative`, `TestUPathHasDirectoryChars`, `TestUPathIsValid`,
   `TestUFileGetDirectoryAndFileName`, `TestUFileGetFileName`, `TestUFileGetFileExtension`,
   `TestUFileGetFileNameWithExtension`, `TestUFileGetFullPathWithoutExtension`, `TestUFileIsValid`,
   `TestUDirectoryContains`, `TestUDirectoryGetDirectoryName`. Each body is `// TODO` and nothing
   else. They pass today and will pass with `UPath` deleted. This is the worst single block in the
   suite because `UPath` is on the asset path of every load.
2. `sources/core/Stride.Core.Tests/IO/TemporaryFileTests.cs:60` `Finalizer_DeletesFile`: the body
   is a comment explaining why the test was dropped, and no `Skip` attribute says so. A finalizer
   test that never finalizes, reported as a pass.
3. `sources/assets/Stride.Core.Assets.Tests/TestAssetReferenceCollection.cs:8`
   `TestCollectionAddRemove`: the whole body is commented out.
4. `sources/engine/Stride.Assets.Tests/TestPrefabAsset.cs:26` `TestSerialization`: commented-out
   body, and also skipped (the single skip in `Stride.Assets.Tests`, see section 5).

### Switched-off tests

5. `sources/tools/Stride.TextureConverter.Tests`: 74 of 122 tests skipped with
   `Skip = "Need check"`, across `ArrayTexLibraryTest.cs`, `AtlasTexLibraryTest.cs`,
   `DxtTexLibTest.cs`, `StbImageNextLibTest.cs` and others. This is the whole native texture
   library, off. A constructor in the same files calls `Assert.True(library.SupportBGRAOrder())`,
   so the surviving tests depend on native state too.
6. `sources/plugins/Audio/Stride.Audio.Tests`: 27 skipped tests in `TestAudioSystem.cs`,
   `TestAudioEmitterProcessor.cs`, `TestAudioListenerProcessor.cs`, `TestController.cs`, plus 52
   commented-out `[Fact]` lines in `TestSoundMusic.cs` (16), `TestSoundEffectInstance.cs` (13),
   `TestDynamicSoundEffectInstance.cs` (8), `TestAudioEngine.cs` (6),
   `TestInvalidationAudioContext.cs` (5), `TestSoundEffect.cs` (4). Audio is effectively untested.
7. `sources/buildengine/Stride.Core.BuildEngine.Tests`: 26 of 37 tests skipped, in `TestBuilder.cs`,
   `TestCancellation.cs`, `TestDependencies.cs`, `TestIO.cs` and others. The one area that needs
   cancellation and ordering tests has neither.
8. `sources/assets/Stride.Core.Assets.Tests`: 5 skipped, including `TestDependencyManager.cs`,
   which also has 8 commented-out tests, and `TestPackage.cs`, `TestTemplateManager.cs`.
9. `sources/engine/Stride.Engine.Tests`: 5 skipped, including `AnimationChannelTest.cs`,
   `TestStorage.cs`, `EventSystemTests.cs`, and `TestEntityManager.Benchmark.cs`.
10. `sources/plugins/UI/Stride.UI.Tests`: 5 skipped, including `ContentPresenterTests.cs`,
    `ImageButtonTests.cs`, `InSceneUITest.cs`, `MouseOverTest.cs`.
11. `sources/engine/Stride.Graphics.Tests.10_0`: 4 skipped (`MaterialTests.cs`,
    `NextGenTest1.cs`); `sources/engine/Stride.Graphics.Tests.11_0`: 1 skipped
    (`TestComputeShader.cs`).

### Assertions that do not test what the name claims

12. `sources/core/Stride.Core.Design.Tests/TestFileLock.cs:11` `TestFilelockWait`: creates and
   disposes locks, then asserts that a lock in a missing directory throws. It never has two
   holders and never waits, so the blocking `Wait` path is untested. `TestFileLockTryLockContends`
   in the same file does cover `TryLock` contention, so the gap is narrower than the file first
   suggests: only the waiting path has no test.
13. `sources/core/Stride.Core.Tests/TestMicroThread.cs`: the microthread scheduler has 2 `[Fact]`
   entry points, and three async tests are commented out (`TestAwaitDownloadAsync`,
   `TestWaitDownloadAsync`, `TestAwaitInsideWaitAsync`).
14. `sources/presentation/Stride.Core.Quantum.Tests/TestStructs.cs` and `TestCollections.cs`
   delegate every check to `Helper.TestNonCollectionObjectNode` and `Helper.TestMemberNode` with
   4 to 6 positional arguments. The same pattern covers 30 of 172 tests in `Stride.Core.Quantum.Tests`
   and 28 of 139 in `Stride.Core.Assets.Quantum.Tests`. The assertions are real, but the test reads
   as a call log: a wrong argument passes unnoticed, and a failure names the helper, not the
   behavior.
15. `sources/plugins/UI/Stride.UI.Tests/Layering/*`: 77 tests delegate to
   `UIElementLayeringTests.TestMeasureInvalidation` and similar. Same problem as 14, at larger
   scale.

### Timing and flakiness

16. 53 test bodies call `Thread.Sleep`, `Task.Delay` or `SpinWait`. Examples:
   `Stride.Core.Tests` (16 bodies), `Stride.Core.Design.Tests` (9), `Stride.Assets.Editor.Tests`
   (9). A sleep in a test is a race that has not lost yet.
17. 32 test bodies catch and then assert. Most are legitimate (`Assert.Throws`-style around a
   platform call), but each needs reading before it can be trusted. Sites to read first:
   `tests/enduser/Stride.Samples.Tests/UpgradeCorpusTests.cs:46`,
   `tests/enduser/Stride.Templates.Tests/StrideGameTemplateSmokeTests.cs:30`,
   `sources/core/Stride.Core.Design.Tests/TestFileLock.cs:11`.
18. What good looks like in this repository, and the model for Phase 2:
   `sources/engine/Stride.Graphics.Tests/TestUploadBufferThreads.cs` runs 8 threads behind a
   `Barrier`, forces upload buffer replacement mid-copy, collects failures from every thread and
   asserts outside the `catch`. `sources/core/Stride.Core.Tests/IO/VirtualFileSystemTests.cs`
   `Providers_CanBeRegisteredAndUnregisteredFromSeveralThreads` does the same for a registry with
   a `ConcurrentQueue` of errors. Two tests of this shape are worth more than fifty sleeps.

### Coverage shape

19. No test asserts on allocation, so "no garbage per frame" rules have no guard.
20. No test uses a fake or mock anywhere. That is defensible for an engine, but it means every
   device-dependent system is either skipped or runs only in CI with a GPU.
21. `tests/editor/Stride.Editor.Wpf.Tests` is a single `[Theory]` that shells out to
   `Stride.GameStudio.AutoTesting` and compares screenshots. It needs a visible desktop and
   Windows Graphics Capture, so it cannot run in Linux CI.

## 7. Worst offenders, shortest list

1. 20 empty `TestUPath` tests (section 6.1).
2. 74 skipped texture converter tests (6.5).
3. Audio: 27 skipped, 52 commented out, 36 of 45 remaining without a direct assertion (6.6).
4. Build engine: 26 of 37 skipped (6.7).
5. `Stride.Rendering`: 70% of 555 public types never named in a test, no test project (section 3 row 1).
6. `Stride.Games`: no test project references it at all (row 2).
7. `TestFilelockWait` never waits, so blocking lock contention has no test (6.12); `TestMicroThread` covers the scheduler through 2 entry points (6.13).
8. 53 sleep-based tests (6.16).
9. Helper-delegated assertion walls in Quantum and UI layering (6.14, 6.15).
10. `Stride.VirtualReality` at 96% unnamed public types, `Stride.Voxels` at 87%.

## 8. Proposed Phase 2 order

One branch and one PR per row, base `master`, branch `test/<area>`, estimate in points where
1 point is about 2 development hours. Every test gets a falsification step: break the production
code, watch the test fail, revert the break, per `TESTING_FALSIFICATION.md`. No `[Ignore]`, no
`Skip`, no warning suppression, no engine change to make a test pass. A real bug found on the way
becomes an issue on AnointedAutomation/stride with the failing test attached.

| Order | Branch | Scope | Est. |
|---|---|---|---|
| 1 | `test/core-upath` | Fill the 20 `TestUPath` tests and the 2 other empty tests; falsify each by breaking `UPath`, `TemporaryFile` and `AssetReferenceCollection` | 3 pts, ~6 h |
| 2 | `test/rendering-core` | New `Stride.Rendering.Tests`: render stage sorting and culling, effect parameter keys and `ParameterCollection` accessors, mesh draw batching, view and projection math | 13 pts, ~26 h |
| 3 | `test/games-loop` | New `Stride.Games.Tests`: `GameTime`, `GameSystemCollection` ordering, `GameSystemBase` update and draw, disposal order | 8 pts, ~16 h |
| 4 | `test/shaders-parsers` | Parse and validate tests for `Stride.Shaders.Parsers`: error positions, malformed input, node coverage | 10 pts, ~20 h |
| 5 | `test/input-core` | `InputManager` state machine, virtual buttons, axis and gesture math, device removal | 6 pts, ~12 h |
| 6 | `test/core-microthreading` | Scheduler ordering, cancellation, exception propagation, `Channel` backpressure, `SwitchTo`, re-entrancy | 6 pts, ~12 h |
| 7 | `test/audio-skips` | Re-enable the 27 skipped tests against a null device, restore the 52 commented-out ones or delete them with the reason recorded in the PR | 6 pts, ~12 h |
| 8 | `test/buildengine-skips` | The 26 skipped build engine tests, plus cancellation and dependency tests | 5 pts, ~10 h |
| 9 | `test/textureconverter-skips` | Replace 74 `"Need check"` skips with either real assertions or a fixture that states why the native library is absent | 5 pts, ~10 h |
| 10 | `test/ui-layering-direct` | Turn the 77 helper-delegated UI layering tests into direct assertions | 5 pts, ~10 h |
| 11 | `test/core-io-serialization` | Round trips and edge cases for `Stride.Core.IO`, `Stride.Core.Serialization`, `Stride.Core.Reflection` | 6 pts, ~12 h |
| 12 | `test/physics` | Bullet shape and collision matrix, constraints, ray casts; Bepu parity | 8 pts, ~16 h |
| 13 | `test/plugins-media` | `Stride.Voxels`, `Stride.Video`, `Stride.VirtualReality` with synthetic data and a fake device | 8 pts, ~16 h |

Total: about 89 points, roughly 178 development hours. Order 1 is deliberately small: it proves the
falsification protocol and the branch, build and CI setup on one PR before the large areas start.

## 9. Environment and feasibility for Phase 2

- The audit ran in a Linux container with 7.7 GB free and no .NET SDK installed. `global.json`
  pins SDK `10.0.100` with `rollForward: latestMinor`. Installing the SDK and restoring Stride is
  the first thing Phase 2 must prove, before promising tests that need to run.
- Only `Stride.Tests.Simple.Linux.slnf` (14 projects) is realistically runnable here. The graphics,
  engine, UI, editor and enduser lanes need Windows, a graphics device, or a desktop. Rows 2, 3, 4,
  5, 7, 10, 12 and 13 of section 8 therefore cannot be verified by running the suite in this
  environment. For those, falsification has to happen where they run, or the PR must say plainly
  that the tests were compiled but not run.
- Areas 1 and 3 (Rendering, Games) run in game lanes, not in Simple. A new rendering test project
  has to be added to the right filter and lane, or it will be dead code. That decision belongs in
  the first rendering PR.
- The 2019-era Windows-only tests (`FileLock`, audio, texture converter) cannot be re-enabled here
  without a Windows runner or a null-device abstraction.

## 10. Decisions needed before Phase 2

1. Which environment runs Phase 2? This Linux container can only prove the Simple lane. If the
   answer is the user's Windows machine, the branch and PR work stays the same but the build and
   falsification steps happen there.
2. Confirm the ordering of section 8, or cut it to the first three rows.
3. Provide the Bible files (section 0) so the criteria in section 6 can be checked against
   `CLAUDE_TESTING.md` section 2c rather than against the stated rubric.
4. For areas with no runnable lane here (rendering, games, input), decide whether a compile-only
   PR is acceptable or whether those rows wait for a Windows runner.
