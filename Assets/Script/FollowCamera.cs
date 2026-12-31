using UnityEngine;

// Keeps the camera at a fixed offset behind/above the player.
// Put on the Main Camera (NOT as a child of the player) and drag the Player into "Target".
public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -7f);
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 velocity; // used internally by SmoothDamp

    // LateUpdate runs after all Update calls, so the player has already moved this frame.
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up);
    }
}
