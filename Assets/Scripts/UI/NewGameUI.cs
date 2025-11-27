using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGameUI : MonoBehaviour
{

    [SerializeField] private Button closeButton;
    [SerializeField] private Button createButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private TMP_InputField lobbyCodeInputField;
    
    private void Start()
    {
        closeButton.onClick.AddListener(() => Hide());
        createButton.onClick.AddListener(() => OnCreateButtonClicked());
        joinButton.onClick.AddListener(() => OnJoinButtonClicked());   
        Hide();
    }

    private void OnJoinButtonClicked()
    {
        string lobbyCode = lobbyCodeInputField.text;
        NocturaGameLobby.Instance.JoinWithCode(lobbyCode);
    }

    private void OnCreateButtonClicked()
    {
        NocturaGameLobby.Instance.CreateLobby("New Game", true);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }   

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
