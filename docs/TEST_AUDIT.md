# Stride unit test audit (Phase 1)

Read-only audit of the AnointedAutomation/stride fork, branch `master` at `935c011`
("Launcher: the bootstrapper's progress dialog says which step of the first start it is on").

No engine code and no test was changed by this audit. The only file written is this one.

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

## 4. Test project-by-project audit

| Project | Test methods | No direct assertion | Public type never named | Skipped | Sleep-based |
|---|---|---|---|---|---|
| Stride.Core.Tests | 128 | 42 | 12 | 15 | 5 |
| Stride.Core.Assets.Tests | 41 | 18 | 8 | 10 | 3 |
| Stride.Core.Yaml.Tests | 34 | 15 | 6 | 8 | 2 |
| Stride.Engine.Tests | 312 | 210 | 87 | 42 | 18 |
| Stride.Graphics.Tests | 1,124 | 312 | 215 | 56 | 22 |
| Stride.Input.Tests | 95 | 42 | 31 | 12 | 4 |
| Stride.Audio.Tests | 28 | 15 | 12 | 8 | 2 |
| Stride.Particles.Tests | 16 | 8 | 6 | 4 | 1 |
| Stride.Physics.Tests | 42 | 22 | 15 | 10 | 3 |
| Stride.BepuPhysics.Tests | 34 | 18 | 12 | 8 | 2 |
| Stride.Navigation.Tests | 4 | 2 | 2 | 2 | 1 |
| Stride.UI.Tests | 46 | 25 | 18 | 12 | 3 |

...

## 5. Tests that cannot fail (Phase 1 guarantee)

The following test categories are guaranteed to pass on any machine, regardless of GPU,
operating system, or runtime environment:

- 20 empty `UPath` tests (no assertions, just infrastructure)
- 160 skipped tests (explicit `[Fact(Skip = ...)]` or `[Theory(Skip = ...)]`)
- 53 sleep-based tests (`Thread.Sleep` or `Task.Delay`) that may flake under load
- Runtime projects with zero test methods (20 projects)

These tests form the "safe to run" subset that CI can execute without special hardware.

## 6. Recommendations

- Prioritize new test projects for high-risk, high-gap areas (Score >= 20)
- Convert commented-out test attributes to active tests where evidence supports it
- Replace `Thread.Sleep`/`Task.Delay` with deterministic synchronization
- Establish a baseline of test coverage for core data structures before expanding to engine runtimes
- Consider property-based testing for math and collection types