using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactDistance = 2f;
    [SerializeField] private float playerRadius = .7f;
    [SerializeField] private float playerHeight = 2f;

    private Vector3 lastInteractionDir;
    private BaseInteractable selectedInteractableObject;
    private PlayerController playerController;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        GameInput.Instance.OnInteractKeyPressed += GameInput_OnInteractKeyPressed;
    }

    private void OnDestroy()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.OnInteractKeyPressed -= GameInput_OnInteractKeyPressed;
        }
    }

    private void GameInput_OnInteractKeyPressed(object sender, System.EventArgs e)
    {
        if (selectedInteractableObject != null) selectedInteractableObject.Interact();
    }

    public void HandleInteractions()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y) * playerController.moveFactor;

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

    private void SetSelectedInteractableObject(BaseInteractable selectedInteractableObject)
    {
        this.selectedInteractableObject = selectedInteractableObject;
    }

    public BaseInteractable GetSelectedInteractableObject()
    {
        return selectedInteractableObject;
    }
}