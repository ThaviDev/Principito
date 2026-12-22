using UnityEngine;

[RequireComponent (typeof(Rigidbody2D))]
public class C_PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D m_rb;
    [SerializeField] private C_PlayerAnimation m_Anim;
    [SerializeField] private C_RotateTowardsPlanet m_RotToPlanet;
    [SerializeField] private C_PlayerGroundDetector m_GroundDetector;
    [Header("Config")]
    [SerializeField] private float m_MoveSpeed = 5f;
    [SerializeField] private float m_Acceleration = 10f;
    [SerializeField] private float m_Deceleration = 3f;
    [SerializeField] private float m_AirRotationSpeed = 5f;

    private void Awake()
    {
        if (m_Anim == null) m_Anim = GetComponentInChildren<C_PlayerAnimation>();
        if (m_rb == null) m_rb = GetComponent<Rigidbody2D>();
        if (m_RotToPlanet == null) m_RotToPlanet = GetComponent<C_RotateTowardsPlanet>();
        if (m_GroundDetector == null) m_GroundDetector = GetComponent<C_PlayerGroundDetector>();
    }

    public void Grounded(Vector2 input)
    {
        m_RotToPlanet.CanRotate = true;

        Vector2 platformVel = Vector2.zero;
        if (m_GroundDetector != null && m_GroundDetector.CurrentDynamicPlanet != null)
        {
            //Debug.Log("estoy en planeta dinámico");
            platformVel = m_GroundDetector.CurrentDynamicPlanet.Rb.linearVelocity;
        }
        Vector2 relativeVel = m_rb.linearVelocity - platformVel;

        // Fuerza de input
        Vector2 worldForce = transform.TransformDirection(input) * m_MoveSpeed;
        m_rb.AddForce(worldForce * m_Acceleration, ForceMode2D.Force);

        if (relativeVel.magnitude > m_MoveSpeed)
        {
            //m_rb.linearVelocity = m_rb.linearVelocity.normalized * m_MoveSpeed;
            relativeVel = relativeVel.normalized * m_MoveSpeed;
            m_rb.linearVelocity = relativeVel + platformVel;
        }
        else
        {
            m_rb.AddForce(relativeVel * -m_Deceleration, ForceMode2D.Force);
            /*
            if (platformVel != Vector2.zero)
            {
                m_rb.linearVelocity = relativeVel + platformVel;
            }*/
        }

        // Flip Sprite
        Vector2 currentRelVel = m_rb.linearVelocity - platformVel;
        Vector2 localVel = transform.InverseTransformDirection(currentRelVel);
        if (input.x > 0.1f && localVel.x > 0.1f)
            m_Anim.FlipSprite(false);
        else if (input.x < -0.1f &&  localVel.x < -0.1f)
            m_Anim.FlipSprite(true);

        // Set Animation State
        //m_Anim.SetAnimationState?.Invoke(m_rb.linearVelocity.magnitude < 0.1f ? 
        m_Anim.SetAnimationState?.Invoke(currentRelVel.magnitude < 0.1f ?
            PlayerAnimationStates.idle : 
            PlayerAnimationStates.walk);
    }

    public void Fly()
    {
        m_RotToPlanet.CanRotate = false;

        // Rotacion hacia donde se dirije
        if (m_rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            Vector2 dir = m_rb.linearVelocity.normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            m_rb.rotation = Mathf.LerpAngle(m_rb.rotation, angle, Time.fixedDeltaTime * m_AirRotationSpeed);
        }
        m_Anim.SetAnimationState?.Invoke(PlayerAnimationStates.fly);
    }
}
