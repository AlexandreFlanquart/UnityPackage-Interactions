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
| **ActivationType** | `OnStart` = au démarrage, puis à chaque réactivation du GameObject. `OnEnable` = à chaque réactivation, mais **pas** à la première apparition. `Manual` = uniquement par code (`Enable()`) ; après une désactivation du GameObject, l'interaction revient comme on l'a laissée |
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
| `InteractionTriggerPointer` | Décidées par les conditions | Clic gauche ou toucher |
| `InteractionTriggerInput` | Décidées par la zone assignée, sinon par les conditions | Touche ou bouton |
| Aucun | Décidées par les conditions | Dès que toutes les conditions sont remplies |

Avec une zone, le joueur doit être dedans : une condition remplie pendant qu'il est loin ne déclenche pas les effets d'entrée. S'il reste dans la zone après une interaction répétable, les effets d'entrée rejouent.

Sans zone ni condition, il n'y a pas d'entrée : seuls `InteractEffect` puis `ExitEffect` jouent.

Une zone n'a qu'un seul collider trigger, sur le même objet que le composant. Si l'interaction devient disponible (délai, `Enable()`, condition remplie) alors que le joueur est déjà dans la zone, les effets d'entrée jouent, mais l'interaction attend qu'il sorte et rentre.

## S'approcher, puis appuyer sur une touche

1. Ajoutez une `SimpleAction` (décochez **Once** pour pouvoir recommencer) et un `InteractionTriggerInput`, à glisser dans son champ **Interaction Trigger**.
2. Choisissez comment détecter le joueur :
   - **par zone** : ajoutez un `InteractionTriggerZone` (ou `Zone2D`) et son collider avec **Is Trigger**, puis glissez-le dans le champ **Zone**. Réglez **Layer Mask** sur le layer du joueur (`Nothing` par défaut). Le joueur a un collider et un Rigidbody, ou un CharacterController ;
   - **par distance** : laissez **Zone** vide. Ajoutez un `RangeHandler` avec **Max Distance** (`0` par défaut), puis une `ConditionRange` qui le référence, à glisser dans **Conditions**. La scène contient un `RangeChecker` avec **Player** assigné. En 2D, le joueur et l'objet ont le même Z.
3. Assignez l'action de l'Input System dans **Interact Action**. L'action `Interact` créée par Unity a une interaction `Hold` : retirez-la pour réagir dès l'appui. Le composant active l'action si personne ne l'a fait et ne la désactive jamais, car elle peut être partagée.

Pour un écran tactile, un bouton propre à l'objet appelle `InteractionTriggerInput.Interact()`. Pour un seul bouton de HUD commun à tous les objets, utilisez le composant `On-Screen Button` de l'Input System sur la même commande que l'action.

⚠ Sans zone ni condition, la touche fonctionne de partout. Un appui atteint tous les objets à portée, pas seulement le plus proche.

## Joueur créé en cours de jeu

`RangeChecker` mesure la distance au joueur. S'il est créé ou remplacé pendant la partie :

```csharp
using MyUnityPackage.Toolkit;

ServiceLocator.GetService<RangeChecker>().SetPlayer(joueur.transform);
```

Avec `SetPlayer(null)`, ou tant que le joueur est inactif, tout le monde est hors de portée.

Un objet gardé d'une scène à l'autre se réinscrit auprès du `RangeChecker` de la nouvelle scène avec `RangeHandler.RegisterToRangeChecker()`.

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

## Exemple : une porte, sans script

1. Ajoutez une `SimpleAction` sur la porte.
2. **On Interaction Started** : glissez l'Animator de la porte, choisissez `Animator.SetTrigger` et tapez `Ouvrir`.
3. **Action Delay** : la durée de l'animation. Le joueur ne peut pas réinteragir avant la fin.

Écrivez une classe fille d'`AInteractable` quand un `UnityEvent` ne suffit pas (voir « Structure de Base »).

## À savoir

- **Layer Mask d'une zone** : tous les colliders de ces layers comptent, triggers compris. Mettez par exemple le rayon d'un aimant à pièces sur un autre layer que le joueur.
- **Figer le joueur dans une zone** : couper son collider, son CharacterController ou sa physique le fait sortir, puis rentrer.
- **Cacher le joueur** : s'il doit ressortir avec la même interaction, masquez ses visuels au lieu de désactiver son GameObject.
- **Objet poolé** : déplacez-le avant de l'activer, sinon il réagit à son ancienne place.
- **Ordre d'exécution** : les interactions s'exécutent après les autres scripts (ordre 100). N'appelez pas `OnInteract()` depuis un `Start()` ou un `OnEnable()` : il serait ignoré.
- **Action map désactivée** : un `InteractionTriggerInput` activé pendant ce temps réactive son action.
- **Condition détruite** : elle est ignorée, comme si elle était remplie.

## Bonnes Pratiques

✅ Appelez **EndInteraction()** pour terminer proprement  
✅ Laissez la **logique métier** dans l'interaction  
✅ Créez des interactions réutilisables et paramétrées
