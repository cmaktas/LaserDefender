using UnityEngine;
using UnityEngine.InputSystem;
using System;

[CreateAssetMenu(fileName = "PlayerInputReader", menuName = "Input/PlayerInputReader")]
public class PlayerInputReader : ScriptableObject
{
    [Header("Input Action Asset")]
    [SerializeField] private InputActionAsset inputActions;

    private InputAction moveAction;
    private InputAction fireAction;

    public Action OnFirePerformed;

    public Vector2 MoveInput { get; private set; }
    public bool IsFiring { get; private set; }

    // Called when ScriptableObject is enabled. Finds and enables input actions.
    private void OnEnable()
    {
        moveAction = inputActions.FindAction("Move");
        fireAction = inputActions.FindAction("Attack");

        moveAction.performed += ctx =>
        {
            MoveInput = ctx.ReadValue<Vector2>();
        };
        moveAction.canceled += ctx =>
        {
            MoveInput = Vector2.zero;
        };

        fireAction.performed += ctx =>
        {
            IsFiring = true;
            OnFirePerformed?.Invoke();
        };
        fireAction.canceled += ctx =>
        {
            IsFiring = false;
        };

        moveAction.Enable();
        fireAction.Enable();
    }

    // Called when ScriptableObject is disabled. Disables input actions.
    private void OnDisable()
    {
        moveAction?.Disable();
        fireAction?.Disable();
    }
}
