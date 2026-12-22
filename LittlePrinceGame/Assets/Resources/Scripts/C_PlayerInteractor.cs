using System;
using UnityEngine;

public class C_PlayerInteractor : MonoBehaviour
{
    [SerializeField] float m_interactRange = 1f;
    [SerializeField] LayerMask m_interactableLayer;
    public bool TryInteract()
    {
        Vector2 center = transform.position;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(center, m_interactRange, m_interactableLayer);
        foreach (var collider in colliders)
        {
            I_Interactable interactable = collider.GetComponent<I_Interactable>();
            if (interactable != null && interactable.CanInteract())
            {
                interactable.Interact(gameObject);
                return true; // Interaction successful
            }
        }
        return false; // No interactable object found
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, m_interactRange);
    }
}
