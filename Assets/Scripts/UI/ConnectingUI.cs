using UnityEngine;
using System;


public class ConnectingUI : MonoBehaviour
{

    private void Start()
    {
        NocturaGameMultiplayer.Instance.OnTryingToJoinGame += NocturaGameMultiplayer_OnTryingToJoinGame;
        NocturaGameMultiplayer.Instance.OnFailedToJoinGame += NocturaGameMultiplayer_OnFailedToJoinGame;
        Hide();
    }

    private void NocturaGameMultiplayer_OnFailedToJoinGame(object sender, EventArgs e)
    {
        Hide();
    }

    private void NocturaGameMultiplayer_OnTryingToJoinGame(object sender, EventArgs e)
    {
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

    private void OnDestroy()
    {
        NocturaGameMultiplayer.Instance.OnTryingToJoinGame -= NocturaGameMultiplayer_OnTryingToJoinGame;
        NocturaGameMultiplayer.Instance.OnFailedToJoinGame -= NocturaGameMultiplayer_OnFailedToJoinGame;
    }
}
