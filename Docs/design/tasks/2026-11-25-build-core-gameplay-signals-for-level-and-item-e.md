---
dreamer_task: 1
id: t01M8A9YZ0RX5YH00ANSXX41SFJ
version: v1
kind: build
cards:
- 01M89Z7M761MT5JGXX11YGPK6Y
created: 2026-11-25T21:32:06Z
---

# Build Core gameplay signals for level and item events

## Goal
Add shared gameplay signals to the Core layer: level started, level won, item found and hint used. Any game raises them and any system listens to them. Each signal carries a module id and a level id so that later games can reuse them.

## Context
- Read the repo's `CLAUDE.md` first. It holds the Ponytail clean-code rules (full level) and the project conventions.
- `docs/design/STATUS.md`: build status per card. Update it as described in Report back.
- `docs/design/QUESTIONS.md`: open design questions. Append to it as described in Report back.

Project decisions that apply to this task (from the user's confirmed project memory):
- Unity 6 LTS, URP, Android first, portrait.
- Every game, system and event is a local UPM package in `Packages/com.gamebox.*`, with its own assembly definition and Addressables group.
- Layers, top to bottom: App shell; Games and Live events; Shared systems (UI, Economy, Meta, Event framework, Cheats); Core. A layer only uses layers below it. Core is the bottom layer, so it references no other Gamebox layer.
- Stack: VContainer (DI), UniTask, PrimeTween, Addressables, Newtonsoft JSON, Input System, TextMeshPro, uGUI for game UI and UI Toolkit for editor tools.
- Everything is injected by VContainer. Singletons and static state are rejected.
- KISS, YAGNI, DRY by rule of three. Keep methods and classes small. God classes are rejected.
- Comments say why, not what. No commented-out code.
- Only 0, 1 and -1 appear bare in code. Fixed facts are named constants. Magic numbers are rejected.
- Naming follows the Unity C# style guide (Unity 6 edition).

## What to build

### Core: gameplay signals for level and item events (01M89Z7M761MT5JGXX11YGPK6Y)
**What it is.** Shared signals in Core. Any game raises them and any system listens to them. There are four:
- level started
- level won
- item found
- hint used

**Behaviour**
- Each signal carries a module id and a level id. The module id identifies the game or module that raised the signal. Later games reuse the same signals and do not define their own.
- Games publish the signals and systems subscribe to them. All of this goes through types that VContainer injects. Do not use a static event bus, a singleton or static state.
- The signal types and the publish/subscribe contract live in Core only. Core must not reference any game package or any package in a higher layer.
- If a Core package already exists in `Packages/com.gamebox.*`, put the signals there. If none exists, create one that follows the `Packages/com.gamebox.*` convention, with its own assembly definition. Record the chosen package name in `docs/design/QUESTIONS.md`.
- Keep the payload to what the card names: module id and level id. Do not add item ids, counts or other fields. If a listener appears to need more, log a question and do not extend the payload.

**What depends on these signals (context only; do not build any of these).** Design the signals so these later cards can use them without changing Core:
- HO level flow raises level won when the last item is found. It must raise it exactly once per level.
- HO hint raises hint used.
- Rewards listens to level won and grants the level's reward.
- Dialogs maps a signal plus a level id to a dialog id. Listeners therefore need to read the signal kind and the level id.
- Tutorial steps can wait for a signal.
- Achievements count items found, levels won and hints used.

**Edge cases**
- A signal raised with no subscribers must not throw.
- Several subscribers to the same signal all receive it.
- A subscriber that unsubscribes no longer receives signals. Without this, systems with a lifetime would leak.

**Assets.** None.

## Acceptance criteria
**01M89Z7M761MT5JGXX11YGPK6Y: Core gameplay signals**
- [ ] A test subscriber receives each of the four signals (level started, level won, item found, hint used) with the right module id and level id. Cover this with Unity Test Framework tests in the Core package's test assembly.
- [ ] Core has no reference to any game package. Its assembly definition lists no Gamebox assembly from a higher layer.
- [ ] The publisher and subscriber contracts are resolved through VContainer. The signal code has no static state and no singletons.
- [ ] Raising a signal with no subscribers does not throw. A test covers this.
- [ ] No bare numbers other than 0, 1 and -1 appear in the new code. There is no commented-out code.

## Out of scope
- The HO level flow state machine, hints, rewards, tutorial, dialogs, achievements, and every other game or system that raises or listens to these signals.
- Signals other than the four listed.
- Payload fields beyond module id and level id.
- Any UI, tuning JSON or Addressables content for this card.

## Report back
- Update `docs/design/STATUS.md`. Keep its first two lines. Add or update one section per card:
  ```
  ## 01M89Z7M761MT5JGXX11YGPK6Y · Core: gameplay signals for level and item events
  status: in-progress|built|partial|blocked
  task: Build Core gameplay signals for level and item events
  commits: <hashes>
  files: <repo-relative paths>
  evidence: <test names and results>
  notes: <one line>
  ```
- Append design questions to `docs/design/QUESTIONS.md` as `- [ ] Q (01M89Z7M761MT5JGXX11YGPK6Y): question — context`. Take the most conservative option and continue. Do not invent design.
- Commit once per logical step. Start each commit message with `[dreamer:01M89Z7M761MT5JGXX11YGPK6Y]`.
