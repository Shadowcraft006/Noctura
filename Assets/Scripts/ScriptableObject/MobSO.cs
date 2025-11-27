using UnityEngine;

[CreateAssetMenu(fileName = "NewMob", menuName = "Mobs/Mob")]
public class MobSO : ScriptableObject
{
    public string mobID;
    public string mobName;
    [TextArea] public string description;
    public DropPoolSO dropPoolSO;
    public MobType mobType;
    public GameObject mobPrefab;
    public float health;
    public float damage;
    public float cooldownTime;
    public float wanderRadius;
    public float wanderDelay;
    public float detectionRadius;
    public float maxFollowDistance;
}
