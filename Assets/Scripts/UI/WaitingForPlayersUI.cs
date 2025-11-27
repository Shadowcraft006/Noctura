using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Services.Lobbies.Models;

public class WaitingForPlayersUI : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    [SerializeField] private TMP_Text lobbyNameText;
    [SerializeField] private TMP_Text lobbyCodeText;

    private void Awake()
    {
        startGameButton.onClick.AddListener(async () =>
        {
            await NocturaGameLobby.Instance.DeleteLobby();
            Loader.LoadNetwork(Loader.Scene.GameScene);
        });
    }


    private void Start()
    {
        Lobby lobby = NocturaGameLobby.Instance.GetLobby();

        lobbyNameText.text = "Lobby Name: " + lobby.Name;
        lobbyCodeText.text = "Lobby Code: " + lobby.LobbyCode;
    }
}
