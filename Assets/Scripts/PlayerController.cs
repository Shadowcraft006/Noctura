using System;
using NUnit.Framework.Internal;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;
using System.Collections.Generic;

public class PlayerController : NetworkBehaviour
{

    public static event EventHandler OnAnyPlayerSpawned;
    public event Action<bool> OnWalkingChanged;


    public static PlayerController LocalInstance { get; private set; }

    [SerializeField] private CinemachineCamera playerCamera;
    [SerializeField] private AudioListener audioListener;
    [SerializeField] private Transform playerTopPoint;

    private Transform playerPreview;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float minJumpTime = 0.1f;
    [SerializeField] private float maxJumpTime = 0.35f;
    [SerializeField] private float jumpBufferCounterMax = 0.2f;
    [SerializeField] private float jumpGravityMuliplier = 1.5f;

    [SerializeField] private float playerRadius = .7f;
    [SerializeField] private float playerHeight = 2f;
    [SerializeField] private float maxDistanceToGround = 1.3f;

    [SerializeField] private LayerMask enemyLayer;

    public int moveFactor = 1;
    public int rotationFactor = 1;

    private bool isWalking = false;
    private bool isGrounded = true;
    private bool isPressingJumpKey = false;
    private bool isJumping = false;
    private bool jumpBuffered = false;
    private bool isAfterJump = false;

    private Rigidbody rb;
    private float jumpTimeCounter;
    private float minJumpCounter;
    private float jumpBufferCounter = 0f;

    private BaseInteractable selectedInteractableObject;

    private PlayerInteraction playerInteraction;
    private PlayerCombat playerCombat;

    // Network synchronization variables
    private NetworkVariable<Vector3> networkPosition = new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Owner);
    private NetworkVariable<Vector3> networkVelocity = new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Owner);
    private NetworkVariable<Quaternion> networkRotation = new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Owner);

    // Interpolation variables
    private Vector3 lastNetworkPosition;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private float interpolationRate = 15f;

    // Movement buffer for smooth network updates
    private Queue<MovementData> movementBuffer = new Queue<MovementData>();
    private float networkSendRate = 1f / 20f; // 20Hz
    private float networkTimer = 0f;

    [System.Serializable]
    private struct MovementData
    {
        public Vector3 position;
        public Vector3 velocity;
        public Quaternion rotation;
        public float timestamp;
    }

    private void FixedUpdate()
    {
        if (IsOwner)
        {
            HandleMovement();
            HandleNetworkSync();
        }
        else
        {
            HandleClientPrediction();
        }
    }

    private void Update()
    {
        if (IsOwner)
        {
            HandleJump();
            HandleJumpBuffer();
            HandleGroundDetection();
            if (playerInteraction != null)
            {
                playerInteraction.HandleInteractions();
            }
        }
        else
        {
            HandleGroundDetection();
            HandleClientInterpolation();
        }
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            LocalInstance = this;
            audioListener.enabled = true;
            playerCamera.Priority = 1;

            // Initialize network position for owner
            networkPosition.Value = transform.position;
            networkRotation.Value = transform.rotation;

            // Initialize player preview
            playerPreview = transform.Find("Camera/UICamera");
            if (playerPreview == null) Debug.LogWarning("UICamera nicht gefunden!");
        }
        else
        {
            playerCamera.Priority = 0;

            // Subscribe to network variable changes for non-owners
            networkPosition.OnValueChanged += OnNetworkPositionChanged;
            networkRotation.OnValueChanged += OnNetworkRotationChanged;
            networkVelocity.OnValueChanged += OnNetworkVelocityChanged;

            // Initialize interpolation targets
            targetPosition = networkPosition.Value;
            targetRotation = networkRotation.Value;
            lastNetworkPosition = networkPosition.Value;
        }

        OnAnyPlayerSpawned?.Invoke(this, EventArgs.Empty);

        if (IsServer)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback;
        }
    }

    private void NetworkManager_OnClientDisconnectCallback(ulong clientId)
    {
        if (clientId != OwnerClientId) return;
        Debug.Log($"Client {clientId} disconnected.");
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate; // <--- WICHTIG

        playerInteraction = GetComponent<PlayerInteraction>();
        playerCombat = GetComponent<PlayerCombat>();
    }


    private void Start()
    {
        GameInput.Instance.OnJumpKeyPressed += GameInput_OnJumpKeyPressed;
        GameInput.Instance.OnJumpKeyReleased += GameInput_OnJumpKeyReleased;
    }

    

    // Events
    private void GameInput_OnJumpKeyPressed(object sender, EventArgs e)
    {
        if (!isGrounded)
        {
            // Jump Buffer
            jumpBuffered = true;
            jumpBufferCounter = jumpBufferCounterMax;
        }

        isPressingJumpKey = true;
    }

    private void GameInput_OnJumpKeyReleased(object sender, EventArgs e)
    {
        isPressingJumpKey = false;
        isAfterJump = true;
    }


    private void HandleGroundDetection()
    {
        // Check if player is grounded using a raycast
        isGrounded = Physics.CapsuleCast(playerTopPoint.transform.position, transform.position + Vector3.up * playerHeight, playerRadius, Vector3.down, maxDistanceToGround);

        // Reset after jump
        if (isGrounded && isAfterJump)
        {
            isAfterJump = false;
        }

        // Apply jump gravity multiplier when falling after jump
        if (!isGrounded && isAfterJump && rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.down * jumpGravityMuliplier * rb.mass, ForceMode.Force);
        }
    }

    private void HandleMovement()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y) * moveFactor;

        float moveDistance = moveSpeed * moveFactor;

        // Use Rigidbody for movement - preserve Y velocity for gravity and jumping
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 targetVelocity = moveDir * moveDistance;
        targetVelocity.y = currentVelocity.y; // Keep vertical velocity

        // Simple collision check for walls using CapsuleCast
        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDir, moveDistance * Time.fixedDeltaTime);

        if (!canMove)
        {
            // Attempt only X movement
            Vector3 moveDirX = new Vector3(moveDir.x, 0f, 0f).normalized;
            canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirX, moveDistance * Time.fixedDeltaTime);

            if (canMove)
            {
                targetVelocity = moveDirX * moveDistance;
                targetVelocity.y = currentVelocity.y;
                moveDir = moveDirX;
            }
            else
            {
                // Attempt only Z movement
                Vector3 moveDirZ = new Vector3(0f, 0f, moveDir.z).normalized;
                canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirZ, moveDistance * Time.fixedDeltaTime);

                if (canMove)
                {
                    targetVelocity = moveDirZ * moveDistance;
                    targetVelocity.y = currentVelocity.y;
                    moveDir = moveDirZ;
                }
                else
                {
                    // Cannot move - keep only Y velocity
                    targetVelocity = new Vector3(0f, currentVelocity.y, 0f);
                    moveDir = Vector3.zero;
                }
            }
        }

        // Smooth velocity changes for better network sync
        Vector3 smoothVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, Time.fixedDeltaTime * 10f);
        rb.linearVelocity = smoothVelocity;
        bool wasWalking = isWalking;
        isWalking = moveDir != Vector3.zero;

        if (isWalking != wasWalking)
            OnWalkingChanged?.Invoke(isWalking);

        // Rotation
        if (moveDir != Vector3.zero)
        {
            float rotationSpeed = 10f;
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime * rotationFactor);
        }
    }

    private void HandleJump()
    {
        // Jump off the Ground
        if (isGrounded && isPressingJumpKey)
        {
            Jump();
        }

        // Variable jump height - apply additional upward force while holding jump
        if (isJumping)
        {
            if (jumpTimeCounter > 0 && minJumpCounter > 0)
            {
                // Apply continuous upward force during minimum jump time
                rb.AddForce(Vector3.up * jumpForce * rb.mass, ForceMode.Force);
                jumpTimeCounter -= Time.deltaTime;
                minJumpCounter -= Time.deltaTime;
            }
            else if (jumpTimeCounter > 0 && isPressingJumpKey)
            {
                // Apply reduced upward force while holding jump key
                rb.AddForce(Vector3.up * jumpForce * 0.5f * rb.mass, ForceMode.Force);
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
                isAfterJump = true;
            }
        }

        if (!isPressingJumpKey && minJumpCounter <= 0)
        {
            isJumping = false;
        }
    }


    private void HandleJumpBuffer()
    {
        if (jumpBuffered)
        {
            jumpBufferCounter -= Time.deltaTime;
            if (jumpBufferCounter <= 0f)
            {
                jumpBuffered = false;
            }
        }

        if (isGrounded && jumpBuffered)
        {
            jumpBuffered = false;
            Jump();
        }
    }

    private void Jump()
    {
        isJumping = true;
        jumpTimeCounter = maxJumpTime;
        minJumpCounter = minJumpTime;

        // Reset Y velocity before applying jump force
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        rb.linearVelocity = velocity;

        // Apply initial jump force
        rb.AddForce(Vector3.up * jumpForce * rb.mass, ForceMode.Impulse);
    }

    private void SetSelectedInteractableObject(BaseInteractable selectedInteractableObject)
    {
        this.selectedInteractableObject = selectedInteractableObject;
    }

    public BaseInteractable GetSelectedInteractableObject()
    {
        return selectedInteractableObject;
    }

    public void SetMoveFactor(int moveFactor)
    {
        this.moveFactor = moveFactor;
    }

    public void SetRotationFactor(int rotationFactor)
    {
        this.rotationFactor = rotationFactor;
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    public static void ResetStaticData()
    {
        OnAnyPlayerSpawned = null;
    }

    public Transform GetPlayerPositionTransform()
    {
        return this.transform;
    }

    public void SetPlayerPosition(Vector3 newPosition)
    {
        rb.position = newPosition;
        rb.linearVelocity = Vector3.zero;
    }
    
    public void SetPlayerRotation(Quaternion newRotation)
    {
        rb.rotation = newRotation;
    }

    public Transform GetPlayerPreview()
    {
        return playerPreview;
    }

    // Network synchronization methods
    private void HandleNetworkSync()
    {
        if (!IsOwner) return;

        networkTimer += Time.fixedDeltaTime;
        if (networkTimer >= networkSendRate)
        {
            // Update network variables
            networkPosition.Value = transform.position;
            networkVelocity.Value = rb.linearVelocity;
            networkRotation.Value = transform.rotation;

            networkTimer = 0f;
        }
    }

    private void OnNetworkPositionChanged(Vector3 previousValue, Vector3 newValue)
    {
        if (IsOwner) return;

        targetPosition = newValue;
        lastNetworkPosition = previousValue;
    }

    private void OnNetworkRotationChanged(Quaternion previousValue, Quaternion newValue)
    {
        if (IsOwner) return;

        targetRotation = newValue;
    }

    private void OnNetworkVelocityChanged(Vector3 previousValue, Vector3 newValue)
    {
        if (IsOwner) return;

        // Update rigidbody velocity for physics consistency
        if (rb != null)
        {
            if (rb.isKinematic)
            {
                // For kinematic bodies, use MovePosition instead of setting velocity directly
                Vector3 movement = newValue * Time.fixedDeltaTime;
                rb.MovePosition(rb.position + movement);
            }
            else
            {
                rb.linearVelocity = newValue;
            }
        }
    }

    private void HandleClientInterpolation()
    {
        if (IsOwner) return;

        // Smooth rotation interpolation
        if (Quaternion.Angle(transform.rotation, targetRotation) > 1f)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, interpolationRate * Time.deltaTime);
        }
    }

    private void HandleClientPrediction()
    {
        if (IsOwner) return;

        // Simple prediction: continue moving based on last known velocity
        Vector3 predictedMovement = networkVelocity.Value * Time.fixedDeltaTime;

        // Only apply prediction if we're moving significantly
        if (predictedMovement.magnitude > 0.01f)
        {
            Vector3 predictedPosition = transform.position + predictedMovement;

            if (rb.isKinematic)
            {
                // For kinematic bodies, use MovePosition directly
                rb.MovePosition(Vector3.Lerp(transform.position, predictedPosition, 0.3f));
            }
            else
            {
                // For non-kinematic bodies, we can use velocity
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, networkVelocity.Value, 0.3f);
            }
        }
    }

    public override void OnNetworkDespawn()
    {
        // Unsubscribe from network variable changes
        if (!IsOwner)
        {
            networkPosition.OnValueChanged -= OnNetworkPositionChanged;
            networkRotation.OnValueChanged -= OnNetworkRotationChanged;
            networkVelocity.OnValueChanged -= OnNetworkVelocityChanged;
        }
    }
}