using UnityEngine;
using UnityEngine.InputSystem;

public class MissileMovementTest : MonoBehaviour
{
    [SerializeField] float speed;
    private Rigidbody2D rb;
    private Vector2 target;
    private Camera cam;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        cam = Camera.main;
    }

    void FixedUpdate()
    {
        target = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        Vector2 velDir = rb.linearVelocity.normalized;

        Vector2 f = speed * (dir - Vector2.Dot(dir, velDir) * velDir).normalized;

        rb.AddForce(f, ForceMode2D.Force);
    }
}
