using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private bool wasGrounded;
    public int Facing => sr.flipX ? -1 : 1;
    public bool canMove = true;
    private Animator animator;
    private SpriteRenderer sr;
    float stillTimer;
    const float capeIdleDelay = 3f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (!canMove)
        {
            moveInput = 0f;
            UpdateCapeIdle(false); 
            return;
        }
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        moveInput = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput = 1f;

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position, groundCheckRadius, groundLayer);

        if (kb.spaceKey.wasPressedThisFrame && isGrounded)
        {
            if (isGrounded && !wasGrounded) AudioManager.Instance.PlayLand();
            wasGrounded = isGrounded;
            AudioManager.Instance.PlayJump();
            Effects.Instance.LandDust(groundCheck.position);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        bool isStill = Mathf.Abs(moveInput) < 0.01f && isGrounded;
        UpdateCapeIdle(isStill);

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("YVelocity", rb.linearVelocity.y);

        if (moveInput > 0.01f) sr.flipX = false;
        else if (moveInput < -0.01f) sr.flipX = true;
    }

    void UpdateCapeIdle(bool isStill)
    {
        if (isStill)
        {
            stillTimer += Time.deltaTime;
            if (stillTimer >= capeIdleDelay)
                animator.SetBool("capeIdle", true);
        }
        else
        {
            stillTimer = 0f;
            animator.SetBool("capeIdle", false);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}