# Creating Conditions

Conditions are checks that must be satisfied before an interaction occurs. Put them on the interactable or its children, and drag them into its **Conditions** array.


## Properties

- **`requiredForEffects`** : 
  - `true` = Condition required for **EnterEffect** (block EnterEffect if false)
  - `false` = Required for **InteractEffect** only (EnterEffect triggers even if false). If no condition of the interactable is required, EnterEffect waits for all of them

- **`shouldBeTrue`** : Inverts the logic (useful for "NOT" conditions)

- **`isReady`** : Current state of the condition, before the `shouldBeTrue` inversion

## Notify Changes

When the state changes, call `OnConditionMet(bool)` with the state **before inversion**. It keeps it in `isReady`, and listeners receive the result of `CheckCondition()`, with `shouldBeTrue` applied. Nothing else to override.


## Example: Inventory Condition

```csharp
public class InventoryCondition : ACondition
{
    [SerializeField] private string objectName;
    [SerializeField] private int requiredQuantity = 1;
    
    private Inventory inventory;
    
    void OnEnable()
    {
        if (inventory == null)
            inventory = FindAnyObjectByType<Inventory>();
        if (inventory == null) return;

        inventory.onInventoryChanged += CheckInventory;
        // The inventory may have changed while this condition was disabled
        CheckInventory();
    }
    
    void OnDisable()
    {
        if (inventory != null)
            inventory.onInventoryChanged -= CheckInventory;

        // Reset state and notify listeners so the interactable doesn't keep
        // a stale "condition met" state while this component can't update it
        ResetReadyState();
    }
    
    private void CheckInventory()
    {
        bool satisfied = inventory.HasObject(objectName, requiredQuantity);
        if (isReady != satisfied) OnConditionMet(satisfied);
    }
}
```

## Best Practices

✅ Notify only when the state **actually changes**  
✅ Check for null references  
✅ Unsubscribe from events in `OnDisable()`  
✅ Call `ResetReadyState()` in `OnDisable()` — it resets `isReady` and notifies listeners only if it was true. Once disabled, a condition is no longer met, and an inverted one no longer blocks the interaction
