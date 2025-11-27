using System;
using Unity.Netcode;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class PlayerAnimator : NetworkBehaviour
{
    private const string IS_WALKING = "isWalking";

    [SerializeField] private Animator animator;

    void Start()
    {
        PlayerController.LocalInstance.OnWalkingChanged += PlayerController_OnWalkingChanged;
    }

    private void PlayerController_OnWalkingChanged(bool obj)
    {
        if (!IsOwner) return;
        animator.SetBool(IS_WALKING, obj);
    }
}
