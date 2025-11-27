using UnityEngine;
using Unity.Netcode;

public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private LayerMask enemyLayer;

    public void PerformRangedAttack(WeaponSO weapon)
    {
        float finalDamage = CalculateRangedDamage(weapon);

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, weapon.attackRange, enemyLayer))
        {
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamageServerRPC(finalDamage);
            }

            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 knockDir = (hit.collider.transform.position - transform.position).normalized;
                rb.AddForce(knockDir * weapon.knockbackForce, ForceMode.Impulse);
            }
        }
    }

    public void PerformMeleeAttack(WeaponSO weapon, bool heavyAttack)
    {
        float baseDamage = heavyAttack ? weapon.heavyAttackDamage : weapon.damage;
        float baseKnockback = heavyAttack ? weapon.heavyKnockbackForce : weapon.knockbackForce;

        float finalDamage = CalculateMeleeDamage(baseDamage, weapon.criticalHitChance, weapon.criticalHitMultiplier);

        Vector3 center = transform.position + transform.forward * (weapon.attackRange * 0.5f);
        float radius = weapon.attackRange;

        Collider[] hits = Physics.OverlapSphere(center, radius, enemyLayer);

        foreach (var hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamageServerRPC(finalDamage);
            }

            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 knockDir = (hit.transform.position - transform.position).normalized;
                rb.AddForce(knockDir * baseKnockback, ForceMode.Impulse);
            }
        }
    }

    private float CalculateRangedDamage(WeaponSO weapon)
    {
        bool isCrit = Random.value < weapon.criticalHitChance;
        float dmg = weapon.damage;
        if (isCrit)
        {
            dmg *= weapon.criticalHitMultiplier;
            Debug.Log("Critical Hit!");
        }
        return dmg;
    }

    private float CalculateMeleeDamage(float baseDamage, float critChance, float critMultiplier)
    {
        bool isCrit = Random.value < critChance;
        float dmg = baseDamage;
        if (isCrit)
        {
            dmg *= critMultiplier;
            Debug.Log("Critical Hit!");
        }
        return dmg;
    }
}