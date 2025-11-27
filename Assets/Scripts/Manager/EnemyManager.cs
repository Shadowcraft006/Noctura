using UnityEngine;
using Unity.Netcode;

public class EnemyManager : NetworkBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [SerializeField] private MobSO[] mobSOList;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void SpawnMob(MobSO mobSO, Vector3 position)
    {
        if (mobSO == null || mobSO.mobPrefab == null)
        {
            Debug.LogError("MobSO or Mob Prefab is not set.");
            return;
        }

        SpawnMobServerRPC(mobSO.name, position);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SpawnMobServerRPC(string mobSOName, Vector3 position)
    {
        MobSO mobSO = LoadMobSOByName(mobSOName);
        if (mobSO == null)
        {
            Debug.LogError($"Could not find MobSO with name '{mobSOName}'");
            return;
        }

        GameObject mobInstance = Instantiate(mobSO.mobPrefab, position, Quaternion.identity);

        NetworkObject netObj = mobInstance.GetComponent<NetworkObject>();
        if (netObj == null)
        {
            Debug.LogError($"Spawned mob '{mobSO.name}' has no NetworkObject component!");
            Destroy(mobInstance);
            return;
        }

        netObj.Spawn();

        Enemy enemy = mobInstance.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.InitializeMob(mobSO);
        }
        else
        {
            Debug.LogWarning($"Spawned mob '{mobSO.name}' has no Enemy component!");
        }
    }

    private MobSO LoadMobSOByName(string mobSOName)
    {
        foreach (var mobSO in mobSOList)
        {
            if (mobSO.name == mobSOName)
            {
                return mobSO;
            }
        }
        return null;
    }

}

