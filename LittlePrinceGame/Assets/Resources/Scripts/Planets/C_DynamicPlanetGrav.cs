using UnityEngine;

public class C_DynamicPlanetGrav : C_PlanetGrav
{
    [Header("Dynamic Settings")]
    [SerializeField] Rigidbody2D m_rb;
    public Rigidbody2D Rb { get { return m_rb; } }
    public Vector2 CurrentVelocity { get; private set; }
    private void Awake()
    {
        if (m_rb == null)
            m_rb = GetComponent<Rigidbody2D>();
    }
}
