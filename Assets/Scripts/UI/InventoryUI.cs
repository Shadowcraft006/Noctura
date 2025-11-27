using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{

    public static InventoryUI Instance { get; private set; }

    // SERIALIZE FIELD NUR FÜR STEINSPAWN; SPÄTER LÖSCHEN (ALSO DELETE LISTENER AND ADDSTONE)
    [SerializeField] private Button addStome;
    [SerializeField] private Button randomStoneButton;
    [SerializeField] private Button addPickaxe;
    [SerializeField] private Button RandomPickAxeButton;
    [SerializeField] private Button addSwordButton;
    [SerializeField] private Button spawnZombieButton;

    [SerializeField] private ItemSO stoneItem;
    [SerializeField] private ItemSO pickaxeItem;
    [SerializeField] private ItemSO swordItem;
    [SerializeField] private MobSO zombieMobSO;

    [SerializeField] private Transform playerPreview;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogWarning("Multiple instances of InventoryUI detected. Destroying duplicate.");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        GameInput.Instance.OnInventoryKeyPressed += GameInput_OnInventoryKeyPressed;
        GameInput.Instance.OnCloseUIPressed += GameInput_OnCloseUIPressed;
        addStome.onClick.AddListener(AddStone);
        randomStoneButton.onClick.AddListener(AddRandomStone);
        addPickaxe.onClick.AddListener(AddPickaxe);
        RandomPickAxeButton.onClick.AddListener(AddRandomPickAxeButton);
        addSwordButton.onClick.AddListener(AddSword);
        spawnZombieButton.onClick.AddListener(SpawnZombie);


        Hide();
    }

    private void GameInput_OnInventoryKeyPressed(object sender, System.EventArgs e)
    {
        if (gameObject.activeSelf)
        {
            Hide();
        }
        else
        {
            // Check if player can open inventory (no interactable object selected)
            if (CanOpenInventory())
            {
                Show();
            }
        }
    }

    private bool CanOpenInventory()
    {
        // Check different scenes and their respective player controllers
        if (SceneManager.GetActiveScene().name == Loader.Scene.TestingScene.ToString())
        {
            return SimplePlayerController.Instance.GetSelectedInteractableObject() == null;
        }
        else
        {
            return PlayerController.LocalInstance.GetSelectedInteractableObject() == null;
        }
    }

    private void GameInput_OnCloseUIPressed(object sender, System.EventArgs e)
    {
        if (gameObject.activeSelf)
        {
            Hide();
        }
    }

    private void AddStone()
    {
        bool sucess = InventoryManager.Instance.AddItem(stoneItem);
        if (sucess)
        {
            Debug.Log("Stone added to inventory");
        }
        else
        {
            Debug.Log("Inventory is full, could not add stone");
        }
    }

    private void AddPickaxe()
    {
        bool sucess = InventoryManager.Instance.AddItem(pickaxeItem);
        if (sucess)
        {
            Debug.Log("Stone added to inventory");
        }
        else
        {
            Debug.Log("Inventory is full, could not add stone");
        }
    }

    private void AddSword()
    {
        bool sucess = InventoryManager.Instance.AddItem(swordItem);
        if (sucess)
        {
            Debug.Log("Sword added to inventory");
        }
        else
        {
            Debug.Log("Inventory is full, could not add sword");
        }
    }

    private void SpawnZombie()
    {
        if (zombieMobSO != null)
        {
            EnemyManager.Instance.SpawnMob(zombieMobSO, Vector3.zero + Vector3.forward * 2);
        }
    }

    private void AddRandomPickAxeButton()
    {
        InventoryManager.Instance.SpawnRandomAmountInRandomSlot(pickaxeItem);
    }


    private void AddRandomStone()
    {
        InventoryManager.Instance.SpawnRandomAmountInRandomSlot(stoneItem);
    }

    private void Show()
    {
        GameInput.Instance.ActivateUIActionMap();
        gameObject.SetActive(true);
        ShowPlayerPrewiew();
    }

    private void Hide()
    {
        GameInput.Instance.ActivatePlayerActionMap();
        gameObject.SetActive(false);
        HidePlayerPrewiew();
    }

    private void ShowPlayerPrewiew()
    {
        if (playerPreview == null)
            playerPreview = PlayerController.LocalInstance.GetPlayerPreview();
        if (playerPreview != null)
        {
            playerPreview.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Player preview GameObject is not assigned.");
        }
    }

    private void HidePlayerPrewiew()
    {
        if (playerPreview == null)
            playerPreview = PlayerController.LocalInstance.GetPlayerPreview();
        if (playerPreview != null)
        {
            playerPreview.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Player preview GameObject is not assigned.");
        }
    }

}
