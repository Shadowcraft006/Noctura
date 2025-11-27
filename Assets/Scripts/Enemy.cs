using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

public class Enemy : NetworkBehaviour
{
    private MobSO mobSO;
    private float health;
    private float damage;
    private float cooldownTime;
    private DropPoolSO dropPoolSO;

    private NavMeshAgent agent;
    private float wanderRadius;
    private float wanderDelay;
    private float wanderTimer;
    private float detectionRadius;
    private float maxFollowDistance;
    private LayerMask playerLayer;
    private Transform targetPlayer;

    private void InitializeData()
    {
        if (mobSO == null) return;
        health = mobSO.health;
        damage = mobSO.damage;
        cooldownTime = mobSO.cooldownTime;
        dropPoolSO = mobSO.dropPoolSO;
        wanderRadius = mobSO.wanderRadius;
        wanderDelay = mobSO.wanderDelay;
        detectionRadius = mobSO.detectionRadius;
        maxFollowDistance = mobSO.maxFollowDistance;
    }

    public void InitializeMob(MobSO mobSO)
    {
        this.mobSO = mobSO;
        InitializeData();
    }

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        wanderTimer = wanderDelay;
        playerLayer = LayerMask.GetMask("Player");  // Hier wird der Player Layer gesetzt
    }

    private void Update()
    {
        if (!IsServer) return;

        DetectPlayer();

        if (targetPlayer != null)
            FollowPlayer();
        else
            Wander();
    }

    private void DetectPlayer()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);

        Transform closestPlayer = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            float distance = Vector3.Distance(transform.position, hit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlayer = hit.transform;
            }
        }

        if (closestPlayer != null)
            targetPlayer = closestPlayer;
        else
            targetPlayer = null;
    }

    private void FollowPlayer()
    {
        if (targetPlayer == null) return;

        float distance = Vector3.Distance(transform.position, targetPlayer.position);

        if (distance > maxFollowDistance)
        {
            targetPlayer = null;
            return;
        }

        agent.SetDestination(targetPlayer.position);
    }

    private void Wander()
    {
        wanderTimer += Time.deltaTime;
        if (wanderTimer >= wanderDelay)
        {
            if (Random.value < 0.3f)
            {
                agent.ResetPath();
                PlaceholderIdle();
            }
            else if (health > 0 && health <= mobSO.health * 0.2f && Random.value < 0.5f)
            {
                Vector3 fleeDirection = (transform.position - GetRandomNavPosition(transform.position, detectionRadius)).normalized;
                Vector3 fleePos = transform.position + fleeDirection * wanderRadius;
                NavMeshHit navHit;
                NavMesh.SamplePosition(fleePos, out navHit, wanderRadius, NavMesh.AllAreas);
                agent.SetDestination(navHit.position);
            }
            else
            {
                Vector3 newPos = GetRandomNavPosition(transform.position, wanderRadius);
                agent.SetDestination(newPos);
            }
            wanderTimer = 0;
        }
    }

    private void PlaceholderIdle()
    {
    }

    private Vector3 GetRandomNavPosition(Vector3 origin, float dist)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMesh.SamplePosition(randDirection, out NavMeshHit navHit, dist, NavMesh.AllAreas);
        return navHit.position;
    }

    [ServerRpc(RequireOwnership = false)]
    public void TakeDamageServerRPC(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            health = 0;
            Die();
        }

        UpdateHealthClientRPC(health);
    }

    [ClientRpc]
    private void UpdateHealthClientRPC(float newHealth)
    {
        health = newHealth;
    }

    private void Die()
    {
        DropLoot();
        NetworkObject.Despawn();
        Destroy(gameObject);
    }

    private void DropLoot()
    {
        if (dropPoolSO == null) return;
        List<ItemSO> drops = GetDrops(dropPoolSO);

        foreach (ItemSO item in drops)
            InventoryManager.Instance.AddItem(item);
    }

    private List<ItemSO> GetDrops(DropPoolSO pool)
    {
        List<ItemSO> result = new List<ItemSO>();

        foreach (var entry in pool.drops)
        {
            if (Random.value <= entry.dropChance)
            {
                result.Add(entry.item);

                int count = 1;
                while (count < entry.maxAmount && Random.value <= entry.repeatChance)
                {
                    result.Add(entry.item);
                    count++;
                }
            }
        }

        return result;
    }
}
