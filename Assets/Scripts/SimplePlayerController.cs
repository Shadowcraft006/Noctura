using System;
using UnityEngine;
using Unity.Cinemachine;

public class SimplePlayerController : MonoBehaviour
{
    public static event EventHandler OnPlayerSpawned;
    public static SimplePlayerController Instance { get; private set; }

    [SerializeField] private CinemachineCamera playerCamera;
    [SerializeField] private AudioListener audioListener;
    [SerializeField] private Transform playerTopPoint;

    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float minJumpTime = 0.1f;
    [SerializeField] private float maxJumpTime = 0.35f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpBufferCounterMax = 0.2f;
    [SerializeField] private float jumpGravityMuliplier = 1.5f;

    [SerializeField] private float playerRadius = .7f;
    [SerializeField] private float playerHeight = 2f;
    [SerializeField] private float interactDistance = 2f;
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

    private float verticalVelocity;
    private float jumpTimeCounter;
    private float minJumpCounter;
    private float jumpBufferCounter = 0f;

    private Vector3 lastInteractionDir;
    private BaseInteractable selectedInteractableObject;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            audioListener.enabled = true;
            playerCamera.Priority = 1;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        OnPlayerSpawned?.Invoke(this, EventArgs.Empty);

        GameInput.Instance.OnInteractKeyPressed += GameInput_OnInteractKeyPressed;
        GameInput.Instance.OnJumpKeyPressed += GameInput_OnJumpKeyPressed;
        GameInput.Instance.OnJumpKeyReleased += GameInput_OnJumpKeyReleased;
    }

    private void FixedUpdate()
    {
        HandleGravity();
    }

    private void Update()
    {
        HandleJump();
        HandleJumpBuffer();
        HandleMovement();
        HandleInteractions();
    }

    private void GameInput_OnInteractKeyPressed(object sender, EventArgs e)
    {
        if (selectedInteractableObject != null) selectedInteractableObject.Interact();
    }

    private void GameInput_OnJumpKeyPressed(object sender, EventArgs e)
    {
        if (!isGrounded)
        {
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

    private void HandleGravity()
    {
        isGrounded = Physics.CapsuleCast(playerTopPoint.transform.position, transform.position + Vector3.up * playerHeight, playerRadius, Vector3.down, maxDistanceToGround);

        if (isGrounded && isAfterJump)
        {
            isAfterJump = false;
        }

        if (isGrounded && verticalVelocity < 0f && !jumpBuffered)
        {
            verticalVelocity = 0f;
        }

        if (!isGrounded && !isJumping)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        if (!isGrounded && isAfterJump)
        {
            verticalVelocity += gravity * jumpGravityMuliplier * Time.deltaTime;
        }

        transform.position += new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime;

        if (isGrounded)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, out hit, 1f))
            {
                float footY = transform.position.y;
                float groundY = hit.point.y;

                if (footY < groundY)
                {
                    float offset = groundY - footY;
                    transform.position += new Vector3(0f, offset, 0f);
                    verticalVelocity = 0f;
                }
            }
        }
    }

    private void HandleMovement()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y) * moveFactor;

        float moveDistance = moveSpeed * Time.deltaTime * moveFactor;

        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDir, moveDistance);

        if (!canMove)
        {
            Vector3 moveDirX = new Vector3(moveDir.x, 0f, 0f).normalized;
            canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirX, moveDistance);

            if (canMove)
            {
                moveDir = moveDirX;
            }
            else
            {
                Vector3 moveDirZ = new Vector3(0f, 0f, moveDir.z).normalized;
                canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, moveDirZ, moveDistance);

                if (canMove)
                {
                    moveDir = moveDirZ;
                }
                else
                {
                    canMove = false;
                }
            }
        }

        if (canMove)
        {
            transform.position += moveDir * moveDistance;
        }

        isWalking = moveDir != Vector3.zero;

        float roatationSpeed = 10f;
        transform.forward = Vector3.Slerp(transform.forward, moveDir, roatationSpeed * Time.deltaTime * rotationFactor);
    }

    private void HandleInteractions()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y) * moveFactor;

        if (moveDir != Vector3.zero) lastInteractionDir = moveDir;

        if (Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, lastInteractionDir, out RaycastHit hit, interactDistance))
        {
            if (hit.transform.TryGetComponent<Milestone>(out Milestone milestone))
            {
                SetSelectedInteractableObject(milestone);
            }
        }
        else
        {
            SetSelectedInteractableObject(null);
        }
    }

    private void HandleJump()
    {
        if (isGrounded && isPressingJumpKey)
        {
            Jump();
        }

        if (isJumping)
        {
            if (jumpTimeCounter > 0 || minJumpCounter > 0)
            {
                verticalVelocity = jumpForce;
                jumpTimeCounter -= Time.deltaTime;
                minJumpCounter -= Time.deltaTime;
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
        verticalVelocity = jumpForce;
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
        OnPlayerSpawned = null;
    }

    // Attack
    public void PerformRangedAttack(WeaponSO weapon)
    {
        // Berechne Schaden mit Crit
        float finalDamage = CalculateRangedDamage(weapon);

        // Raycast nach vorne
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, weapon.attackRange, enemyLayer))
        {
            // Schaden zufügen
            hit.collider.GetComponent<Enemy>()?.TakeDamageServerRPC(finalDamage);

            // Knockback
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 knockDir = (hit.collider.transform.position - transform.position).normalized;
                rb.AddForce(knockDir * weapon.knockbackForce, ForceMode.Impulse);
            }
        }
    }

    public void PerformMeleeAttack(WeaponSO weapon, bool heavyAttack)
    {
        // Schaden & Knockback je nach Attack-Typ wählen
        float baseDamage = heavyAttack ? weapon.heavyAttackDamage : weapon.damage;
        float baseKnockback = heavyAttack ? weapon.heavyKnockbackForce : weapon.knockbackForce;

        // Berechne finalen Schaden mit Crit
        float finalDamage = CalculateMeleeDamage(baseDamage, weapon.criticalHitChance, weapon.criticalHitMultiplier);

        // Bereich vor dem Spieler
        Vector3 center = transform.position + transform.forward * (weapon.attackRange * 0.5f);
        float radius = weapon.attackRange;

        Collider[] hits = Physics.OverlapSphere(center, radius, enemyLayer);

        foreach (var hit in hits)
        {
            hit.GetComponent<Enemy>()?.TakeDamageServerRPC(finalDamage);

            // Knockback
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 knockDir = (hit.transform.position - transform.position).normalized;
                rb.AddForce(knockDir * baseKnockback, ForceMode.Impulse);
            }
        }
    }

    private float CalculateRangedDamage(WeaponSO weapon)
    {
        bool isCrit = UnityEngine.Random.value < weapon.criticalHitChance;
        float dmg = weapon.damage;
        if (isCrit)
        {
            dmg *= weapon.criticalHitMultiplier;
            Debug.Log("Critical Hit!");
        }
        return dmg;
    }

    private float CalculateMeleeDamage(float baseDamage, float critChance, float critMultiplier)
    {
        bool isCrit = UnityEngine.Random.value < critChance;
        float dmg = baseDamage;
        if (isCrit)
        {
            dmg *= critMultiplier;
            Debug.Log("Critical Hit!");
        }
        return dmg;
    }
}