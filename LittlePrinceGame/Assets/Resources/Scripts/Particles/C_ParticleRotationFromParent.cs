using UnityEngine;

public class C_ParticleRotationFromParent : MonoBehaviour
{
    [SerializeField] private Transform m_parentTransform;
    [SerializeField] private bool m_ReverseRotation = false;
    private ParticleSystem m_particles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_particles = GetComponent<ParticleSystem>();
        if (m_parentTransform == null)
        {
            m_parentTransform = transform.parent;
        }

        // IMPORTANTE: desactivar la rotación 3D para que startRotation sea solo Z
        var main = m_particles.main;
        main.startRotation3D = false;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Convertimos el ángulo Z del padre a radianes (Unity usa radianes en startRotation)
        float zRad = m_parentTransform.eulerAngles.z * Mathf.Deg2Rad;

        var main = m_particles.main;
        main.startRotation = m_ReverseRotation ? zRad : -zRad; // Asigna la rotación inicial en Z
    }
}
