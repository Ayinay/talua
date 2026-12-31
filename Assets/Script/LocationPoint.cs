using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Put this on an empty GameObject to mark a named place (e.g. "dock", "market", "home_kai").
// NPC schedules refer to places by this id.
public class LocationPoint : MonoBehaviour
{
    [SerializeField] private string locationId;

    // NPCs heading here spread out within this radius instead of all stacking on one exact point.
    [SerializeField] private float spreadRadius = 2f;

    // A random walkable spot near this location (or the exact point if nothing walkable is found).
    public Vector3 GetStandingPosition()
    {
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * spreadRadius;
        randomPoint.y = transform.position.y;

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            return hit.position;

        return transform.position;
    }

    // Select a LocationPoint in the Scene view to see its spread area as a yellow circle.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spreadRadius);
    }

    // A shared lookup table: id -> LocationPoint. "static" means it belongs to the class, not one object.
    // The comparer makes lookups ignore capitalization, so "Dock", "dock" and "DOCK" all match.
    private static readonly Dictionary<string, LocationPoint> all =
        new Dictionary<string, LocationPoint>(System.StringComparer.OrdinalIgnoreCase);

    public static LocationPoint Get(string id)
    {
        all.TryGetValue(id, out LocationPoint point);
        return point; // null if not found
    }

    private void Awake()
    {
        if (string.IsNullOrEmpty(locationId))
        {
            Debug.LogWarning("LocationPoint has no id: " + name, this);
            return;
        }
        all[locationId] = this;
    }

    private void OnDestroy()
    {
        if (!string.IsNullOrEmpty(locationId) && all.TryGetValue(locationId, out LocationPoint p) && p == this)
            all.Remove(locationId);
    }
}
