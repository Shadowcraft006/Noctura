using UnityEngine;
using UnityEngine.UI;

public class SaveFileButtonTemplateSingleUI : MonoBehaviour
{
    private int saveSlot;
    [SerializeField] private Button deleteButton;

    private void Start()
    {
        deleteButton.onClick.AddListener(OnDeleteButtonClicked);
    }

    private void OnDeleteButtonClicked()
    {
        Debug.Log("Delete Save Slot: " + saveSlot);
        SaveManager.Instance.DeleteSaveFile(saveSlot);
        Destroy(this.gameObject);
    }

    public void SetSaveSlot(int slot)
    {
        saveSlot = slot;
    }

    public int GetSaveSlot()
    {
        return saveSlot;
    }
}
