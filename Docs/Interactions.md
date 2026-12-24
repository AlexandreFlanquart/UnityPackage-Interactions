# Création d'Interactions

Les interactions orchestrent les conditions, triggers et effets pour créer des interactions complètes.

## Structure de Base

```csharp
public class MonInteraction : AInteractable
{
    [SerializeField] private TypeDonnee parametre;
    
    protected override void Init()
    {
        // S'abonner à l'événement d'interaction
        onInteractAction += MaMethodeInteraction;
    }
    
    private void MaMethodeInteraction()
    {
        // Logique d'interaction
        
        // Terminer l'interaction
        EndInteraction();
    }
}
```

## Configuration dans l'Inspector

| Propriété | Description |
|-----------|-------------|
| **ActivationType** | `OnStart` = au démarrage, puis à chaque réactivation du GameObject. `OnEnable` = à chaque réactivation, mais **pas** à la première apparition. `Manual` = uniquement par code (`Enable()`) |
| **Delay** | Délai avant activation (en secondes) |
| **Once** | `true` = une seule fois (définitif, même après un cycle disable/enable — voir `ResetInteractionState()`), `false` = répétable |
| **Interaction Trigger** | Référence au trigger (voir « Choisir un trigger ») |
| **Effects** | Tableau des effets à exécuter |
| **Conditions** | Tableau des conditions requises |

## Choisir un trigger

| Trigger | Entrée et sortie | Interaction |
|---------|------------------|-------------|
| `InteractionTriggerZone`, `InteractionTriggerZone2D` | Zone physique (`Is Trigger`) | Dès l'entrée |
| `InteractionTriggerCollider` | Collision 3D | Dès le contact |
| `InteractionTriggerPointer` | Décidées par les conditions | Clic |
| `InteractionTriggerInput` | Décidées par la zone assignée, sinon par les conditions | Touche ou bouton |
| Aucun | Décidées par les conditions | Dès que toutes les conditions sont remplies |

Avec une zone, le joueur doit être dedans : une condition remplie pendant qu'il est loin ne déclenche pas les effets d'entrée. S'il reste dans la zone après une interaction répétable, les effets d'entrée rejouent.

Une zone n'a qu'un seul collider trigger. Si une zone devient active alors que le joueur est déjà dedans (délai, `Enable()` par code), les effets d'entrée jouent, mais l'interaction attend qu'il sorte et rentre.

Pour couper une zone 3D, désactivez le trigger ou son GameObject, pas seulement son collider : la physique 3D ne signale alors aucune sortie.

## S'approcher, puis appuyer sur une touche

1. Ajoutez `InteractionTriggerInput` et assignez-le au champ **Interaction Trigger**.
2. Choisissez comment détecter le joueur :
   - **par zone** : ajoutez aussi un `InteractionTriggerZone` (ou `Zone2D`) et glissez-le dans le champ **Zone** ;
   - **par distance** : laissez **Zone** vide et ajoutez une `ConditionRange`.
3. Assignez l'action de l'Input System dans **Interact Action**. Le composant l'active si personne ne l'a fait et ne la désactive jamais, car elle peut être partagée.

Pour un écran tactile, un bouton propre à l'objet appelle `InteractionTriggerInput.Interact()`. Pour un seul bouton de HUD commun à tous les objets, utilisez le composant `On-Screen Button` de l'Input System sur la même commande que l'action.

⚠ Sans zone ni condition, la touche fonctionne de partout.

## Joueur créé en cours de jeu

`RangeChecker` mesure la distance au joueur. S'il est créé ou remplacé pendant la partie :

```csharp
ServiceLocator.GetService<RangeChecker>().SetPlayer(joueur.transform);
```

`SetPlayer(null)` met tout le monde hors de portée.

## Méthodes Disponibles

```csharp
Enable()                  // Activer l'interaction (ignoré si une interaction "once" a déjà été consommée ; avant Start() ou sur un objet inactif, appliqué dès que possible)
Disable()                 // Désactiver l'interaction (déclenche les effets Exit si en cours, annule une activation en attente)
OnEnter()                 // Joueur entre dans l'interaction
OnExit()                  // Joueur sort de l'interaction
OnInteract()              // Joueur interagit
EndInteraction()          // Terminer l'interaction proprement
ResetInteractionState()   // Réarmer une interaction "once" consommée (pooling/respawn)
```

> **Note** : en mode `OnStart` ou `OnEnable`, réactiver le GameObject réactive l'interaction, même après
> un `Disable()`. Pour garder la main, utilisez le mode `Manual`.

> **Note** : le cycle de vie est protégé — un appel effectué depuis un état invalide est
> simplement ignoré (ex : `OnInteract()` pendant une interaction déjà en cours, `OnExit()`
> sans entrée préalable, `OnEnter()` pendant une interaction). Pas besoin de vérifier
> l'état avant d'appeler ces méthodes.

## Événements Disponibles

```csharp
protected event Action onEnableAction;      // Interaction activée
protected event Action onDisableAction;     // Interaction désactivée
protected event Action onEnterAction;       // Joueur entre
protected event Action onExitAction;        // Joueur sort
protected event Action onInteractAction;    // Joueur interagit
```

## Exemple : Porte Simple

```csharp
public class InteractionPorte : AInteractable
{
    [SerializeField] private Animator animatorPorte;
    [SerializeField] private float dureeOuverture = 2f;
    
    protected override void Init()
    {
        onInteractAction += OuvrirPorte;
    }
    
    private void OuvrirPorte()
    {
        animatorPorte.SetTrigger("Ouvrir");
        StartCoroutine(AttendreOuverture());
    }
    
    private IEnumerator AttendreOuverture()
    {
        yield return new WaitForSeconds(dureeOuverture);
        EndInteraction();
    }
}
```

## Bonnes Pratiques

✅ Appelez **EndInteraction()** pour terminer proprement  
✅ Laissez la **logique métier** dans l'interaction  
✅ Créez des interactions réutilisables et paramétrées
