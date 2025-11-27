using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Threading.Tasks;

public class LoadGameUI : MonoBehaviour
{
    [SerializeField] private GameObject SaveFileContainer;
    [SerializeField] Button SaveFileButtonTemplate;
    [SerializeField] Button CloseButton;

    private bool saveFilesDisplayed = false;

    private void Start()
    {
        CloseButton.onClick.AddListener(() => Hide());
        Hide();
    }

    private void ShowSaveFiles()
    {
        string[] saveFiles = SaveManager.Instance.GetSaveFilesArray();
        for (int i = 0; i < saveFiles.Length; i++)
        {
            if (saveFiles[i] != null)
            {
                int slot = i + 1;

                Button saveFileButton = Instantiate(SaveFileButtonTemplate, SaveFileContainer.transform);
                SaveFileButtonTemplateSingleUI buttonUI = saveFileButton.GetComponent<SaveFileButtonTemplateSingleUI>();
                buttonUI.SetSaveSlot(slot);

                TextMeshProUGUI buttonText = saveFileButton.GetComponentInChildren<TextMeshProUGUI>();
                buttonText.text = "Save Slot " + (slot);

                saveFileButton.gameObject.SetActive(true);

                saveFileButton.onClick.AddListener(async () => await OnSaveFileButtonClicked(slot));
            }
        }
    }

    private async Task OnSaveFileButtonClicked(int slot)
    {
        Debug.Log("Load Save Slot: " + slot);
        SaveManager.Instance.SetSaveSlot(slot);
        await NocturaGameLobby.Instance.TryQuickJoinOrCreateBySaveObjectAsync(SaveManager.Instance.GetSaveObjectBySlot(slot));
    }

    public void Show()
    {
        if (!saveFilesDisplayed)
        {
            ShowSaveFiles();
            saveFilesDisplayed = true;
        }

        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
