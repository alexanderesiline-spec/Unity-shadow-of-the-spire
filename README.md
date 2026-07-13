# Shadows of the Spire

A Unity 2D URP open-world survival/sandbox RPG, built fresh (no port from the earlier Godot
prototype). See the project handoff doc for full design scope; this repo currently implements
**Phase 0 (project scaffold) + Phase 1 (Core Managers: GameClock, EventBus, WorldState)** only.

## Status: hand-authored, not yet opened in Unity

Every file in this repo — including `ProjectSettings/`, `Packages/manifest.json`, `.asmdef`
files, and every `.meta` GUID — was hand-authored in an environment with no Unity Editor
installed. Nothing here has been compiled or run. **The first thing to do locally is open this
folder in Unity Hub and verify it end to end:**

1. **Open in Unity Hub**, targeting Unity **6000.0 LTS** (any recent `6000.0.x` patch — Hub will
   offer to install/relink if `6000.0.78f1` isn't present; the exact patch in
   `ProjectSettings/ProjectVersion.txt` is a best guess, not load-bearing).
2. Let the Editor resolve packages (Package Manager will generate `Packages/packages-lock.json`
   on first resolve). **Commit that file afterward** — it is intentionally not gitignored, since
   it pins exact resolved package versions for reproducibility.
3. Check the Console for import errors. `ProjectSettings.asset` was kept intentionally minimal
   (company/product name, bundle version, linear color space, new Input System only); Unity
   fills in engine defaults for every other field on first save — that's expected, not a bug.
4. Run the tests: **Window > General > Test Runner > EditMode > Run All**. This exercises
   `GameClock`, `EventBus`, and `WorldState` (see `Assets/_Project/Tests/EditMode/`).
5. Enter Play Mode with any scene open (or **File > New Scene**) and confirm the Console shows no
   exceptions — `GameBootstrap` should silently initialize `EventBus` → `WorldState` → `GameClock`
   via `RuntimeInitializeOnLoadMethod`, with no hand-authored scene required.

If Force Text asset serialization doesn't visibly take effect from `EditorSettings.asset`,
set it manually once: **Edit > Project Settings > Editor > Asset Serialization > Mode > Force
Text**.

## Layout

```
Assets/_Project/
  Scripts/Core/      Plain C# simulation logic (ShadowsOfTheSpire.Core.asmdef) -- no
                      MonoBehaviours, no scene dependencies, fully testable without Play Mode.
  Scripts/Runtime/    Unity-facing adapter layer (ShadowsOfTheSpire.Runtime.asmdef) -- the
                      GameClockDriver MonoBehaviour and GameBootstrap wiring.
  Resources/Config/   DefaultCalendarConfig.asset -- the one deliberate Resources.Load() use,
                      for bootstrap only. Later phases should reference ScriptableObject data
                      directly rather than growing this folder.
  ScriptableObjects/  Reserved for Phase 2+ content assets (races, tiles, goods, weather...).
  Scenes/             Empty -- no scene is needed yet; GameBootstrap runs without one.
  Tests/EditMode/     NUnit / Unity Test Framework tests for Core.
```

## Core Managers (Phase 1)

- **GameClock** (`Scripts/Core/Time/GameClock.cs`) — owns simulation time (minute → hour → day →
  season → year), driven by `GameClockDriver.Update()` but itself a plain, engine-independent
  class. Fires `OnMinuteEvent`/`OnHourEvent`/`OnDayStartEvent`/`OnSeasonChangeEvent`/
  `OnYearChangeEvent` through the `EventBus` for every boundary actually crossed, even when
  fast-forwarding. Calendar shape (4 seasons × 28 days, tick rate, etc.) lives in the
  `CalendarConfig` ScriptableObject, not in code.
- **EventBus** (`Scripts/Core/Events/EventBus.cs`) — generic, typed `Subscribe<T>/Publish<T>`
  pub/sub (`T : IGameEvent`), the single channel every future world-change event is meant to
  flow through.
- **WorldState** (`Scripts/Core/World/WorldState.cs`) — the queryable single source of truth:
  boolean flags, integer counters, and generic typed registries (`RegisterEntry<TKey,TValue>`).
  Deliberately schema-free this phase; later phases populate it with settlement/faction/economy
  data without this class needing to change.

Everything from Phase 2 onward (chunked world, world-modification API, NPCs, races/stats,
seasons/weather/economy, player systems, narrative content) is out of scope for this pass.
