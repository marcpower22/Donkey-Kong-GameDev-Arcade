using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class MovimentPersonatge : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private CapsuleCollider2D capsuleCollider;
    private float velocityX;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();

        // Fallback if groundLayer is not assigned in the Inspector
        if (groundLayer == 0)
        {
            groundLayer = LayerMask.GetMask("Ground");
        }
    }

    void Update()
    {
        if(capsuleCollider.IsTouchingLayers(groundLayer)){
        velocityX = Input.GetAxisRaw("Horizontal") * speed;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
        }
    }

    void FixedUpdate()
    {
        float velocityY = rb.linearVelocity.y;

        if (jumpRequested)
        {
            velocityY = jumpForce;
            jumpRequested = false;
        }

        rb.linearVelocity = new Vector2(velocityX, velocityY);
    }
}