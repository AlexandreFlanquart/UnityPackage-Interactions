## [1.0.7] - 2026-12-26

⚠️ Breaking:
- `ACondition.OnConditionMet(bool)` keeps its argument as the state of the condition. Migration: pass the state before the `shouldBeTrue` inversion, e.g. `isReady`, never `CheckCondition()`
- `AInteractable.isConditionsReady` and `isRequiredConditionsActives` are read-only and always up to date. Migration: remove the lines that assign them
- `AInteractable` runs after the other scripts (execution order 100), so do the `Awake`, `OnEnable`, `Start` and `Update` of its subclasses. Migration: do not call `OnInteract()` from the `Start` or `OnEnable` of another script
- `InteractionTriggerPointer` only reacts to a left click or a touch. Migration: none, unless a right or middle click was used
- `Manual` interactables come back as they were left when their object is deactivated then reactivated. They used to come back disabled. Migration: call `Disable()` before deactivating the object to keep it off
- `RangeChecker`: an inactive player is out of range of everything. The ranges used to be frozen. Migration: to keep them, hide the visuals of the player instead of deactivating it
- Interactables without a trigger play `EnterEffect` before each interaction, including the repeated ones. Migration: none, unless an `AEffect` must play once

### Added
- Tooltips on every field of the Inspector
- `com.unity.ugui` and the 2D and 3D physics modules are declared in `package.json`
- EditMode tests for the fixes below

### Changed
- `AEffect`: the five methods are optional, override only the ones you need
- `ACondition`: `EvaluateCondition()` is optional, it returns `isReady` by default
- `AInteractionTrigger`: `onEnter` and `onExit` are optional, for a trigger without an enter phase
- TextMeshPro is no longer referenced by the assembly

### Fixed
- Conditions already met, or inverted (`shouldBeTrue` off), are taken into account at start and at each reactivation, and a condition lost while the object was inactive blocks the interaction at once
- A `once` interaction deactivated before its end is disabled for good, and one re-armed during its last frame stays enabled
- 3D zones: the player exits when teleported with its collider turned off and on in the same frame, or when only the collider of the zone is turned off
- `RangeHandler` finds a `RangeChecker` created or replaced after its own `Start()` once it is enabled again
- Docs: the walkthrough "come closer, then press a key" lists every setting, and known limits are described
- Samples: `Interact` reacts at once (no more `Hold`), the level is announced once per change and read at start, `InputManager` and `PlayerMovement` clean up when the scene changes, and the broken prefab `InteractionCollide Variant` is removed

## [1.0.6] - 2026-12-24

⚠️ Breaking (no API removed, three behaviours change):
- Zone trigger + condition: the enter effects no longer play while the player is outside the zone. Migration: to react to the condition from anywhere, use an interactable without a zone trigger
- Repeatable zone trigger without a condition: the enter effects play again after the interaction if the player stayed inside (already the case with a condition). Migration: none, unless an `AEffect` must play once per visit
- `Enable()` before `Start()` or on an inactive object is applied as soon as the interaction can run, and `Disable()` before `Start()` cancels the automatic activation. Both used to be lost or overridden. Migration: remove the workarounds, such as calling `Enable()` one frame later

### Added
- `InteractionTriggerInput`: come closer, then press a key (Input System action) or a button (`Interact()`). The player is detected by a zone or by a condition such as `ConditionRange` (`Docs/Interactions.md`)
- `RangeChecker.SetPlayer()`: track a player spawned or replaced at runtime
- `AInteractionTrigger.IsPlayerInside`: whether the player is inside, `null` for a trigger that does not track a presence
- Sample prefab `InteractionZone+Key`, and EditMode tests

### Changed
- `InteractionTriggerZone`, `InteractionTriggerZone2D` and `InteractionTriggerCollider` share the base class `AZoneTrigger`. Prefabs and scenes keep their settings
- `RangeChecker` logs one warning when it has no player, instead of one per `RangeHandler`
- Sample: `InteractionTriggerKeyboard` is replaced by `InteractionTriggerInput`, and the 2D player moves with the Input System

### Fixed
- `RangeChecker`: a range event that unregisters other handlers (e.g. a floor being closed) no longer throws and stops every range check
- `RangeChecker`: the checks resume after the object is disabled then enabled, and `StartCalculating()` called twice no longer runs them twice
- `RangeChecker`: `ForceCalculateRange()` on one handler no longer hides the player's move from the others
- `RangeHandler`: a destroyed player leaves the range, a disabled handler registered manually stays out of range, and `RegisterToRangeChecker()` before `Start()` no longer throws
- Inverted conditions (`shouldBeTrue` off) enter and exit at the right time
- `ConditionRange` disabled alone while the player is in range exits the interaction
- Zones: a player with several colliders enters once and exits with the last one, and a player deactivated or destroyed inside a 3D zone exits
- Zones: disabling the component turns the zone off (physics still reached it), and enabling it reports a player already inside
- Exit effects that call `Disable()` while the object is being deactivated no longer play twice
- `Disable()` during the activation delay cancels the activation, and so does disabling the component
- A `once` interaction exited by code with `OnExit()` can no longer run twice
- `SimpleAction`: the delay of an interaction interrupted by `Disable()` no longer ends the next one
- `EndInteraction()` on an object deactivated meanwhile no longer logs an error
- Sample: `InteractableAnimation` still reacts after its object is disabled then enabled

## [1.0.5] - 2026-12-09
### Fixed
- `RangeHandler.ForceCalculateRange()` called from another component's `Start` before the handler's own `Start` no longer skips the calculation: the `RangeChecker` is resolved on demand
- A non-required condition (`requiredForEffects = false`) that stops being met no longer fires Exit while the required conditions still hold (e.g. outline range wider than interaction range, range + hover)

### Added
- 2D sample `Interaction2DEffectRange+C_KeyboardRange`: effect range wider than the interaction range (required + non-required `ConditionRange`)

## [1.0.4] - 2026-07-07
### Fixed
- Trigger-only interactables (no Condition) now fire Enter/Exit effects
- No more phantom ExitEffect without a prior Enter
- `once` interactions can no longer be re-armed by a GameObject disable/enable cycle
- First `onEnableAction` is no longer lost when `delay = 0` (subscriptions now complete before activation)
- `Disable()` called mid-interaction now fires exit effects and fully resets state
- A `Disable()` call from inside an effect (e.g. `EffectUnityEvent`) is no longer overwritten
- `RangeHandler`/`ConditionRange` reset their state and notify listeners when disabled independently
- Missing `RangeChecker`/`player`/`rangeHandler` references now log a warning instead of throwing
- `shouldBeTrue` is serialized again (NOT-condition support restored). Note: prefabs/scenes carrying old serialized `shouldBeTrue` data will now read it back
- Docs example fixed (`EvaluateCondition()` is the override point, not `CheckCondition()`)

### Added
- `AInteractable.ResetInteractionState()` to re-arm a used-up `once` interaction (pooling/respawn)
- `RangeHandler.isMovingTarget` — opt-in distance recalculation for moving targets (e.g. patrolling NPCs)
- `ACondition.ResetReadyState()` protected helper for condition subclasses to reset on disable

### Changed
- `AInteractable` internally refactored around a single lifecycle state machine (Disabled/Ready/Entered/Interacting/WindingDown). No public API change; lifecycle methods called from an invalid state are now safely ignored
- `isEnable` is now a read-only computed property for subclasses

## [1.0.3] - 2026-04-07

⚠️ Breaking:
- `ACondition`: override `EvaluateCondition()` instead of `CheckCondition()`, which now applies `shouldBeTrue` by itself

### Fixed
- Fix interactions when disable/enable

### Changed
- Remove unused UI

## [1.0.2] - 2026-01-26

⚠️ Breaking:
- UnityPackage-Toolkit is required
- `AEffect`: `OnEnable`, `OnDisable`, `OnEnter`, `OnExit` and `OnInteract` are renamed `ActivateEffect`, `DeactivateEffect`, `EnterEffect`, `ExitEffect` and `InteractEffect`
- `RangeChecker.GetInstance()` is replaced by `ServiceLocator.GetService<RangeChecker>()`
- `AInteractable`: the new activation type `OnEnable` takes the saved value of `Manual`. Migration: set the interactables saved as `Manual` with 1.0.1 back to `Manual`

### Added
- Sample scene 2D
- 2D interactions
- Documentaions & comments

## [1.0.1] - 2025-07-11
### Fixed
- Fix samples
- Fix Animation

### Changed
- Upgrade sample scene

## [1.0.0] - 2025-07-01
### Added
- Condition logic
- Effect logic
- Interactable logic
- Range and Trigger Logic
- Sample
- Prefab

[1.0.7]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/v1.0.7
[1.0.6]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/v1.0.6
[1.0.5]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/v1.0.5
[1.0.4]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/v1.0.4
[1.0.2]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/1.0.2
[1.0.1]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/1.0.1
[1.0.0]:https://github.com/AlexandreFlanquart/UnityPackage-Interactions/releases/tag/1.0.0