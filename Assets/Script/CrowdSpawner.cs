using UnityEngine;
using UnityEngine.AI;

// Fills an area with crowd NPCs when the game starts.
// Put on an empty GameObject in the middle of the area, and drag your crowd prefab into "Crowd Prefab".
public class CrowdSpawner : MonoBehaviour
{
    [SerializeField] private GameObject crowdPrefab;
    [SerializeField] private int count = 12;
    [SerializeField] private float spawnRadius = 20f;

    private void Start()
    {
        if (crowdPrefab == null)
        {
            Debug.LogWarning("CrowdSpawner has no prefab assigned.", this);
            return;
        }

        int spawned = 0;
        int attempts = 0;

        // Some random points may land off the NavMesh, so allow extra attempts.
        while (spawned < count && attempts < count * 10)
        {
            attempts++;

            Vector3 randomPoint = transform.position + Random.insideUnitSphere * spawnRadius;
            randomPoint.y = transform.position.y;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                Quaternion facing = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                Instantiate(crowdPrefab, hit.position, facing, transform); // 'transform' = parent, keeps the Hierarchy tidy
                spawned++;
            }
        }

        if (spawned < count)
            Debug.LogWarning($"CrowdSpawner only found room for {spawned} of {count} NPCs. Is the NavMesh baked here?", this);
    }
}
