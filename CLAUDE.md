# CLAUDE.md

Guidance for Claude Code when working in this package. Conventions shared by every package live in the UnityPackages root `CLAUDE.md`: do not repeat them here.

## Package identity

- **UPM name:** `com.myunitypackage.interactions`
- **Namespace:** `MyUnityPackage.Interactions` (sample: `MyUnityPackage.Interactions.Samples`)
- **Assembly:** `MyUnityPackage.Interactions` (`Runtime/MyUnityPackage.Interactions.asmdef`)
- **Min Unity version:** 6000.0
- **Dependencies:** `com.myunitypackage.toolkit` (MUPLogger, ServiceLocator), not declared in `package.json` because UPM does not resolve git URLs. The Input System is optional: guard its code with `#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM`

## Project layout

```
Runtime/Interactables/  AInteractable (lifecycle), SimpleAction (UnityEvent + delay)
Runtime/Trigger/        AInteractionTrigger, AZoneTrigger (Zone, Zone2D, Collider), Pointer, Input
Runtime/Conditions/     ACondition, ConditionRange, ConditionMouseHover
Runtime/Effects/        AEffect, EffectUnityEvent
Runtime/Range/          RangeChecker (one per scene, measures distances), RangeHandler (one per object)
Tests/Editor/           EditMode tests; `InteractionTestBase.Send` calls Start / OnDisable..., which EditMode never runs
Samples~/               2D and 3D scenes, no asmdef: compiled in Assembly-CSharp
Docs/                   Interactions, Conditions, Effects
```

## Core patterns

- **One lifecycle.** `AInteractable.state` is the only source of truth: Disabled, Ready, Entered, Interacting, WindingDown. Only the public lifecycle methods change it, and each one re-checks it after calling effects or events, which may have changed it.
- **Who decides that the player entered.** `AInteractionTrigger.IsPlayerInside`: `true` / `false` for a trigger that tracks a presence (zones), `null` for the others (click, vision): the conditions are then enough. A new trigger only overrides it if it tracks a presence.
- **Interactables run last.** `[DefaultExecutionOrder(100)]` on `AInteractable`: the conditions and triggers it reads at start or reactivation are already up to date. It reads the conditions live, never a cached copy.
- **Conditions store the raw state.** `OnConditionMet(state)` keeps it in `isReady`, before inversion. Only `CheckCondition()` applies `shouldBeTrue`, and `onConditionMet` sends its result. A condition calls `ResetReadyState()` in `OnDisable()`.
- **3D physics reports no exit** for a collider turned off, destroyed or teleported while off: `AZoneTrigger.FixedUpdate` drops the ones that are inactive or no longer touch the bounds of the zone. 2D physics does report it.
- **Shared input action.** `InteractionTriggerInput` enables its action if nobody did, and never disables it.
- Games subclass `AInteractable`, `ACondition`, `AEffect` and `AInteractionTrigger`: a new abstract member there breaks them, add a virtual one with a default.
