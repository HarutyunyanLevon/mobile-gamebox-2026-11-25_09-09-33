---
dreamer_task: 1
id: t01M8AD35RCC4C6D7F62TCB6NBK
version: v1
kind: build
cards:
- 01M8ACVBMEQHY2RRV3GQ2BK84Z
created: 2026-11-25T22:26:49Z
---

# Add the Hidden Object level JSON schema with validation

## Goal
Define the JSON level format for the Hidden Object game: one file per level, a levels list that sets the play order, and a per-level find list style. Validate every level automatically when it loads, with errors that name the file and the field, so that designers can edit levels by hand without writing code. Ship two gray-box sample levels.

## Context
- Read the repo's `CLAUDE.md` first. It holds the Ponytail clean-code rules at full level, and those rules apply to every file in this task.
- Read `docs/design/STATUS.md` and `docs/design/QUESTIONS.md` before you start. You update both at the end (see Report back).
- Already built (context only, do not rebuild): package `Packages/com.gamebox.hiddenobject` with runtime, editor and test assembly definitions, its own Addressables group (`Assets/AddressableAssetsData/AssetGroups/HiddenObject.asset`), a module definition (`Content/HiddenObjectModule.asset`), an empty game scene (`Content/Scenes/HiddenObjectGame.unity`) and a layering test (`Tests/Editor/HiddenObjectLayeringTests.cs`). The package may reference only the core, ui and economy layers, and that layering test must keep passing.
- The earlier build notes say UniTask, PrimeTween and Newtonsoft JSON are **not installed yet**. This task is the first one that uses Newtonsoft JSON, which is in the confirmed stack. Add `com.unity.nuget.newtonsoft-json` to `Packages/manifest.json`, and reference it only from the Hidden Object assemblies that need it.
- Project rules that apply here (from the project memory, confirmed):
  - Do not use singletons, static state or god classes.
  - Inject everything with VContainer.
  - Keep methods and classes small.
  - Comments say why, not what.
  - Only 0, 1 and -1 may appear bare in code; every other fixed value is a named constant.
  - Follow the Unity C# style guide (Unity 6 edition) for naming.
  - Tuning and level data live in JSON, not in code.
  - Leave no commented-out code.
  - KISS and YAGNI.

## What to build

### HO: level JSON schema with validation (01M8ACVBMEQHY2RRV3GQ2BK84Z)

**What it is.** This is the data format and loader for Hidden Object levels. One level config drives the whole core loop (load level, find items, use hints, win, reward, next level). This task builds only the schema, the loader, validation and sample data, not the loop itself. The levels are themed as rooms of one mansion that a detective investigates, but no story content is needed here.

**Files and location**
- One JSON file per level in `Content/Configs/Levels/`.
- The card does not say whether `Content/` is the package's `Content/` folder or a folder at the project root. Use the package's own folder, `Packages/com.gamebox.hiddenobject/Content/Configs/Levels/`, because every game is a self-contained package. Log this as a question.
- A levels list JSON defines the play order of the levels. Put it alongside the level files, in the same `Content/Configs/` area.

**Level schema.** Each level file contains these fields:
- level id
- scene art key
- scene bounds
- find list style: one of `pictures`, `names`, `silhouettes`
- a list of items. Each item has:
  - id
  - display name key
  - sprite key
  - position
  - hit area

Keep the schema flat and readable by hand. The card names schema complexity as the biggest risk for designers editing JSON.

**Levels list schema.** An ordered list of level references. The list order is the play order.

**Validation**
- Each level config type exposes a `Validate()` method.
- `Validate()` fails when:
  - an art key is missing. This covers the level's scene art key and each item's sprite key, when they are absent or empty.
  - two items share an id.
  - an item is outside the scene bounds.
  - the item list is empty.
- Every failure message names the source file and the failing field. For item errors, also name the item id or index.
- `Validate()` runs automatically on config load. A failure throws immediately. Do not use a fallback, skip the item, or only log a warning.
- Most conservative choices for open points (log each as a question):
  - An unrecognised find list style value is a validation failure.
  - The "outside the scene bounds" check applies to the item position. Whether the hit area must also lie inside the bounds is a question.
  - The hit area shape is not specified. Use the simplest shape that fits the schema (an axis-aligned rectangle) and log it.
  - The art key check is presence only. Checking that the key resolves in Addressables is a question.
  - An entry in the levels list that does not resolve to a level file is a load failure.

**Loading**
- Add a level config loader service in the package runtime, registered with VContainer and free of static state.
- It parses the JSON with Newtonsoft JSON, runs `Validate()` and returns the typed config.
- It also loads the levels list.
- Hide all file access behind the loader so that tests and the future core loop use the same path.

**Tests**
- Add or extend the project-wide config test so that it loads every level file and the levels list, and they pass validation.
  - No card defines this test or where it lives. Search for an existing one first.
  - If none exists, create it in the Hidden Object package's editor test assembly and enumerate the levels folder, so that new files are picked up automatically. Log a question about its home.
- Add one negative test per validation rule (missing art key, duplicate item id, item outside bounds, empty item list). Each test asserts that load throws and that the message contains the file name and the field.

**Sample data**
- At least two gray-box sample levels, both listed in the levels list.
- Each sample level has a non-empty item list inside its bounds.
- Use different find list styles across the samples so that the field is exercised.
- If art keys need assets behind them, use plain gray-box placeholders in the existing HiddenObject Addressables group. Add no final art.

**Edge cases**
- Malformed JSON surfaces as a load failure that names the file.
- A level file that no levels list entry references is not an error unless a card says so. Log a question.

**Assets referenced.** The card has no attachments. Asset files already in the repo that this task relies on:
- `Packages/com.gamebox.hiddenobject/Content/HiddenObjectModule.asset`
- `Assets/AddressableAssetsData/AssetGroups/HiddenObject.asset`

## Acceptance criteria

**HO: level JSON schema with validation (01M8ACVBMEQHY2RRV3GQ2BK84Z)**
- [ ] Level JSON files live in `Content/Configs/Levels/` (package path as chosen above), one file per level.
- [ ] Each level file contains:
  - [ ] level id
  - [ ] scene art key
  - [ ] scene bounds
  - [ ] find list style (`pictures`, `names` or `silhouettes`)
  - [ ] items, each with id, display name key, sprite key, position and hit area
- [ ] A levels list JSON exists, and the loader returns the levels in its order.
- [ ] `Validate()` fails, naming the file and the field, on each of:
  - [ ] a missing art key
  - [ ] a duplicate item id
  - [ ] an item outside the scene bounds
  - [ ] an empty item list
- [ ] `Validate()` runs automatically on config load, and a failure throws immediately. Negative tests prove both.
- [ ] The project-wide config test loads every level file in the folder, plus the levels list, and passes.
- [ ] At least two gray-box sample levels exist and pass validation.
- [ ] `HiddenObjectLayeringTests` still passes. The package references only core, ui and economy, plus the Newtonsoft JSON package.
- [ ] No singletons or static state. The loader is injected by VContainer. Only 0, 1 and -1 appear bare in code.

## Out of scope
- The core loop itself: finding items, hints, win, rewards, next level.
- Gameplay UI, including the find list presentation for each style.
- The full mansion level set and its detective story content. The card's decisions say the first release includes it, but this task only ships the schema and two gray-box samples.
- Final art and the Addressables existence check for art keys (logged as a question).
- Any change to hub code, the module definition or the Addressables group setup beyond adding gray-box placeholders.
- Installing UniTask or PrimeTween.

## Report back
- **STATUS.md.** Update `docs/design/STATUS.md`:
  - Keep its first two lines.
  - Add or replace one section:
    ```
    ## 01M8ACVBMEQHY2RRV3GQ2BK84Z · HO: level JSON schema with validation
    status: in-progress|built|partial|blocked
    task: HO level JSON schema with validation
    commits: <short hashes>
    files: <repo-relative paths>
    evidence: <test names and results>
    notes: <one line>
    ```
- **QUESTIONS.md.** Append each design question to `docs/design/QUESTIONS.md` as `- [ ] Q (01M8ACVBMEQHY2RRV3GQ2BK84Z): question — context`. Take the most conservative option and continue. Expected questions include:
  - the levels folder location
  - the hit area shape and whether it must lie inside the bounds
  - whether the art key check covers Addressables resolution
  - where the project-wide config test lives
  - whether a level file missing from the levels list is an error
- **Commits.** Commit once per logical step (dependency, schema and loader, validation and tests, sample levels). Start each message with `[dreamer:01M8ACVBMEQHY2RRV3GQ2BK84Z]`.
- Do not invent design beyond what this task states.
