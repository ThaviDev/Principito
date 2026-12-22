using UnityEngine;
using UnityEngine.Events;

public class C_ObjInteract : MonoBehaviour, I_Interactable
{
    public UnityEvent<GameObject> onInteract;
    public virtual bool CanInteract()
    {
        // Verificar si algo ya fue interactuado o no
        return true;
    }
    public virtual void Interact(GameObject player)
    {
        onInteract.Invoke(player);
        Debug.Log("El jugador interactuo con " + name);
        // Implementar la lógica de interacción aquí
    }
}
