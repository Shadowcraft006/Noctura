using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NocturaGameLobby : MonoBehaviour
{

    private const string KEY_RELAY_JOIN_CODE = "RelayJoinCode";

    public static NocturaGameLobby Instance { get; private set; }

    public event EventHandler OnCreateLobbyStarted;
    public event EventHandler OnCreateLobbyFailed;
    public event EventHandler OnJoinStarted;
    public event EventHandler OnJoinFailed;
    public event EventHandler OnQuickJoinFailed;
    public event EventHandler<OnLobbyListChangedEventArgs> OnLobbyListChanged;

    public class OnLobbyListChangedEventArgs : EventArgs
    {
        public List<Lobby> LobbyList;
    }

    private Lobby joinedLobby;
    private float heartbeatTimer;
    private float listLobbiesTimer;

    private async void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        await InitializeUnityServicesAsync();
    }

    private async Task InitializeUnityServicesAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            var options = new InitializationOptions()
                .SetProfile(UnityEngine.Random.Range(0, 10000).ToString());

            await UnityServices.InitializeAsync(options);
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    private void Update()
    {
        HandleHeartbeat();
        HandlePeriodicListLobbies();
    }

    private async void HandlePeriodicListLobbies()
    {
        if (joinedLobby == null &&
            AuthenticationService.Instance.IsSignedIn &&
            SceneManager.GetActiveScene().name == Loader.Scene.LobbyScene.ToString())
        {
            listLobbiesTimer -= Time.deltaTime;
            if (listLobbiesTimer <= 0f)
            {
                listLobbiesTimer = 5f;
                await ListLobbies();
            }
        }
    }

    private async Task<Allocation> AllocateRelay()
    {
        try
        {
            return await RelayService.Instance.CreateAllocationAsync(NocturaGameMultiplayer.MAX_PLAYERS - 1);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Failed to allocate relay: {e.Message}");
            return null;
        }
    }

    private async Task<string> GetRelayJoinCode(Allocation allocation)
    {
        try
        {
            return await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Failed to get relay join code: {e.Message}");
            return null;
        }
    }

    private async Task<JoinAllocation> JoinRelay(string joinCode)
    {
        try
        {
            return await RelayService.Instance.JoinAllocationAsync(joinCode);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Failed to join relay: {e.Message}");
            return null;
        }
    }

    public async void CreateLobby(string lobbyName, bool isPrivate) {
        OnCreateLobbyStarted?.Invoke(this, EventArgs.Empty);
        try {
            joinedLobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, NocturaGameMultiplayer.MAX_PLAYERS, new CreateLobbyOptions {
                IsPrivate = isPrivate,
            });

            Allocation allocation = await AllocateRelay();

            string relayJoinCode = await GetRelayJoinCode(allocation);

            await LobbyService.Instance.UpdateLobbyAsync(joinedLobby.Id, new UpdateLobbyOptions {
                Data = new Dictionary<string, DataObject> {
                     { KEY_RELAY_JOIN_CODE , new DataObject(DataObject.VisibilityOptions.Member, relayJoinCode) }
                 }
            });

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));    

            NocturaGameMultiplayer.Instance.StartHost();
            Loader.LoadNetwork(Loader.Scene.WaitingScene);
        } catch (LobbyServiceException e) {
            Debug.Log(e);
            OnCreateLobbyFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    public async void QuickJoin() {
        OnJoinStarted?.Invoke(this, EventArgs.Empty);
        try {
            joinedLobby = await LobbyService.Instance.QuickJoinLobbyAsync();

            string relayJoinCode = joinedLobby.Data[KEY_RELAY_JOIN_CODE].Value;

            JoinAllocation joinAllocation = await JoinRelay(relayJoinCode);

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));

            NocturaGameMultiplayer.Instance.StartClient();
        } catch (LobbyServiceException e) {
            Debug.Log(e);
            OnQuickJoinFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    public async void JoinWithCode(string lobbyCode) {
        OnJoinStarted?.Invoke(this, EventArgs.Empty);
        try {
            joinedLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode);

            string relayJoinCode = joinedLobby.Data[KEY_RELAY_JOIN_CODE].Value;

            JoinAllocation joinAllocation = await JoinRelay(relayJoinCode);

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));

            NocturaGameMultiplayer.Instance.StartClient();
        } catch (LobbyServiceException e) {
            Debug.Log(e);
            OnJoinFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    public async void JoinWithId(string lobbyId) {
        OnJoinStarted?.Invoke(this, EventArgs.Empty);
        try {
            joinedLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyId);

            string relayJoinCode = joinedLobby.Data[KEY_RELAY_JOIN_CODE].Value;

            JoinAllocation joinAllocation = await JoinRelay(relayJoinCode);

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));

            NocturaGameMultiplayer.Instance.StartClient();
        } catch (LobbyServiceException e) {
            Debug.Log(e);
            OnJoinFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    private async void HandleHeartbeat()
    {
        if (IsLobbyHost())
        {
            heartbeatTimer -= Time.deltaTime;
            if (heartbeatTimer <= 0f)
            {
                heartbeatTimer = 15f;
                try
                {
                    await LobbyService.Instance.SendHeartbeatPingAsync(joinedLobby.Id);
                }
                catch (LobbyServiceException e)
                {
                    Debug.LogError($"Heartbeat failed: {e.Message}");
                }
            }
        }
    }

    private async Task ListLobbies()
    {
        try
        {
            var opts = new QueryLobbiesOptions
            {
                Filters = new List<QueryFilter>
                {
                    new QueryFilter(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT)
                }
            };

            var resp = await LobbyService.Instance.QueryLobbiesAsync(opts);
            OnLobbyListChanged?.Invoke(this, new OnLobbyListChangedEventArgs { LobbyList = resp.Results });
        }
        catch (LobbyServiceException e)
        {
            Debug.LogError($"ListLobbies failed: {e.Message}");
        }
    }

    private bool IsLobbyHost()
    {
        return joinedLobby != null &&
               joinedLobby.HostId == AuthenticationService.Instance.PlayerId;
    }

    public async Task DeleteLobby()
    {
        if (joinedLobby != null)
        {
            try
            {
                await LobbyService.Instance.DeleteLobbyAsync(joinedLobby.Id);
                joinedLobby = null;
            }
            catch (LobbyServiceException e)
            {
                Debug.LogError($"DeleteLobby failed: {e.Message}");
            }
        }
    }

    public async Task LeaveLobby()
    {
        if (joinedLobby != null)
        {
            try
            {
                await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, AuthenticationService.Instance.PlayerId);
                joinedLobby = null;
            }
            catch (LobbyServiceException e)
            {
                Debug.LogError($"LeaveLobby failed: {e.Message}");
            }
        }
    }

    public async Task KickPlayer(string playerId)
    {
        if (IsLobbyHost())
        {
            try
            {
                await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, playerId);
            }
            catch (LobbyServiceException e)
            {
                Debug.LogError($"KickPlayer failed: {e.Message}");
            }
        }
    }

    public Lobby GetLobby() => joinedLobby;

    /// <summary>
    /// Erstellt eine Lobby und speichert gameId als public, indexiertes String-Feld (S1).
    /// Nutzt NocturaGameMultiplayer.MAX_PLAYERS als MaxPlayers.
    /// </summary>
    public async Task<Lobby> CreateLobbyWithGameIdAsync(string lobbyName, string gameId = null)
    {
        if (string.IsNullOrWhiteSpace(lobbyName))
        {
            throw new ArgumentNullException(nameof(lobbyName), "Argument should be non-null, non-empty & not only whitespaces.");
        }

        var createOptions = new CreateLobbyOptions
        {
            IsPrivate = false,
            Data = new Dictionary<string, DataObject>
            {
                {
                    "gameId",
                    new DataObject(
                        visibility: DataObject.VisibilityOptions.Public,
                        value: gameId,
                        index: DataObject.IndexOptions.S1
                    )
                }
            }
        };

        try
        {
            Lobby created = await LobbyService.Instance.CreateLobbyAsync(lobbyName, NocturaGameMultiplayer.MAX_PLAYERS, createOptions);
            Debug.Log($"Lobby erstellt: {created.Id} (gameId={gameId})");

            Allocation allocation = await AllocateRelay();
            if (allocation == null)
            {
                throw new Exception("Failed to allocate relay server");
            }

            string relayJoinCode = await GetRelayJoinCode(allocation);
            if (string.IsNullOrEmpty(relayJoinCode))
            {
                throw new Exception("Failed to get relay join code");
            }

            await LobbyService.Instance.UpdateLobbyAsync(created.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject> {
                     { KEY_RELAY_JOIN_CODE , new DataObject(DataObject.VisibilityOptions.Member, relayJoinCode) }
                }
            });

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));

            NocturaGameMultiplayer.Instance.StartHost();
            Loader.LoadNetwork(Loader.Scene.WaitingScene);
            
            joinedLobby = created;  // Set the joinedLobby field after successful creation
            return created;
        }
        catch (LobbyServiceException lse)
        {
            Debug.LogError($"CreateLobbyWithGameIdAsync fehlgeschlagen: {lse.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Unerwarteter Fehler beim Erstellen der Lobby: {ex}");
            return null;
        }
    }

    /// <summary>
    /// QuickJoin: sucht eine Lobby mit dem gleichen gameId (S1) und joint sie.
    /// Gibt die gejointe Lobby zurück oder null, wenn nichts gefunden / Join fehlgeschlagen.
    /// </summary>
    public async Task<Lobby> QuickJoinByGameIdAsync(string gameId = null)
    {
        var filters = new List<QueryFilter>
        {
            new QueryFilter(
                field: QueryFilter.FieldOptions.S1,
                op: QueryFilter.OpOptions.EQ,
                value: gameId
            )
        };

        var quickOptions = new QuickJoinLobbyOptions
        {
            Filter = filters
        };

        try
        {
            // Wenn keine Lobby gefunden wird, wirft QuickJoinLobbyAsync eine LobbyServiceException
            Lobby joined = await LobbyService.Instance.QuickJoinLobbyAsync(quickOptions);
            Debug.Log($"QuickJoin erfolgreich: {joined.Id} (gameId={gameId})");
            return joined;
        }
        catch (LobbyServiceException lse)
        {
            // z.B. keine passende Lobby oder Lobby voll
            Debug.LogWarning($"QuickJoinByGameIdAsync: keine passende Lobby oder Fehler: {lse.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Unerwarteter Fehler beim QuickJoin: {ex}");
            return null;
        }
    }

    public async Task TryQuickJoinOrCreateBySaveObjectAsync(SaveObject saveObject)
    {
        try
        {
            string gameId = saveObject.gameId;
            var joinedLobby = await QuickJoinByGameIdAsync(gameId);
            if (joinedLobby != null)
            {
                // Successfully joined an existing lobby
                string relayJoinCode = joinedLobby.Data[KEY_RELAY_JOIN_CODE].Value;
                JoinAllocation joinAllocation = await JoinRelay(relayJoinCode);
                NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));
                NocturaGameMultiplayer.Instance.StartClient();
            }
            else
            {
                // No existing lobby found, create a new one
                if (string.IsNullOrWhiteSpace(gameId))
                {
                    throw new ArgumentException("GameId cannot be null or empty");
                }
                
                string lobbyName = $"Game_{gameId}_{DateTime.UtcNow.Ticks}";
                joinedLobby = await CreateLobbyWithGameIdAsync(lobbyName, gameId);
                
                if (joinedLobby == null)
                {
                    throw new Exception("Failed to create lobby");
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Fehler beim QuickJoin/Create: {ex}");
        }
    }

}
