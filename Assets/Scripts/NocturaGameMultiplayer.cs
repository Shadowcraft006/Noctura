using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Unity.Netcode;
using System;

public class NocturaGameMultiplayer : NetworkBehaviour
{
    public const int MAX_PLAYERS = 2;

    public static NocturaGameMultiplayer Instance { get; private set; }

    public event EventHandler OnTryingToJoinGame;
    public event EventHandler OnFailedToJoinGame;
    private string gameId;

    private void Awake()
    {
        // Set Instance
        Instance = this;

        DontDestroyOnLoad(gameObject);
    }



    public void StartHost()
    {
        // Optimize network settings for better synchronization
        OptimizeNetworkSettings();
        
        NetworkManager.Singleton.ConnectionApprovalCallback += NetworkManager_ConnectionApprovalCallback;
        NetworkManager.Singleton.StartHost();
    }

    private void NetworkManager_ConnectionApprovalCallback(NetworkManager.ConnectionApprovalRequest connectionApprovalRequest, NetworkManager.ConnectionApprovalResponse connectionApprovalResponse)
    {
        // Bedingungen einstellen, die erfüllt sein müssen, damit jemand joinen 
        
        if (NetworkManager.Singleton.IsHost)
        {
            connectionApprovalResponse.Approved = true;
            return;
        }
        
        if (SceneManager.GetActiveScene().name != Loader.Scene.WaitingScene.ToString())
        {
            connectionApprovalResponse.Approved = false;
            connectionApprovalResponse.Reason = "You can only join in the Waiting Scene.";
            return;
        }

        if (NetworkManager.Singleton.ConnectedClientsIds.Count >= MAX_PLAYERS)
        {
            connectionApprovalResponse.Approved = false;
            connectionApprovalResponse.Reason = "The game is full.";
            return;
        }

        connectionApprovalResponse.Approved = true;
    }

    public void StartClient()
    {
        // Optimize network settings for better synchronization
        OptimizeNetworkSettings();
        
        OnTryingToJoinGame?.Invoke(this, EventArgs.Empty);
        NetworkManager.Singleton.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback;

        NetworkManager.Singleton.StartClient();
    }

    private void NetworkManager_OnClientDisconnectCallback(ulong clientId)
    {
        OnFailedToJoinGame?.Invoke(this, EventArgs.Empty);
        NetworkManager.Singleton.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
    }

    private void OptimizeNetworkSettings()
    {
        if (NetworkManager.Singleton != null)
        {
            // Increase tick rate for smoother synchronization (default: 30Hz -> 60Hz)
            NetworkManager.Singleton.NetworkConfig.TickRate = 60;

            // Optimize send rates for better responsiveness
            NetworkManager.Singleton.NetworkConfig.ClientConnectionBufferTimeout = 10;

            // Enable network time synchronization
            NetworkManager.Singleton.NetworkConfig.EnableTimeResync = true;

            Debug.Log($"Network optimized: TickRate={NetworkManager.Singleton.NetworkConfig.TickRate}Hz");
        }
    }

    public string GetGameId()
    {
        return gameId;
    }

    public void SetGameId(string newGameId)
    {
        gameId = newGameId;
    }

}
