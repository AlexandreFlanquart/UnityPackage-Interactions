using UnityEngine;
using MyUnityPackage.Interactions;

namespace MyUnityPackage.Interactions.Samples
{
    public class ConditionLevel : ACondition
{
    private GameManagerInteractions gameManager;

    public void Start()
    {
        gameManager = GameManagerInteractions.GetInstance();
        OnEnable();
    }

    void OnEnable()
    {
        // Before Start() the manager isn't cached yet
        if (gameManager == null) return;

        gameManager.OnLevelChange += OnLevelChanged;
        // The level may already have changed, before Start() or while we were disabled
        OnLevelChanged(gameManager.GetLevel());
    }

    void OnDisable()
    {
        if (gameManager == null) return;

        gameManager.OnLevelChange -= OnLevelChanged;
        ResetReadyState();
    }

    private void OnLevelChanged(int lvl)
    {
        OnConditionMet(lvl >= 10);
    }
}
}

