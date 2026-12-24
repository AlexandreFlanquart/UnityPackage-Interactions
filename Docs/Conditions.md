# Creating Conditions

Conditions are checks that must be satisfied before an interaction occurs.


## Properties

- **`requiredForEffects`** : 
  - `true` = Condition required for **EnterEffect** (block EnterEffect if false)
  - `false` = Required for **InteractEffect** only (EnterEffect triggers even if false)

- **`shouldBeTrue`** : Inverts the logic (useful for "NOT" conditions)

- **`isReady`** : Current state of the condition, before the `shouldBeTrue` inversion

## Notify Changes

When the state read by `EvaluateCondition()` has changed, call `OnConditionMet(bool)`. Give it the state before inversion: listeners receive the result of `CheckCondition()`, with `shouldBeTrue` applied.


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
    
    protected override bool EvaluateCondition()
    {
        return isReady;
    }
    
    private void CheckInventory()
    {
        bool satisfied = inventory.HasObject(objectName, requiredQuantity);
        if (isReady != satisfied)
        {
            isReady = satisfied;
            OnConditionMet(isReady);
        }
    }
}
```

## Best Practices

✅ Notify only when the state **actually changes**  
✅ Store the state in `isReady` and return it from `EvaluateCondition()`: once disabled, the condition is then no longer met  
✅ Check for null references  
✅ Unsubscribe from events in `OnDisable()`  
✅ Call `ResetReadyState()` in `OnDisable()` — it resets `isReady` and notifies listeners only if it was true. Turning a condition off, even an inverted one, never enters an interaction  
✅ Avoid expensive calculations in `EvaluateCondition()`
