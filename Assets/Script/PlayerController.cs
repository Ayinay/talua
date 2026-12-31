using UnityEngine;
using UnityEngine.InputSystem; // the new Input System (Unity 6 default)

// WASD movement relative to where the camera is looking.
// Put on your Player capsule (which needs a CharacterController, added automatically).
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float turnSpeed = 720f; // degrees per second
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private Transform cam;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main.transform; // needs a camera tagged "MainCamera" (the default one is)
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return; // no keyboard connected

        // Read WASD as a -1..1 input on each axis.
        float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
        float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
        Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f); // so diagonals aren't faster

        // "Forward" means away from the camera, flattened onto the ground.
        Vector3 forward = cam.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = cam.right;
        right.y = 0f;
        right.Normalize();
        Vector3 move = forward * input.z + right * input.x;

        // Smoothly turn to face the direction we're walking.
        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // CharacterController doesn't do gravity for us, so we add it by hand.
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f; // small push down keeps us "stuck" to the ground
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}
