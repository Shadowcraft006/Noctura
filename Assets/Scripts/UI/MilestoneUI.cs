using System;
using Unity.VisualScripting.InputSystem;
using UnityEngine;

public class MilestoneUI : MonoBehaviour {

    public static MilestoneUI Instance { get; private set; }

    [SerializeField] private GameObject milestoneUIChild;
    [SerializeField] private float cooldownMax = .5f;
    private float cooldown;
    

    private void Awake() {
        // Set Instance
        Instance = this;
    }

    private void Start() {
        Milestone.Instance.OnMilestoneInteracted += Milestone_OnMilestoneInteracted;
        GameInput.Instance.OnCloseUIPressed += GameInput_OnCloseUIPressed;

        Hide();
    }

    private void Update() {
        // Update the cooldown timer
        if (cooldown > 0) cooldown -= Time.deltaTime;
    }

    private void Milestone_OnMilestoneInteracted(object sender, EventArgs e) {
        if (cooldown > 0) return;
        
        if (GetMilestoneUIActive()) {
            Hide();
            PlayerController.LocalInstance.SetMoveFactor(1);
            PlayerController.LocalInstance.SetRotationFactor(1);
        }
        else {
            Show();
            PlayerController.LocalInstance.SetMoveFactor(0);
            PlayerController.LocalInstance.SetRotationFactor(0);
        }

        cooldown = cooldownMax;
    }

    private void GameInput_OnCloseUIPressed(object sender, EventArgs e) {
        if (GetMilestoneUIActive()) {
            Hide();
            PlayerController.LocalInstance.SetMoveFactor(1);
            PlayerController.LocalInstance.SetRotationFactor(1);
        }
    }

    private void Show() {
        // Show the UI
        milestoneUIChild.SetActive(true);
    }

    private void Hide() {
        // Hide the UI
        milestoneUIChild.SetActive(false);
    }

    public bool GetMilestoneUIActive() {
        return milestoneUIChild.activeSelf;
    }
    
}
