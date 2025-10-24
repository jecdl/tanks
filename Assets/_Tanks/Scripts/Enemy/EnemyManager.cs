using UnityEngine;
using System.Collections.Generic;

namespace Tanks.Complete
{
    // This script manages the spawning and control of obstacle enemies
    public class EnemyManager : MonoBehaviour
    {
        [Header("Spawning")]
        [Tooltip("Prefab of the obstacle enemy")]
        public GameObject m_ObstaclePrefab;
        [Tooltip("Number of obstacles to spawn during combat")]
        public int m_NumObstacles = 3;
        [Tooltip("Bounds where obstacles can spawn")]
        public Transform m_SpawnAreaMin;
        [Tooltip("Bounds where obstacles can spawn")]
        public Transform m_SpawnAreaMax;

        [Header("Settings")]
        [Tooltip("Offset from the ground to spawn obstacles")]
        public float m_SpawnHeightOffset = 0.5f;
        [Tooltip("Minimum distance between spawn points")]
        public float m_MinSpawnDistance = 3f;

        private List<GameObject> m_ActiveObstacles = new List<GameObject>();
        private bool m_IsActive;

        private void Start()
        {
            // Only initialize if we have the required prefab and spawn areas
            if (m_ObstaclePrefab == null)
            {
                Debug.LogWarning("EnemyManager: ObstaclePrefab is not assigned!");
                return;
            }

            if (m_SpawnAreaMin == null || m_SpawnAreaMax == null)
            {
                Debug.LogWarning("EnemyManager: Spawn area boundaries are not assigned!");
                return;
            }
        }

        // Spawn all obstacles when the round starts
        public void SpawnObstacles()
        {
            if (m_ObstaclePrefab == null)
            {
                Debug.LogWarning("EnemyManager: Cannot spawn obstacles without a prefab!");
                return;
            }

            // Clear previous obstacles
            DespawnAllObstacles();

            Vector3 minBounds = m_SpawnAreaMin.position;
            Vector3 maxBounds = m_SpawnAreaMax.position;

            // Spawn the requested number of obstacles
            for (int i = 0; i < m_NumObstacles; i++)
            {
                Vector3 spawnPosition = GetRandomSpawnPosition(minBounds, maxBounds);
                GameObject obstacle = Instantiate(m_ObstaclePrefab, spawnPosition, Quaternion.identity);

                m_ActiveObstacles.Add(obstacle);
            }

            m_IsActive = true;
        }

        // Get a random spawn position within bounds
        private Vector3 GetRandomSpawnPosition(Vector3 minBounds, Vector3 maxBounds)
        {
            Vector3 randomPos;
            bool validPosition = false;

            do
            {
                randomPos = new Vector3(
                    Random.Range(minBounds.x, maxBounds.x),
                    minBounds.y + m_SpawnHeightOffset,
                    Random.Range(minBounds.z, maxBounds.z)
                );

                // Check if position is far enough from other obstacles
                validPosition = true;
                foreach (GameObject obstacle in m_ActiveObstacles)
                {
                    if (Vector3.Distance(randomPos, obstacle.transform.position) < m_MinSpawnDistance)
                    {
                        validPosition = false;
                        break;
                    }
                }
            } while (!validPosition && m_ActiveObstacles.Count > 0);

            return randomPos;
        }

        // Stop all obstacles (e.g., during pause)
        public void StopAllObstacles()
        {
            foreach (GameObject obstacle in m_ActiveObstacles)
            {
                if (obstacle != null)
                {
                    EnemyObstacle obstacleScript = obstacle.GetComponent<EnemyObstacle>();
                    if (obstacleScript != null)
                    {
                        obstacleScript.Stop();
                    }
                }
            }
            m_IsActive = false;
        }

        // Resume all obstacles
        public void ResumeAllObstacles()
        {
            foreach (GameObject obstacle in m_ActiveObstacles)
            {
                if (obstacle != null)
                {
                    EnemyObstacle obstacleScript = obstacle.GetComponent<EnemyObstacle>();
                    if (obstacleScript != null)
                    {
                        obstacleScript.Resume();
                    }
                }
            }
            m_IsActive = true;
        }

        // Despawn all obstacles
        public void DespawnAllObstacles()
        {
            foreach (GameObject obstacle in m_ActiveObstacles)
            {
                if (obstacle != null)
                {
                    Destroy(obstacle);
                }
            }
            m_ActiveObstacles.Clear();
            m_IsActive = false;
        }

        // Get reference to active obstacles (for other systems if needed)
        public List<GameObject> GetActiveObstacles()
        {
            return new List<GameObject>(m_ActiveObstacles);
        }

        // Check if enemies are active
        public bool AreEnemiesActive()
        {
            return m_IsActive;
        }
    }
}
