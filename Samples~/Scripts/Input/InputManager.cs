using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MyUnityPackage.Interactions.Samples
{
    public class InputManager : MonoBehaviour
{
    public event Action<Vector2> OnPressDirection;
    public event Action<Vector2> OnLookDirection;

    private PlayerControls playerControls;
    private Vector2 movementInput = Vector2.zero;
    private Vector2 lookInput = Vector2.zero;
    static InputManager instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        playerControls = new PlayerControls();

        playerControls.Player.Enable();
        playerControls.Player.Move.performed += MovementPerformed;
        playerControls.Player.Move.canceled += MovementCanceled;
        playerControls.Player.Look.performed += LookPerformed;
        playerControls.Player.Look.canceled += LookCanceled;
    }

    private void OnDestroy()
    {
        if (playerControls == null) return;

        playerControls.Player.Disable();
        playerControls.Dispose();
    }

    public static InputManager GetInstance()
    {
        return instance;
    }
    private void MovementPerformed(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    private void MovementCanceled(InputAction.CallbackContext context)
    {
        movementInput = Vector2.zero;
    }

    private void LookPerformed(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    private void LookCanceled(InputAction.CallbackContext context)
    {
        lookInput = Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (movementInput != Vector2.zero)
        {
            OnPressDirection?.Invoke(movementInput);
        }
        if (lookInput != Vector2.zero)
        {
            OnLookDirection?.Invoke(lookInput);
        }

    }
}
}
