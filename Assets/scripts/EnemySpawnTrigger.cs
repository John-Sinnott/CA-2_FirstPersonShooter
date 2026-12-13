using UnityEngine;
using UnityEngine.AI;

public class EnemySpawnTrigger : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject EnemyPrefab;
    public Transform[] SpawnPoints;
    public Transform PatrolRoute;

    private bool _hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.gameObject.name);

        // Only activate when the player enters and prevent
        // enemies from spawning repeatedly in the same trigger.
        if (_hasTriggered || other.gameObject.name != "Player")
            return;

        if (EnemyPrefab == null || SpawnPoints.Length == 0)
            return;

        _hasTriggered = true;

        // Spawn an enemy at each assigned spawn point.
        foreach (Transform spawnPoint in SpawnPoints)
        {
            if (spawnPoint == null)
                continue;

            // Search within 2 units of the spawn point for a valid
            // NavMesh position so the enemy can navigate the level.
            if (NavMesh.SamplePosition(
                spawnPoint.position,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
            {
                GameObject enemy = Instantiate(
                    EnemyPrefab,
                    hit.position,
                    spawnPoint.rotation
                );

                EnemyBehavior enemyBehavior =
                    enemy.GetComponent<EnemyBehavior>();

                // Assign the patrol route to the newly spawned enemy
                // for use when continuous chasing is disabled.
                if (enemyBehavior != null)
                {
                    enemyBehavior.PatrolRoute = PatrolRoute;
                }

                Debug.Log("Enemy spawned!");
            }
            else
            {
                // Skip invalid spawn points rather than creating
                // enemies that cannot navigate the environment.
                Debug.LogWarning("Spawn point is outside the NavMesh.");
            }
        }
    }
}