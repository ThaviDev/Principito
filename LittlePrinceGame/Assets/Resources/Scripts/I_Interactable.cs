using UnityEngine;

public interface I_Interactable
{
    bool CanInteract();
    void Interact(GameObject player);
}
