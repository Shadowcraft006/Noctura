using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    // Singleton Instance
    public static GameInput Instance { get; private set; }

    // Events
    public event EventHandler OnInteractKeyPressed;
    public event EventHandler OnJumpKeyPressed;
    public event EventHandler OnJumpKeyReleased;
    public event EventHandler OnSkillMenuKeyPressed;
    public event EventHandler OnClickPerformed;
    public event EventHandler OnInventoryKeyPressed;
    public event EventHandler OnCloseUIPressed;
    public event EventHandler OnMeleeAttackStarted;
    public event EventHandler OnMeleeAttackCanceled;
    public event EventHandler OnRangedAttackPerformed;

    // Input Actions
    private InputSystem_Actions inputActions;

    // -------------------------
    // Unity Methods
    // -------------------------
    private void Awake()
    {
        // Set Instance
        Instance = this;

        // Initialize Input Manager
        inputActions = new InputSystem_Actions();
        inputActions.Player.Enable();
        inputActions.UI.Enable();
    }

    private void Start()
    {
        // --- Player Input Actions ---
        inputActions.Player.InteractGamepad.performed += InteractGamepad_performed;
        inputActions.Player.InteractKeyboard.performed += InteractGamepad_performed;
        inputActions.Player.Jump.started += Jump_started;
        inputActions.Player.Jump.canceled += Jump_canceled;
        inputActions.Player.MeeleAttacks.started += MeeleAttack_started;
        inputActions.Player.MeeleAttacks.canceled += MeeleAttack_canceled;
        inputActions.Player.RangeAttacks.performed += RangedAttack_performed;

        // --- UI Input Actions ---
        inputActions.Player.InventoryKeyboard.performed += InventoryKeyboard_performed;
        inputActions.UI.Click.performed += ClickPerformed;
        inputActions.UI.Interact.performed += InteractGamepad_performed;
        inputActions.UI.Close.performed += CloseUIPressed;
    }

    // -------------------------
    // Event Callbacks
    // -------------------------
    private void CloseUIPressed(InputAction.CallbackContext context)
        => OnCloseUIPressed?.Invoke(this, EventArgs.Empty);

    private void ClickPerformed(InputAction.CallbackContext context)
        => OnClickPerformed?.Invoke(this, EventArgs.Empty);

    private void InventoryKeyboard_performed(InputAction.CallbackContext context)
        => OnInventoryKeyPressed?.Invoke(this, EventArgs.Empty);

    private void Jump_started(InputAction.CallbackContext context)
        => OnJumpKeyPressed?.Invoke(this, EventArgs.Empty);

    private void Jump_canceled(InputAction.CallbackContext context)
        => OnJumpKeyReleased?.Invoke(this, EventArgs.Empty);

    private void InteractGamepad_performed(InputAction.CallbackContext context)
        => OnInteractKeyPressed?.Invoke(this, EventArgs.Empty);

    private void MeeleAttack_started(InputAction.CallbackContext context)
        => OnMeleeAttackStarted?.Invoke(this, EventArgs.Empty);

    private void MeeleAttack_canceled(InputAction.CallbackContext context)
        => OnMeleeAttackCanceled?.Invoke(this, EventArgs.Empty);

    private void RangedAttack_performed(InputAction.CallbackContext context)
        => OnRangedAttackPerformed?.Invoke(this, EventArgs.Empty);

    // -------------------------
    // Public Methods
    // -------------------------
    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = inputActions.Player.Move.ReadValue<Vector2>();
        return inputVector.normalized;
    }

    public bool GetJumpPressed()
        => inputActions.Player.Jump.triggered;

    public void ActivateUIActionMap()
    {
        inputActions.UI.Enable();
        inputActions.Player.Disable();
    }

    public void ActivatePlayerActionMap()
    {
        inputActions.Player.Enable();
        inputActions.UI.Disable();
    }
}
