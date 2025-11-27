using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class TestingNetcodeUI : MonoBehaviour
{

    [SerializeField] private Button startHostButton;
    [SerializeField] private Button startClientButton;

    private void Awake()
    {
        startHostButton.onClick.AddListener(() =>
        {
            NocturaGameMultiplayer.Instance.StartHost();
            Debug.Log("Host started");
            Hide();
        });
        startClientButton.onClick.AddListener(() =>
        {
            NocturaGameMultiplayer.Instance.StartClient();
            Debug.Log("Client started");
            Hide();
        });
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

}
