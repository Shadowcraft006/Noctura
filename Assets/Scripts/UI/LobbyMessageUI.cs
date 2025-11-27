using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.Netcode;

public class LobbyMessageUI : NetworkBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private TextMeshProUGUI messageText;

    private void Awake()
    {
        closeButton.onClick.AddListener(() =>
        {
            Hide();
        });
    }

    private void Start()
    {
        NocturaGameMultiplayer.Instance.OnFailedToJoinGame += NocturaGameMultiplayer_OnFailedToJoinGame;
        NocturaGameLobby.Instance.OnCreateLobbyStarted += NocturaGameLobby_OnCreateLobbyStarted;
        NocturaGameLobby.Instance.OnCreateLobbyFailed += NocturaGameLobby_OnCreateLobbyFailed;
        NocturaGameLobby.Instance.OnJoinStarted += NocturaGameLobby_OnJoinStarted;
        NocturaGameLobby.Instance.OnJoinFailed += NocturaGameLobby_OnJoinFailed;
        NocturaGameLobby.Instance.OnQuickJoinFailed += NocturaGameLobby_OnQuickJoinFailed;

        Hide();
    }

    private void NocturaGameLobby_OnJoinStarted(object sender, System.EventArgs e)
    {
        ShowMessage("Joining lobby...");
    }

    private void NocturaGameLobby_OnJoinFailed(object sender, System.EventArgs e)
    {
        ShowMessage("Failed to join lobby. Please check the code and try again.");
    }

    private void NocturaGameLobby_OnQuickJoinFailed(object sender, System.EventArgs e)
    {
        ShowMessage("Quick join failed. Please try again later.");
    }

    private void NocturaGameLobby_OnCreateLobbyStarted(object sender, System.EventArgs e)
    {
        ShowMessage("Creating lobby...");
    }

    private void NocturaGameLobby_OnCreateLobbyFailed(object sender, System.EventArgs e)
    {
        ShowMessage("Failed to create lobby. Please try again.");
    }

    private void NocturaGameMultiplayer_OnFailedToJoinGame(object sender, System.EventArgs e)
    {
        if (NetworkManager.Singleton.DisconnectReason == "")
        {
            ShowMessage("Failed to join game. Please check your connection or try again later.");
        }
        else
        {
            ShowMessage(NetworkManager.Singleton.DisconnectReason);
        }
    }

    private void ShowMessage(string message)
    {
        messageText.text = message;
        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    protected new void OnDestroy()
    {
        NocturaGameMultiplayer.Instance.OnFailedToJoinGame -= NocturaGameMultiplayer_OnFailedToJoinGame;
        NocturaGameLobby.Instance.OnCreateLobbyStarted -= NocturaGameLobby_OnCreateLobbyStarted;
        NocturaGameLobby.Instance.OnCreateLobbyFailed -= NocturaGameLobby_OnCreateLobbyFailed;
        NocturaGameLobby.Instance.OnJoinStarted -= NocturaGameLobby_OnJoinStarted;
        NocturaGameLobby.Instance.OnJoinFailed -= NocturaGameLobby_OnJoinFailed;
        NocturaGameLobby.Instance.OnQuickJoinFailed -= NocturaGameLobby_OnQuickJoinFailed;
    }
}
