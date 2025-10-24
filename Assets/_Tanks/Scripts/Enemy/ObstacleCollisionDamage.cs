using UnityEngine;

namespace Tanks.Complete
{
    // Optional: This script makes the obstacle inflict damage to tanks on collision
    // Attach this to the EnemyObstacle prefab if you want obstacles to cause damage
    public class ObstacleCollisionDamage : MonoBehaviour
    {
        [Header("Damage Settings")]
        [Tooltip("Damage dealt to tanks on collision")]
        public float m_DamageOnCollision = 10f;
        [Tooltip("Time between consecutive damages to the same tank")]
        public float m_DamageCooldown = 1f;

        private float m_LastDamageTime = -10f;
        private TankHealth m_LastHitTank;

        private void OnTriggerEnter(Collider collision)
        {
            // Check if it hit a tank
            TankHealth tankHealth = collision.GetComponent<TankHealth>();
            if (tankHealth != null)
            {
                // Only apply damage if enough time has passed since the last damage
                if (Time.time - m_LastDamageTime > m_DamageCooldown || m_LastHitTank != tankHealth)
                {
                    DamageTank(tankHealth);
                    m_LastHitTank = tankHealth;
                    m_LastDamageTime = Time.time;
                }
            }
        }

        private void DamageTank(TankHealth tankHealth)
        {
            // You can call a public method on TankHealth here if available
            // For now, we just log it. You may need to add a public TakeDamage method to TankHealth
            Debug.Log($"Tank hit by obstacle! Damage: {m_DamageOnCollision}");
        }
    }
}
