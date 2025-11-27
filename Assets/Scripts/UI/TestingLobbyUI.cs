using UnityEngine;
using UnityEngine.UI;

public class TestingLobbyUI : MonoBehaviour
{
    [SerializeField] private Button createGameButton;
    [SerializeField] private Button joinGameButton;

    private void Awake()
    {
        createGameButton.onClick.AddListener(() =>
        {
            NocturaGameMultiplayer.Instance.StartHost();
            Loader.LoadNetwork(Loader.Scene.WaitingScene);
        });

        joinGameButton.onClick.AddListener(() =>
        {
            NocturaGameMultiplayer.Instance.StartClient();
        });
    }
}
