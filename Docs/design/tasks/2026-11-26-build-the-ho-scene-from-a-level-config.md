---
dreamer_task: 1
id: t01M8BGC1FDEXNWCD863YA16J6Z
version: v1
kind: build
cards:
- 01M89Z7M7NAEKNA0XTQ4N4SS2K
created: 2026-11-26T08:43:20Z
---

# Build the hidden-object scene from a level config

## Goal
Build the hidden-object (HO) scene builder. During the Loading state, before Playing, it loads the level background and places every item from the level config JSON. It is fully data-driven: editing JSON moves items with no code change. Leaving the level releases every Addressable it loaded.

## Context
- Read the repo's `CLAUDE.md` first. It holds the Ponytail clean-code rules (full level) and the project conventions. Follow them.
- `docs/design/STATUS.md`: build status per card. Update it as described in Report back.
- `docs/design/QUESTIONS.md`: open design questions. Append to it as described in Report back.

Project rules that apply here (confirmed decisions):
- Unity 6 LTS, URP, Android first, portrait.
- Each game is a local UPM package in `Packages/com.gamebox.*` with its own assembly definition and Addressables group. The HO game sits in the Games layer and may only use Shared systems and Core below it.
- Stack: VContainer (everything injected), UniTask (async), Addressables, Newtonsoft JSON.
- Not allowed: singletons, static state, god classes, commented-out code and magic numbers. Only 0, 1 and -1 may appear bare in code. Fixed facts are named constants.
- Tuning lives in JSON, and level data is tuning. Sizes and looks live in prefabs. Shared looks use a base prefab with prefab variants. Code never sets layout numbers; computed layout uses JSON values plus the safe area.
- Keep methods and classes small. Comments say why, not what. Follow the Unity C# style guide (Unity 6 edition).

## What to build

### HO: build the scene from a level config (01M89Z7M7NAEKNA0XTQ4N4SS2K)

**What it is.** The part of the HO game that turns a level config into a visible scene. It covers the background and items only. Camera (pinch zoom and drag pan), HUD and tap-to-find are separate cards and are not part of this task.

**Behaviour.**
- The builder runs in the HO game's Loading state, before Playing.
  - If a Loading state already exists in the repo, hook into it.
  - If not, expose the build as an injected async (UniTask) step that a Loading state can await. Log the gap in QUESTIONS.md.
- It reads the level config (JSON, parsed with Newtonsoft JSON).
- It loads the level's background through Addressables.
- For every item entry in the config, it instantiates the item view and sets its position and its sorting order (depth layer). Both values come from the JSON.
- The item view is one prefab. Until the art pass it shows gray-box sprites.
- The builder is fully data-driven. Changing an item's position or sorting order in JSON changes the scene with no code change.
- On leaving the level, it releases every Addressable handle the build acquired (background, item prefab, sprites) and destroys the instances it created.
- The pan/zoom card (context) clamps the camera to the scene bounds. Make the built scene's bounds available through an injected interface so that card can use them. Do not build any camera behaviour here.

**Edge cases.**
- An item entry is missing a position or sorting order, or a referenced asset fails to load: log a clear error that names the level and the item. Do not leave half-loaded handles behind. When the level is left, release whatever did load.
- Leaving the level while the build is still in progress: cancel the build (UniTask cancellation) and release whatever was already loaded.
- An empty item list is valid: show only the background.
- Item positions drifting across screen sizes and aspect ratios is a named open risk. Take the conservative option: read item positions from JSON in the scene's own coordinate space (relative to the background), not as screen pixels. Then on-screen size and aspect ratio do not change where an item sits on the background. Record this choice as a question in QUESTIONS.md.

**Level config.** This card depends on another card that is not in this job (id 01M89Z7M7EWX9Y9K65KXDRG2CF; title and content not available).
- If a level config schema or loader already exists in the repo, use it.
- If not, add only the fields this card needs:
  - a background asset reference
  - a list of items, each with an id, an asset reference, a position and a sorting order (depth layer)

  Log a question in QUESTIONS.md.

**Tone.** The intended feel is tense detective pressure, in a colorful look with moody lighting per room. Art is gray-box for now, so do not build per-room lighting in this task. Log it in QUESTIONS.md as deferred to the art pass.

**Audience.** Developers and recruiters will read this code. Keep the layering, the dependency injection and the data flow from JSON to scene easy to follow.

**Assets referenced.**
- The cards attach no asset files.
- Create one item view prefab with gray-box placeholder sprites. If a base prefab for item looks is needed, add it as a base prefab with a variant.
- Put the level background and item assets in the HO package's Addressables group.

## Acceptance criteria

### HO: build the scene from a level config (01M89Z7M7NAEKNA0XTQ4N4SS2K)
- [ ] Entering a level runs the builder in the Loading state, before Playing starts.
- [ ] The level's background and every item listed in the config appear in the scene.
- [ ] All items use the single item view prefab and show gray-box sprites.
- [ ] Changing an item's position in the level JSON moves it in the scene with no code change.
- [ ] Changing an item's sorting order (depth layer) in the level JSON changes its draw order with no code change.
- [ ] Leaving the level releases all of its Addressables: the memory profiler shows no leaked handles or assets after returning to the hub.
- [ ] Leaving during the build cancels it and releases everything loaded so far.
- [ ] A bad item entry or a failed load logs an error naming the level and the item, and leaks no handles.
- [ ] Scene bounds are available through an injected interface. The builder itself contains no camera, HUD or tap code.
- [ ] No singletons, no static state and no bare numbers other than 0, 1 and -1. All dependencies are injected through VContainer.
- [ ] The code lives in the HO game's `Packages/com.gamebox.*` package with its own assembly definition, and references only Shared systems and Core.

## Out of scope
- Camera pinch zoom, drag pan, double-tap zoom and bounds clamping (separate card).
- HUD.
- Tap to find items (separate card).
- Final art, and moody per-room lighting (art pass).
- Any level config fields beyond those listed above.

## Report back
- Update `docs/design/STATUS.md`:
  - Keep its first two lines.
  - Add or update one section `## 01M89Z7M7NAEKNA0XTQ4N4SS2K · HO: build the scene from a level config` with these lines:
    - `status: in-progress|built|partial|blocked`
    - `task:`
    - `commits:`
    - `files:` (repo-relative)
    - `evidence:` (for example a memory profiler capture note, or a test showing JSON edits move an item)
    - `notes:` (one line)
- Append design questions to `docs/design/QUESTIONS.md` in this format: `- [ ] Q (01M89Z7M7NAEKNA0XTQ4N4SS2K): question — context`. Take the most conservative option and continue. Expected questions:
  - the level config schema, if none exists
  - the Loading state hook, if none exists
  - the coordinate space for item positions
  - per-room lighting, deferred to the art pass
- Commit once per logical step. Start each message with `[dreamer:01M89Z7M7NAEKNA0XTQ4N4SS2K]`.
- Do not invent design.
