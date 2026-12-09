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

        // Only activate once, when the player enters.
        if (_hasTriggered || other.gameObject.name != "Player")
            return;

        if (EnemyPrefab == null || SpawnPoints.Length == 0)
            return;

        _hasTriggered = true;

        foreach (Transform spawnPoint in SpawnPoints)
        {
            if (spawnPoint == null)
                continue;

            // Ensure the enemy spawns on the baked NavMesh.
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

                if (enemyBehavior != null)
                {
                    enemyBehavior.PatrolRoute = PatrolRoute;
                }

                Debug.Log("Enemy spawned!");
            }
            else
            {
                Debug.LogWarning("Spawn point is outside the NavMesh.");
            }
        }
    }
}