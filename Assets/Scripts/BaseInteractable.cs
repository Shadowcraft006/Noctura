using Unity.VisualScripting.InputSystem;
using UnityEngine;

public class BaseInteractable : MonoBehaviour {

    public virtual void Interact() {
        Debug.Log("Interacting with " + gameObject.name);
    }
    
}