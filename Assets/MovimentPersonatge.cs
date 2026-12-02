using UnityEngine;

public class MovimentPersonatge : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D boxCollider;
    private Vector2 velocity;
    private bool jumpRequested;
    private bool isGrounded;
    private bool isStepping;
    
    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        isGrounded = boxCollider.IsTouchingLayers(groundLayer);
        isStepping = false;
        rb = GetComponent<Rigidbody2D>();
        if (groundLayer == 0)
        {
            groundLayer = LayerMask.GetMask("Ground");
        }
    }

    void Update()
    {
        if(isGrounded){
        velocity.x = Input.GetAxisRaw("Horizontal") * speed;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.Raycast(boxCollider.bounds.center, Vector2.down, boxCollider.bounds.extents.y, groundLayer);
        isStepping = Physics2D.Raycast(boxCollider.bounds.center, Vector2.down, boxCollider.bounds.extents.y - 0.125f, groundLayer);
        if(!isGrounded){
            velocity.y += gravity * Time.fixedDeltaTime; 
        }
        else
        {
            velocity.y = 0f;
        } 
        if (isStepping)
        {
            rb.position = new Vector2(rb.position.x, rb.position.y + 0.125f);
        }
        if (jumpRequested)
        {
            velocity.y = jumpForce;
            jumpRequested = false;
        }

        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
    }
}