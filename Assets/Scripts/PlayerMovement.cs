using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Collider arena;   // drag the floor here

    private Rigidbody rb;
    private Collider col;
    private Vector3 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    private void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        float x = 0f, z = 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1f;

        input = new Vector3(x, 0f, z).normalized;
    }

    private void FixedUpdate()
    {
        Bounds area = arena.bounds;
        Vector3 half = col.bounds.extents;

        Vector3 next = rb.position + input * speed * Time.fixedDeltaTime;
        next.x = Mathf.Clamp(next.x, area.min.x + half.x, area.max.x - half.x);
        next.z = Mathf.Clamp(next.z, area.min.z + half.z, area.max.z - half.z);

        Vector3 velocity = (next - rb.position) / Time.fixedDeltaTime;
        velocity.y = rb.linearVelocity.y;   // keep gravity working
        rb.linearVelocity = velocity;
    }
}
