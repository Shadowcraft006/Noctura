using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] InventorySlot meleeWeaponSlot;
    [SerializeField] InventorySlot rangedWeaponSlot;

    private bool holdingMeleeButton = false;
    private float meleeAttackTimer = 0f;
    [SerializeField] private float meleeAttackTimerMax = 0.5f;

    private void Start()
    {
        GameInput.Instance.OnMeleeAttackStarted += GameInput_OnMeleeAttackStarted;
        GameInput.Instance.OnMeleeAttackCanceled += GameInput_OnMeleeAttackCanceled;
        GameInput.Instance.OnRangedAttackPerformed += GameInput_OnRangedAttackPerformed;
    }

    private void Update()
    {
        if (holdingMeleeButton && HasMeleeWeapon() && meleeAttackTimer <= meleeAttackTimerMax)
        {
            meleeAttackTimer += Time.deltaTime;
        }
    }

    private void GameInput_OnMeleeAttackStarted(object sender, System.EventArgs e)
    {
        holdingMeleeButton = true;
        meleeAttackTimer = 0f;
    }

    private void GameInput_OnMeleeAttackCanceled(object sender, System.EventArgs e)
    {
        holdingMeleeButton = false;
        if (meleeAttackTimer < meleeAttackTimerMax)
        {
            MeleeLightAttack();
        }
        else
        {
            MeleeHeavyAttack();
        }
    }

    private void GameInput_OnRangedAttackPerformed(object sender, System.EventArgs e)
    {
        RangedAttack();
    }

    public void MeleeLightAttack()
    {
        if (!HasMeleeWeapon()) return;
        
        PlayerCombat playerCombat = GetPlayerCombat();
        if (playerCombat != null)
        {
            playerCombat.PerformMeleeAttack(GetMeleeWeapon(), false);
        }
        else
        {
            Debug.LogError("No PlayerCombat component found!");
        }
    }

    public void MeleeHeavyAttack()
    {
        if (!HasMeleeWeapon()) return;
        
        PlayerCombat playerCombat = GetPlayerCombat();
        if (playerCombat != null)
        {
            playerCombat.PerformMeleeAttack(GetMeleeWeapon(), true);
        }
        else
        {
            Debug.LogError("No PlayerCombat component found!");
        }
    }

    public void RangedAttack()
    {
        if (!HasRangedWeapon()) return;
        
        PlayerCombat playerCombat = GetPlayerCombat();
        if (playerCombat != null)
        {
            playerCombat.PerformRangedAttack(GetRangedWeapon());
        }
        else
        {
            Debug.LogError("No PlayerCombat component found!");
        }
    }

    private PlayerCombat GetPlayerCombat()
    {
        if (PlayerController.LocalInstance != null)
        {
            return PlayerController.LocalInstance.GetComponent<PlayerCombat>();
        }
        else if (SimplePlayerController.Instance != null)
        {
            return SimplePlayerController.Instance.GetComponent<PlayerCombat>();
        }
        return null;
    }

    private bool HasMeleeWeapon()
    {
        return meleeWeaponSlot.GetDraggableItem() != null && meleeWeaponSlot.GetDraggableItem().GetItemSO() is WeaponSO;
    }

    private WeaponSO GetMeleeWeapon()
    {
        if (!HasMeleeWeapon()) return null;
        return meleeWeaponSlot.GetDraggableItem().GetItemSO() as WeaponSO;
    }

    private bool HasRangedWeapon()
    {
        return rangedWeaponSlot.GetDraggableItem() != null && rangedWeaponSlot.GetDraggableItem().GetItemSO() is WeaponSO;
    }

    private WeaponSO GetRangedWeapon()
    {
        if (!HasRangedWeapon()) return null;
        return rangedWeaponSlot.GetDraggableItem().GetItemSO() as WeaponSO;
    }
}
