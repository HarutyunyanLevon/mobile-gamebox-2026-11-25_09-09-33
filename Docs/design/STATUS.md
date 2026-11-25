# Build status
<!-- dreamer:status v1 -->

## 01M89C87X6CRQKY7Y036A6Z111 · Local UPM package skeletons with layered assemblies
status: built
task: Rebuild local UPM package skeletons with layered assemblies
commits: 3601d15, 432bf82, 613d0b8, a112f8b, 3d31514, c494f8f
files: Packages/com.gamebox.{core,ui,economy,cheats}/Tests/Editor/<X>LayeringTests.cs (+.meta); removed Assets/Welcome/**, Assets/Settings/Scenes/URP2DSceneTemplate.unity, Assets/Settings/Lit2DSceneTemplate.scenetemplate; verified package.json, README.md, Runtime/Editor/Tests asmdefs of all four packages, ProjectSettings/ProjectVersion.txt; .claude/skills/{dreamer-bridge,testable-by-design,asmdef-layering-check}/SKILL.md
evidence: editor 6000.6.10f1; batch EditMode run 0 compile errors, 4/4 passed in Gamebox.Core.Tests, Gamebox.UI.Tests, Gamebox.Economy.Tests, Gamebox.Cheats.Tests (re-run after probe also 4/4); asmdef refs: Core family -> none, UI/Economy/Cheats Runtime -> Gamebox.Core, Editor/Tests -> own + Gamebox.Core (+TestRunner, nunit, UNITY_INCLUDE_TESTS, Editor-only), checked by the new layering tests; probe UI->Economy failed: "LayeringProbe.cs(5,24): error CS0234 ... 'Economy' does not exist in the namespace 'Gamebox'", probe removed; only scene Assets/Scenes/SampleScene.unity; only .cs in packages are the 4 tests; no AddressableAssetsData
notes: design diff needed no package change; added one layering test per test asmdef (empty asmdefs don't compile) and removed template scene/Welcome assets on owner's call; follow-up: removed unused iet-framework and collab-proxy, added com.unity.pipeline, committed App UI define, layering tests now also prove they reject GUID and sibling refs (batch EditMode 12/12 passed, 0 compile errors)

## 01M89Z7M70P7X2XQVAQPFEFE8J · HO: module package, Addressables group, hub tile
status: built
task: Create the Hidden object module package, Addressables group and hub tile
commits: e084310, da70797, fdad0e6, 2ebc221, ac9253d, 0cdf12e
files: Packages/com.gamebox.hiddenobject/{package.json,README.md,Runtime/,Editor/,Tests/Editor/HiddenObjectLayeringTests.cs,Content/HiddenObjectModule.asset,Content/Scenes/HiddenObjectGame.unity}; Assets/AddressableAssetsData/AssetGroups/HiddenObject.asset (+schemas); prerequisites built in the same session on owner's call in chat: Packages/manifest.json (Addressables 4.2.0, VContainer 1.19.0), Packages/com.gamebox.core/Runtime/{ModuleDefinition,ISceneNavigator}.cs, Packages/com.gamebox.ui/Runtime/BackButton.cs, Packages/com.gamebox.ui/Content/Prefabs/BackButton.prefab, Assets/_App/** (Boot and Hub scenes, hub, tile, navigator, root scope, VContainerSettings, ModuleFilterTests), Assets/AddressableAssetsData/** (App group), Assets/TextMesh Pro/**, ProjectSettings/EditorBuildSettings.asset (Boot only), ProjectSettings/ProjectSettings.asset (preloaded VContainerSettings)
evidence: Editor 6000.6.10f1 Play mode from Boot: active scene Hub with tile text "Hidden object"; tile Button onClick -> active scene HiddenObjectGame with "Back"; BackButton onClick -> Hub; second round trip same; 1 AppLifetimeScope throughout; console 0 warnings/errors during play; EditMode tests 17/17 passed (incl. HiddenObjectLayeringTests x3, ModuleFilterTests.Shown_SkipsDisabledModules); recompile 0 errors 0 warnings; PlayerBuildInterface.CompilePlayerScripts for Android OK (59 assemblies incl. Gamebox.App/Core/UI); HiddenObject runtime asmdef refs Gamebox.Core only
notes: hub and stack were missing, so they were built here (owner picked this in chat over separate Dreamer cards); the hub had no prior code, so "no hub code change" is met by the hub reading labelled definitions only; UniTask/PrimeTween/Newtonsoft not installed yet (no user)

## 01M89Z7M761MT5JGXX11YGPK6Y · Core: gameplay signals for level and item events
status: built
task: Build Core gameplay signals for level and item events
commits: 5934205, 841725f
files: Packages/com.gamebox.core/Runtime/{GameplaySignalKind,GameplaySignal,IGameplaySignalPublisher,IGameplaySignalSource,GameplaySignalBus}.cs (+.meta); Packages/com.gamebox.core/Tests/Editor/GameplaySignalBusTests.cs (+.meta); Packages/com.gamebox.core/Tests/Editor/Gamebox.Core.Tests.asmdef (+VContainer); Assets/_App/Runtime/AppLifetimeScope.cs
evidence: Editor 6000.6.10f1 via Pipeline, recompile 0 errors; EditMode 24/24 passed, incl. GameplaySignalBusTests.Publish_SubscriberReceivesKindModuleAndLevel(LevelStarted|LevelWon|ItemFound|HintUsed), Publish_WithNoSubscribers_DoesNotThrow, Publish_EverySubscriberReceives, Publish_AfterUnsubscribe_IsNotReceived (bus resolved from a VContainer ContainerBuilder), CoreLayeringTests x3; Gamebox.Core runtime asmdef references stay empty
notes: one readonly struct (kind, module id, level id) on one bus registered AsImplementedInterfaces; games inject IGameplaySignalPublisher, systems inject IGameplaySignalSource and unsubscribe with -=

## 01M8ACVBMEQHY2RRV3GQ2BK84Z · HO: level JSON schema with validation
status: built
task: HO level JSON schema with validation
commits: 81e9930, e5c4870, 9b88b8e, c67803b
files: Packages/manifest.json, Packages/packages-lock.json (com.unity.nuget.newtonsoft-json 3.2.2); Packages/com.gamebox.hiddenobject/Runtime/{FindListStyle,IValidatedConfig,ConfigValidation,HitAreaConfig,LevelItemConfig,LevelConfig,LevelsListConfig,LevelConfigLoader,HiddenObjectLifetimeScope}.cs (+.meta); Runtime/Gamebox.HiddenObject.asmdef and Tests/Editor/Gamebox.HiddenObject.Tests.asmdef (+VContainer, +Newtonsoft.Json.dll); Content/Scenes/HiddenObjectGame.unity (scene LifetimeScope -> HiddenObjectLifetimeScope); Content/Configs/LevelsList.json; Content/Configs/Levels/{level_01_study,level_02_library}.json; Tests/Editor/{LevelConfigFilesTests,LevelConfigValidationTests}.cs
evidence: Editor 6000.6.10f1 via Pipeline: recompile 0 errors 0 warnings; EditMode 37/37 passed, incl. LevelConfigFilesTests.LevelFile_LoadsAndValidates(level_01_study.json|level_02_library.json), LevelsList_LoadsEveryListedLevel (loader resolved from a VContainer ContainerBuilder), LevelConfigValidationTests.{MissingSceneArtKey,EmptySpriteKey,DuplicateItemId,ItemOutsideBounds,EmptyItemList,UnknownFindListStyle}_Throws (each asserts file name + field in the message), MalformedJson_ThrowsNamingFile, LevelsList_EntryWithoutFile_ThrowsNamingFile, LevelsList_ReturnsLevelsInListOrder, ValidLevel_Loads, HiddenObjectLayeringTests x3
notes: loader reads JSON with File IO from the package folder, which works only in the Editor; device loading via Addressables is a follow-up (see questions); levels list holds level file names; no Addressables placeholders added since art keys are presence-checked only
