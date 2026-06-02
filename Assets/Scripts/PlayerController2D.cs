using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    private Rigidbody2D body;
    private BoxCollider2D bodyCollider;
    private Transform groundCheck;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private int airJumpsRemaining;
    private float groundCheckDelay;

    private const int MaxAirJumps = 1;
    private const float MoveSpeed = 7.0f;
    private const float JumpForce = 10.5f;
    private const float JumpGroundDelay = 0.08f;
    private static readonly Vector2 GroundCheckSize = new Vector2(0.55f, 0.12f);

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        groundCheck = transform.Find("Ground Check");
        airJumpsRemaining = MaxAirJumps;
    }

    public void StopMoving()
    {
        horizontalInput = 0f;

        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    private void Update()
    {
        if (SimplePlatformerGame.Instance == null || !SimplePlatformerGame.Instance.IsPlaying)
        {
            return;
        }

        if (transform.position.y < -8.2f)
        {
            SimplePlatformerGame.Instance.RestartLevel();
            return;
        }

        if (groundCheckDelay > 0f)
        {
            groundCheckDelay -= Time.deltaTime;
        }

        bool grounded = groundCheckDelay <= 0f && IsGrounded();
        if (grounded)
        {
            airJumpsRemaining = MaxAirJumps;
        }

        horizontalInput = ReadHorizontalInput();

        if (spriteRenderer != null && Mathf.Abs(horizontalInput) > 0.01f)
        {
            spriteRenderer.flipX = horizontalInput < 0f;
        }

        if (ReadJumpPressed())
        {
            if (grounded)
            {
                Jump();
            }
            else if (airJumpsRemaining > 0)
            {
                airJumpsRemaining--;
                Jump();
            }
        }
    }

    private void FixedUpdate()
    {
        if (body == null)
        {
            return;
        }

        if (SimplePlatformerGame.Instance != null && !SimplePlatformerGame.Instance.IsPlaying)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }

        Vector2 velocity = body.linearVelocity;
        velocity.x = horizontalInput * MoveSpeed;
        body.linearVelocity = velocity;
    }

    private float ReadHorizontalInput()
    {
        float input = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            input -= 1f;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            input += 1f;
        }

        return Mathf.Clamp(input, -1f, 1f);
    }

    private bool ReadJumpPressed()
    {
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
    }

    private void Jump()
    {
        Vector2 velocity = body.linearVelocity;
        velocity.y = 0f;
        body.linearVelocity = velocity;
        body.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        groundCheckDelay = JumpGroundDelay;
    }

    private bool IsGrounded()
    {
        if (groundCheck == null || bodyCollider == null)
        {
            return false;
        }

        Collider2D[] hits = Physics2D.OverlapBoxAll(groundCheck.position, GroundCheckSize, 0f);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit != null && hit != bodyCollider && !hit.isTrigger)
            {
                return true;
            }
        }

        return false;
    }
}
