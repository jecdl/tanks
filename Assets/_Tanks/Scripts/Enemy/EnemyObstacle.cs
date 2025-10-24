using UnityEngine;

namespace Tanks.Complete
{
    // This script controls the behavior of obstacle enemies that roam around the battlefield
    // and obstruct the player tanks during combat
    public class EnemyObstacle : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("The speed at which this obstacle moves")]
        public float m_Speed = 5f;
        [Tooltip("Time between direction changes")]
        public float m_DirectionChangeInterval = 3f;
        [Tooltip("Range of random turn angle")]
        public float m_TurnRange = 45f;

        [Header("Physics")]
        [Tooltip("The rigidbody component for movement")]
        public Rigidbody m_Rigidbody;
        [Tooltip("Radius for obstacle collision detection")]
        public float m_CollisionRadius = 2f;
        [Tooltip("Obstacles layer to avoid")]
        public LayerMask m_ObstacleLayer;

        [Header("Visual")]
        [Tooltip("Color of the obstacle")]
        public Color m_ObstacleColor = new Color(1f, 0.5f, 0f, 1f); // Orange by default
        [Tooltip("Material to use for the obstacle")]
        public Material m_Material;

        private Vector3 m_CurrentDirection;
        private float m_DirectionChangeTimer;
        private bool m_IsActive;

        private void Awake()
        {
            if (m_Rigidbody == null)
                m_Rigidbody = GetComponent<Rigidbody>();

            // Set initial random direction
            ChangeDirection();
        }

        private void OnEnable()
        {
            m_IsActive = true;
            m_DirectionChangeTimer = m_DirectionChangeInterval;
        }

        private void OnDisable()
        {
            m_IsActive = false;
        }

        private void FixedUpdate()
        {
            if (!m_IsActive)
                return;

            // Update direction timer
            m_DirectionChangeTimer -= Time.fixedDeltaTime;
            if (m_DirectionChangeTimer <= 0f)
            {
                ChangeDirection();
                m_DirectionChangeTimer = m_DirectionChangeInterval;
            }

            // Move in current direction
            m_Rigidbody.linearVelocity = m_CurrentDirection * m_Speed;
        }

        private void ChangeDirection()
        {
            // Get random direction with slight variation
            float randomAngle = Random.Range(-m_TurnRange, m_TurnRange);
            float currentAngle = Mathf.Atan2(m_CurrentDirection.z, m_CurrentDirection.x) * Mathf.Rad2Deg;
            float newAngle = (currentAngle + randomAngle) * Mathf.Deg2Rad;

            m_CurrentDirection = new Vector3(Mathf.Cos(newAngle), 0f, Mathf.Sin(newAngle)).normalized;
        }

        // Check if this obstacle collides with something
        private void OnTriggerEnter(Collider collision)
        {
            // If hitting a wall or boundary, change direction
            if (collision.CompareTag("Boundary") || collision.name.Contains("Wall"))
            {
                ChangeDirection();
                m_DirectionChangeTimer = m_DirectionChangeInterval;
            }
        }

        // Get the current position for debugging or AI purposes
        public Vector3 GetPosition()
        {
            return transform.position;
        }

        // Stop the obstacle
        public void Stop()
        {
            m_IsActive = false;
            m_Rigidbody.linearVelocity = Vector3.zero;
        }

        // Resume the obstacle movement
        public void Resume()
        {
            m_IsActive = true;
        }
    }
}
