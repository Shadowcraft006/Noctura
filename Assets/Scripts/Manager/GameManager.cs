using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Unity.Netcode;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Transform playerPrefab;


    private void Awake()
    {
        // Set Instance
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += SceneManager_OnLoadEventCompleted;
        }
    }

    private void SceneManager_OnLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        // Spawn all players when the scene is loaded
        SpawnPlayers();
        SaveManager.Instance.LoadData();
        NocturaGameMultiplayer.Instance.SetGameId(System.Guid.NewGuid().ToString());
        SaveGameIdOnAllClientsServerRpc();

        SaveManager.Instance.SaveOnAllClientsServerRpc();
    }

    [ServerRpc(RequireOwnership = false)]
    public void SaveGameIdOnAllClientsServerRpc()
    {
        string currentGameId = NocturaGameMultiplayer.Instance.GetGameId();
        SaveGameIdOnAllClientsClientRpc(currentGameId);
    }

    [ClientRpc]
    private void SaveGameIdOnAllClientsClientRpc(string gameId)
    {
        Debug.Log($"Save triggered on client {NetworkManager.Singleton.LocalClientId} with GameID: {gameId}");

        // Setze die GameID lokal (damit SaveObject sie korrekt erhält)
        NocturaGameMultiplayer.Instance.SetGameId(gameId);
    }


    public void SpawnPlayers()
    {
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            Transform playerTransform = Instantiate(playerPrefab);
            playerTransform.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
        }
    }

    public void LoadSinglePlayer()
    {
        Debug.Log("GameManager: Loading single player scene...");
        Transform playerTransform = Instantiate(playerPrefab);
    }


}
