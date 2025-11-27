using Unity.VisualScripting.InputSystem;
using UnityEngine;
using System;

public class Milestone : BaseInteractable {

    public static Milestone Instance { get; private set; }

    public event EventHandler OnMilestoneInteracted;

    private void Awake() {
        // Set Instance
        Instance = this;
    }

    public override void Interact() {
        OnMilestoneInteracted?.Invoke(this, EventArgs.Empty);
    }

}
