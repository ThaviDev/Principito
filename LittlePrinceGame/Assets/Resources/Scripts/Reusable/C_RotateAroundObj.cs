using UnityEngine;

public class C_RotateAroundObj : MonoBehaviour
{
    [SerializeField] C_PlanetGrav m_NearestPlanet;
    [SerializeField] float m_currentSpeed;
    [SerializeField] bool m_randomizeSpeed;
    [SerializeField] float m_maxSpeed;
    [SerializeField] float m_minSpeed;
    [SerializeField] float m_reachNewSpeedTime;
    [SerializeField] float m_newSpeedGoal;
    [SerializeField] bool m_DirectionIsLeft;
    [SerializeField] bool m_canRotate;
    [SerializeField] float m_orbitRadius;
    [SerializeField] bool m_updateNearestPlanet;
    [SerializeField] bool m_useRigidBody;
    [SerializeField] Rigidbody2D m_rigidBody;
    private float m_angle;

    private void OnValidate()
    {
        if (Application.isPlaying) return;
        if (m_useRigidBody && m_rigidBody == null)
        {
            m_rigidBody = GetComponent<Rigidbody2D>();
        }
        //m_NearestPlanet = C_PlanetUtility.GetNearestPlanet(transform.position);
        var nearest = C_PlanetUtility.GetNearestPlanet(transform.position);
        if (nearest != null) m_NearestPlanet = nearest;
    }
    void Start()
    {
        if (m_updateNearestPlanet)
        m_NearestPlanet = C_PlanetUtility.GetNearestPlanet(transform.position);

        Vector2 delta = (Vector2)transform.position - (Vector2)m_NearestPlanet.transform.position;
        m_orbitRadius = delta.magnitude;
        m_angle = Mathf.Atan2(delta.y, delta.x);
        m_currentSpeed = Random.Range(m_minSpeed, m_maxSpeed);
        m_newSpeedGoal = m_currentSpeed;
    }

    private void FixedUpdate()
    {
        if (m_NearestPlanet == null || !m_canRotate) return;
        //Vector2 nextPosition = GetNextPosition();

        if (m_useRigidBody && m_rigidBody != null)
        {
            //m_rigidBody.MovePosition(nextPosition);
            Vector2 velocity = GetOrbitVelocity();
            m_rigidBody.linearVelocity = velocity;
        }
        else
        {
            transform.position = GetNextPosition();
        }
        if (m_randomizeSpeed)
        {
            if (Mathf.Abs(m_newSpeedGoal - m_currentSpeed) > 0.01f)
            {
                m_currentSpeed = Mathf.Lerp(m_currentSpeed, m_newSpeedGoal, Time.fixedDeltaTime / m_reachNewSpeedTime);
            } else
            {
                m_newSpeedGoal = GetNewRandSpeed();
            }
        }
    }
    private float GetNewRandSpeed()
    {
        return Random.Range(m_minSpeed, m_maxSpeed);
    }
    private Vector2 GetOrbitVelocity()
    {
        // La velocidad angular (radianes por segundo)
        float angularSpeed = m_orbitRadius > 0.0001f ? m_currentSpeed / m_orbitRadius : 0f;
        float dir = m_DirectionIsLeft ? 1f : -1f;

        // Actualizamos el ángulo para el siguiente frame
        m_angle += angularSpeed * dir * Time.fixedDeltaTime;

        // La dirección tangencial (perpendicular al radio) es: (-sin, cos)
        // Si giramos a la izquierda, es (-sin, cos). Si es a la derecha, se invierte.
        Vector2 tangentDirection = new Vector2(-Mathf.Sin(m_angle), Mathf.Cos(m_angle)) * dir;
        Vector2 tangentialVelocity = tangentDirection * m_currentSpeed;

        Vector2 parentVelocity = Vector2.zero;
        if (m_NearestPlanet is C_DynamicPlanetGrav dynamicParent && dynamicParent.Rb != null)
        {
            parentVelocity = dynamicParent.Rb.linearVelocity;
        }

        // Velocidad = dirección tangencial * rapidez
        return tangentialVelocity + parentVelocity;
    }
    Vector2 GetNextPosition()
    {
        float angularSpeed = m_orbitRadius > 0.0001f ? m_currentSpeed / m_orbitRadius : 0f;
        float dir = m_DirectionIsLeft ? 1f : -1f;
        m_angle += angularSpeed * dir * Time.fixedDeltaTime;

        Vector2 planetPos = m_NearestPlanet.transform.position;
        Vector2 offset = new Vector2(Mathf.Cos(m_angle), Mathf.Sin(m_angle)) * m_orbitRadius;
        //transform.position = planetPos + offset;
        return planetPos + offset;
    }
}
