# Stride unit test audit (Phase 1)

Read-only audit of the AnointedAutomation/stride fork, branch `master` at `935c011`
("Launcher: the bootstrapper's progress dialog says which step of the first start it is on").

No engine code and no test was changed by this audit. The only files written are this document
and the scan script `scripts/audit_tests.js`.

## 1. Method and what the numbers mean

Scanned: every test project's `.csproj` and `.cs` under `sources/` and `tests/`, and the project
reference graph.

- Test project: a project named `*.Tests`, `.Tests.*`, `*.Regression`, `*.TestRunner`, or living
  under `tests/`.
- Test method: a `[Fact]`, `[Theory]`, `[Test]`, `[TestMethod]` or `[DataTestMethod]` attribute,
  with the body extracted by brace matching over a source copy where comments and string literals
  (including C# raw strings) are masked. The first pass did not mask raw strings and overstated
  the "no assertion" count; every number below is from the corrected pass.
- "No direct assertion": the test body contains no `Assert.*`, `Assertions.*`, `.Should()` or
  `Verify(` call. This is a heuristic. Most of the 703 hits are not green theater: they delegate
  to a helper that asserts (`TestHelper.ExpectDiagnosticAsync`, `YamlTest.TestType`,
  `Helper.TestNonCollectionObjectNode`, `GameTestBase` image comparison). Section 6 lists the
  projects the script reports as offenders, with the same numbers as section 4.
- "Public type never named in a test": a `public class/struct/interface/enum` declared in the
  library the test project references (resolved through the `ProjectReference` graph, transitively)
  whose name appears nowhere in any test file. The test project's own fixture and test classes are
  not counted. It is a proxy, not proof: platform-only types compiled out on other targets count
  as untested, and a name can be mentioned without being exercised.
- Risk and gap are 1 to 5 (section 3). Both are judgements, and the evidence column is what they
  rest on.

Test framework: xunit on every one of the 44 test projects that contain tests (the script scans
48; 4 have no test methods). No NUnit, no MSTest, no mocking library anywhere in the repository
(`Mock<>`, `Substitute.For`, `new Mock(` all zero).

## 2. Inventory

| Item | Count |
|---|---|
| Projects under `sources/` | 177 (139 source, 38 test) |
| Projects under `tests/` | 27 |
| Projects under `samples/` | 65, zero tests |
| Test projects scanned by the script | 48 |
| Test projects with at least one test method | 44 |
| Test projects with no test methods in the script's scan | 4 (`Stride.Editor.Avalonia.Tests`, `Stride.Graphics.Regression`, `Stride.TestRunner`, `Stride.Tests.Combined`) |
| Test methods (all attribute kinds the script counts) | 6,714 |
| Test source files / lines | 1,408 / 238,713 |
| Skipped tests (`[Fact(Skip = ...)]`, `[Theory(Skip = ...)]`) | 155 |
| `[Ignore]` attributes without a reason | 0 |
| Empty test bodies (no code after comments are masked) | 79 (20 of them TODO-only UPath tests in `Stride.Core.Design.Tests/TestUPath.cs`) |
| Test bodies with no direct assertion | 703 (mostly helper-delegated, see section 1) |
| Test bodies that catch and still assert | 32 |
| Test bodies with `Thread.Sleep` / `Task.Delay` | 52 |
| Commented-out test attributes | 75 (58 of them in `Stride.Audio.Tests`) |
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
| 6 | `Stride.Core.MicroThreading` | 5 | 3 | 15 | 1,638 lines, 20 public types, 14 (70%) never named. `Stride.Core.Tests/TestMicroThread.cs` covers the scheduler at a high level only: 4 `[Theory]` entry points (`TestFunctions`, `TestExceptionsIgnore`, `TestExceptions`, `TestSyncs`), 1 active `[Fact]` (`TestTaskCompletionSource`) and 1 commented-out `[Fact]` (`TestSwitchToNewMicrothread`); the file also has 3 commented-out async helper methods. This is the engine's cooperative scheduler. | Scheduler tests: yield ordering, cancellation, exception propagation, `Channel` backpressure, `SwitchTo`, re-entrancy |
| 7 | `Stride.Voxels`, `Stride.Video` | 3 | 5 | 15 | 4,483 and 4,691 lines, 87% and 75% of public types never named. | Decode and volume math tests with synthetic data; no device needed |

## 4. Test project-by-project audit

The table is the exact output of `node scripts/audit_tests.js` at this commit. It adds the library
each test project tests (resolved through the `ProjectReference` graph) and the empty-body count.
`TOTAL` sums the 44 rows that have test methods; a library used by several test projects is counted
several times in its "Public type never named" column.

```text
| Project | Library under test | Test methods | No direct assertion | Empty body | Public type never named | Skipped | Sleep-based | Commented-out |
|---|---|---|---|---|---|---|---|---|
| Stride.Core.Assets.Quantum.Tests | Stride.Core.Assets.Quantum   | 139           | 28                   | 0           | 17                      | 1        | 0            | 0              |
| Stride.Core.Assets.Tests     | Stride.Core.Assets           | 533           | 14                   | 7           | 83                      | 5        | 1            | 9              |
| Stride.Core.BuildEngine.Tests | Stride.Core.BuildEngine.Common | 37            | 8                    | 0           | 20                      | 26       | 4            | 0              |
| Stride.Core.AssemblyProcessor.Tests | Stride.Core.AssemblyProcessor | 71            | 5                    | 0           | 9                       | 0        | 0            | 0              |
| Stride.Core.CompilerServices.Tests | Stride.Core.CompilerServices | 99            | 92                   | 0           | 2                       | 0        | 0            | 0              |
| Stride.Core.Design.Tests     | Stride.Core.Design           | 563           | 16                   | 20          | 33                      | 0        | 9            | 0              |
| Stride.Core.Mathematics.Tests | Stride.Core.Mathematics      | 1218          | 32                   | 0           | 3                       | 0        | 0            | 0              |
| Stride.Core.Tests            | Stride.Core                  | 725           | 18                   | 1           | 130                     | 2        | 16           | 0              |
| Stride.Core.Yaml.Tests       | Stride.Core.Yaml             | 268           | 117                  | 0           | 23                      | 1        | 0            | 3              |
| Stride.CrashReport.Tests     | Stride.CrashReport           | 16            | 0                    | 0           | 10                      | 0        | 0            | 0              |
| Stride.Assets.Editor.Avalonia.Tests | Stride.Assets.Editor.Avalonia | 4             | 0                    | 0           | 1                       | 0        | 0            | 0              |
| Stride.Assets.Editor.Tests   | Stride.Assets.Editor         | 392           | 17                   | 0           | 87                      | 0        | 8            | 0              |
| Stride.Core.Assets.Editor.Avalonia.Tests | Stride.Core.Assets.Editor.Avalonia | 7             | 0                    | 0           | 2                       | 0        | 0            | 0              |
| Stride.Core.Assets.Editor.Tests | Stride.Core.Assets.Editor    | 482           | 1                    | 0           | 49                      | 0        | 5            | 0              |
| Stride.Core.Assets.Editor.Wpf.Tests | Stride.Core.Assets.Editor.Wpf | 83            | 15                   | 0           | 99                      | 0        | 0            | 0              |
| Stride.Editor.Tests          | Stride.Editor                | 20            | 0                    | 0           | 26                      | 0        | 3            | 0              |
| Stride.GameStudio.Avalonia.Tests | Stride.GameStudio.Avalonia   | 18            | 0                    | 0           | 6                       | 0        | 0            | 0              |
| Stride.GameStudio.Tests      | Stride.GameStudio            | 29            | 1                    | 0           | 22                      | 0        | 0            | 0              |
| Stride.Assets.Tests          | Stride.Assets                | 313           | 44                   | 9           | 94                      | 1        | 0            | 0              |
| Stride.Engine.NoAssets.Tests | Stride.Engine                | 30            | 0                    | 0           | 137                     | 0        | 0            | 0              |
| Stride.Engine.Tests          | Stride.Engine                | 111           | 11                   | 0           | 137                     | 4        | 2            | 3              |
| Stride.Graphics.Tests.10_0   | Stride.Graphics              | 51            | 43                   | 5           | 188                     | 3        | 0            | 0              |
| Stride.Graphics.Tests.11_0   | Stride.Graphics              | 12            | 11                   | 0           | 188                     | 0        | 0            | 0              |
| Stride.Graphics.Tests.Backend | Stride.Graphics              | 9             | 1                    | 0           | 188                     | 0        | 0            | 0              |
| Stride.Graphics.Tests        | Stride.Graphics              | 93            | 36                   | 0           | 188                     | 1        | 0            | 0              |
| Stride.Input.Tests           | Stride.Input                 | 96            | 4                    | 0           | 50                      | 0        | 0            | 0              |
| Stride.Cli.Tests             | Stride.Cli                   | 17            | 0                    | 0           | 1                       | 0        | 0            | 0              |
| Stride.Launcher.Tests        | Stride.Launcher              | 229           | 0                    | 26          | 7                       | 0        | 1            | 0              |
| Stride.Audio.Tests           | Stride.Audio                 | 45            | 36                   | 0           | 17                      | 27       | 0            | 58             |
| Stride.BepuPhysics.Tests     | Stride.BepuPhysics           | 22            | 0                    | 0           | 34                      | 0        | 0            | 0              |
| Stride.Navigation.Tests      | Stride.Navigation            | 2             | 2                    | 0           | 20                      | 0        | 0            | 0              |
| Stride.Physics.Tests         | Stride.Physics               | 13            | 0                    | 0           | 75                      | 0        | 0            | 0              |
| Stride.Particles.Tests       | Stride.Particles             | 18            | 11                   | 0           | 77                      | 0        | 0            | 0              |
| Stride.UI.Tests              | Stride.UI                    | 221           | 77                   | 0           | 27                      | 4        | 0            | 0              |
| Stride.Core.Presentation.Avalonia.Tests | Stride.Core.Presentation.Avalonia | 53            | 0                    | 0           | 16                      | 0        | 0            | 0              |
| Stride.Core.Presentation.Quantum.Tests | Stride.Core.Presentation.Quantum | 57            | 0                    | 0           | 12                      | 3        | 0            | 0              |
| Stride.Core.Presentation.Wpf.Tests | Stride.Core.Presentation.Wpf | 61            | 1                    | 0           | 173                     | 0        | 2            | 0              |
| Stride.Core.Quantum.Tests    | Stride.Core.Quantum          | 172           | 30                   | 0           | 8                       | 1        | 0            | 0              |
| Stride.Shaders.Tests         | Stride.Shaders               | 223           | 10                   | 11          | 9                       | 0        | 1            | 1              |
| Stride.TextureConverter.Tests | Stride.TextureConverter      | 122           | 22                   | 0           | 7                       | 74       | 0            | 0              |
| Stride.Editor.Wpf.Tests      | Stride.Editor.Wpf            | 1             | 0                    | 0           | 2                       | 0        | 0            | 1              |
| Stride.Packaging.Tests       | none                         | 27            | 0                    | 0           | 0                       | 0        | 0            | 0              |
| Stride.Samples.Tests         | none                         | 4             | 0                    | 0           | 0                       | 2        | 0            | 0              |
| Stride.Templates.Tests       | Stride.Templates.Games.Starters | 8             | 0                    | 0           | 0                       | 0        | 0            | 0              |
| TOTAL                        |                              | 6714          | 703                  | 79          | 2277                    | 155      | 52           | 75             |

Scan command: node scripts/audit_tests.js
Test projects scanned: 48 (44 with at least one test method)
```

## 5. Tests that give no signal

These categories give no signal about code health and are Phase 2 work, not a CI subset. The
counts are the script's totals from section 4:

- 79 empty test bodies (no code after comments are masked); 20 of them are TODO-only UPath tests
  in `Stride.Core.Design.Tests/TestUPath.cs`. The script's Empty body column shows 20 for
  `Stride.Core.Design.Tests`.
- 155 skipped tests (the script's `[Fact(Skip = ...)]`, `[Theory(Skip = ...)]` and equivalent
  heuristic). Skipped tests do not run and prove nothing.
- 52 sleep-based tests (`Thread.Sleep` or `Task.Delay`); they may flake under load and are not a
  reliable subset.
- 4 test projects in the script's scan have no test methods (`Stride.Editor.Avalonia.Tests`,
  `Stride.Graphics.Regression`, `Stride.TestRunner`, `Stride.Tests.Combined`); they cover no test
  methods.

These test categories form a "no signal" set that CI can identify but should not be used to gauge
code health.

## 6. Recommendations and offender projects (Section 1)

- Prioritize new test projects for high-risk, high-gap areas (Score >= 20)
- Convert commented-out test attributes to active tests where evidence supports it
- Replace `Thread.Sleep`/`Task.Delay` with deterministic synchronization
- Establish a baseline of test coverage for core data structures before expanding to engine runtimes
- Consider property-based testing for math and collection types

The script's section 4 table is the evidence for offenders. The test projects with the most test
methods that have no direct assertion, and the largest numbers of public types never named in
their library, are:

- `Stride.Core.CompilerServices.Tests` (library `Stride.Core.CompilerServices`): 99 test methods,
  92 with no direct assertion.
- `Stride.Core.Yaml.Tests` (library `Stride.Core.Yaml`): 268 test methods, 117 with no direct
  assertion.
- `Stride.UI.Tests` (library `Stride.UI`): 221 test methods, 77 with no direct assertion.
- `Stride.Audio.Tests` (library `Stride.Audio`): 45 test methods, 36 with no direct assertion,
  27 skipped and 58 commented-out attributes.
- `Stride.Graphics.Tests` (library `Stride.Graphics`): 93 test methods, 36 with no direct
  assertion; `Stride.Graphics.Tests.10_0` has 51 methods and 43 with no direct assertion.
- `Stride.Core.Tests` (library `Stride.Core`): 725 test methods, 18 with no direct assertion and
  130 public types never named in the library.
- `Stride.Core.Design.Tests` (library `Stride.Core.Design`): 563 test methods, 20 empty bodies
  (the TODO-only UPath tests).
- `Stride.Launcher.Tests` (library `Stride.Launcher`): 229 test methods, 26 empty bodies.

The library-level gaps in section 3 (`Stride.Rendering`, `Stride.Games`, `Stride.Shaders.Parsers`,
`Stride.VirtualReality`, `Stride.Core.MicroThreading`, `Stride.Voxels`, `Stride.Video`) are a
separate area survey: this script scans test projects and the library each one names, so it does
not measure those libraries directly.
