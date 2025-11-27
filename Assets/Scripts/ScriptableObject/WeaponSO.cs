using UnityEngine;


[CreateAssetMenu(fileName = "NewWepon", menuName = "Items/Weapon")]
public class WeaponSO : ItemSO
{
    public GameObject weaponPrefab;
    public int damage;
    public float cooldownTime;
    public float attackRange;
    public float durability;
    public float knockbackForce;
    public float criticalHitChance;
    public float criticalHitMultiplier;
    public float heavyAttackDamage;
    public float heavyKnockbackForce;
    
}

// Vorlage für die Waffen

