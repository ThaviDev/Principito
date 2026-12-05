using Mono.Cecil;
using UnityEngine;

public class C_PlayerParticleManager : MonoBehaviour
{
    // Luego hay que ver como hacer un sonido
    [Header("Impulse Circle")]
    [SerializeField] private GameObject m_ImpulseCircle;
    private ParticleSystem m_ImpulseCircleParticles;
    [Header("Air Resistance")]
    [SerializeField] private GameObject m_AirResistance;
    private ParticleSystem m_AirResistanceParticles;
    [SerializeField] private float m_AirResistanceThreshold = 1f;
    [Header("References")]
    [SerializeField] private C_PlayerLaunchController m_PlayerLaunch;
    [SerializeField] private Rigidbody2D m_PyrRB;

    void Start()
    {
        if (m_PlayerLaunch == null)
        {
            m_PlayerLaunch = GetComponent<C_PlayerLaunchController>();
        }
        if (m_ImpulseCircle == null)
        {
            m_ImpulseCircle = FindAnyObjectByType<TAG_LaunchParticle>()?.gameObject;
        }
        if (m_AirResistance == null)
        {
            m_AirResistance = transform.GetComponentInChildren<C_ParticleRotationFromParent>()?.gameObject;
        }
        if (m_PyrRB == null)
        {
            m_PyrRB = GetComponent<Rigidbody2D>();
        }
        m_ImpulseCircleParticles = m_ImpulseCircle.GetComponent<ParticleSystem>();
        m_AirResistanceParticles = m_AirResistance.GetComponent<ParticleSystem>();
        m_PlayerLaunch.A_OnLaunchRelease += PlayerLaunches;
    }
    void PlayerLaunches(Vector2 dir, float force)
    {
        Debug.Log("Player launches");
        m_ImpulseCircle.transform.position = transform.position;
        m_ImpulseCircle.transform.rotation = Quaternion.FromToRotation(Vector2.up, dir);
        var main = m_ImpulseCircleParticles.main;
        main.startSize = force / 500f;
        main.startColor = new Color(1f, 1f, 1f, Mathf.Clamp01(force / 500f));
        var vel = m_ImpulseCircleParticles.velocityOverLifetime;
        vel.y = -12*(force / 500f);
        //m_ImpulseCircle.transform.rotation = transform.rotation;
        m_ImpulseCircleParticles.Play();
    }
    private void Update()
    {
        UpdateWindRes();
    }
    private void UpdateWindRes()
    {
        if (m_AirResistanceParticles == null) return;
        var emission = m_AirResistanceParticles.emission;
        var main = m_AirResistanceParticles.main;
        var velocity = m_PyrRB.linearVelocity.magnitude;
        if (velocity <= m_AirResistanceThreshold)
        {
            emission.rateOverTime = 0f;
            main.startColor = new Color(1f, 1f, 1f, 0f);
        }
        else if (velocity > m_AirResistanceThreshold)
        {
            emission.rateOverTime = Mathf.Clamp(velocity, 0f, 30f);
            main.startColor = new Color(1f, 1f, 1f, Mathf.Clamp01(velocity / 25f));
        }
    }
}
