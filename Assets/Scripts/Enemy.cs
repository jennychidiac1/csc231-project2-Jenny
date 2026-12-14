using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float health = 5f;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float chaseRange = 8f;
    [SerializeField] private bool spriteFacesRight = true;
    [SerializeField] private float deathTime = 1.2f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private float attackVerticalRange = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float hitDelay = 0.3f;
    [SerializeField] private int attackDamage = 1;

    [Header("Animation")]
    [SerializeField] private bool hasHitAnimation = false;

    [Header("Flying (bat)")]
    [SerializeField] private bool flying = false;
    [SerializeField] private float hoverHeight = 1f;
    [SerializeField] private float hoverDistance = 2.5f;   // how far to the side the bat floats
    [SerializeField] private float diveSpeed = 5f;
    [SerializeField] private float recoverTime = 0.8f;     // pause after a dive: the player's chance to hit it

    [Header("Boss")]
    [SerializeField] private bool bossMode = false;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpCooldown = 2f;
    [SerializeField] private float enrageSpeedMultiplier = 1.8f;
    [SerializeField] private float hurtCooldown = 1.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;
    private Transform player;
    private PlayerHealth playerHealth;
    private Color baseColor;
    private bool poppedIn;
    private bool dead;
    private bool attacking;
    private int attackIndex;
    private float nextAttackTime;
    private float maxHealth;
    private bool enraged;
    private float nextJumpTime;
    private float nextHurtTime;

    public float Health01 => Mathf.Clamp01(health / maxHealth);
    public event System.Action OnDied;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        baseColor = sr.color;
        maxHealth = health;
        if (flying) rb.gravityScale = 0f;   // bats don't fall
    }

    void OnEnable()
    {
        if (bossMode)
        {
            poppedIn = true;   // the boss is already standing there, so no grow-in effect
            return;
        }
        StartCoroutine(PopIn());
    }

    void Start()
    {
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        player = pc.transform;
        playerHealth = pc.GetComponent<PlayerHealth>();
    }

    IEnumerator PopIn()
    {
        poppedIn = false;
        Vector3 full = transform.localScale;
        float t = 0f;
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(full * 0.1f, full, t / 0.25f);
            yield return null;
        }
        transform.localScale = full;
        poppedIn = true;
    }

    void FixedUpdate()
    {
        if (dead || player == null || !poppedIn) return;

        if (bossMode) UpdateAirState();

        if (attacking)
        {
            // ground enemies stand still while attacking; the bat is moved by Swoop()
            if (!flying) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float dx = player.position.x - transform.position.x;
        float dist = Mathf.Abs(dx);
        float dir = Mathf.Sign(dx);

        if (dist < chaseRange)
        {
            sr.flipX = spriteFacesRight ? dir < 0f : dir > 0f;
        }

        if (flying)
        {
            FlyingMove(dist);
            return;
        }

        bool inAttackRange = dist <= attackRange
            && Mathf.Abs(player.position.y - transform.position.y) < attackVerticalRange;

        if (inAttackRange)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            SetSpeed(0f);
            if (Time.time >= nextAttackTime) StartCoroutine(Attack());
        }
        else if (moveSpeed > 0f && dist < chaseRange)
        {
            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
            SetSpeed(bossMode ? Mathf.Abs(dir * moveSpeed) : 1f);
            if (bossMode) TryJump(dist);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            SetSpeed(0f);
        }
    }

    // Boss: tell the Animator whether he is off the ground
    void UpdateAirState()
    {
        if (animator != null)
            animator.SetBool("InAir", Mathf.Abs(rb.linearVelocity.y) > 0.1f);
    }

    // Boss: jump when the player is on something higher
    void TryJump(float dist)
    {
        bool onGround = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
        bool playerAbove = player.position.y > transform.position.y + 1.5f;

        if (onGround && playerAbove && dist < 6f && Time.time >= nextJumpTime)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            nextJumpTime = Time.time + jumpCooldown;
        }
    }

    // Bat: float off to one side of the player at head height, then swoop when in position.
    void FlyingMove(float dist)
    {
        if (dist >= chaseRange)
        {
            rb.linearVelocity = Vector2.zero;
            SetSpeed(0f);
            return;
        }

        float side = Mathf.Sign(transform.position.x - player.position.x);
        if (side == 0f) side = 1f;

        Vector2 hoverPoint = new Vector2(player.position.x + side * hoverDistance,
                                         player.position.y + hoverHeight);
        Vector2 toPoint = hoverPoint - (Vector2)transform.position;

        if (toPoint.magnitude < 0.6f && Time.time >= nextAttackTime)
        {
            StartCoroutine(Swoop());
            return;
        }

        rb.linearVelocity = Vector2.ClampMagnitude(toPoint * 2f, moveSpeed);
        SetSpeed(1f);
    }

    IEnumerator Swoop()
    {
        attacking = true;
        nextAttackTime = Time.time + attackCooldown;
        if (animator != null) animator.SetTrigger("Attack1");

        Vector2 target = player.position;   // aims where she WAS, so she can dodge
        bool hit = false;
        float t = 0f;

        while (t < 0.4f && !dead)
        {
            Vector2 dir = (target - (Vector2)transform.position).normalized;
            rb.linearVelocity = dir * diveSpeed;

            if (!hit && playerHealth != null
                && Vector2.Distance(player.position, transform.position) <= attackRange)
            {
                playerHealth.TakeDamage(attackDamage);
                hit = true;
            }

            t += Time.deltaTime;
            yield return null;
        }

        // after the dive the bat hangs for a moment: that is the player's chance to hit it
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(recoverTime);

        attacking = false;
    }

    IEnumerator Attack()
    {
        attacking = true;
        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
        {
            int variants = bossMode ? 3 : 2;               // boss cycles attack 1, 2, 3
            animator.SetTrigger("Attack" + (attackIndex + 1));
            attackIndex = (attackIndex + 1) % variants;
        }

        yield return new WaitForSeconds(hitDelay);

        if (!dead && playerHealth != null)
        {
            float dist = Vector2.Distance(player.position, transform.position);
            if (dist <= attackRange + 0.3f) playerHealth.TakeDamage(attackDamage);
        }

        yield return new WaitForSeconds(0.4f);
        attacking = false;
    }

    void SetSpeed(float value)
    {
        if (animator != null) animator.SetFloat("Speed", value);
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;
        if (bossMode && !enabled) return;   // can't hurt the boss before the fight starts

        health -= amount;

        if (health <= 0f)
        {
            StartCoroutine(Die());
            return;
        }

        // below half health the boss gets faster and attacks more often
        if (bossMode && !enraged && Health01 <= 0.5f)
        {
            enraged = true;
            moveSpeed *= enrageSpeedMultiplier;
            attackCooldown *= 0.7f;
        }

        if (hasHitAnimation && animator != null && Time.time >= nextHurtTime)
        {
            animator.SetTrigger("Hit");
            nextHurtTime = Time.time + (bossMode ? hurtCooldown : 0f);
        }

        StartCoroutine(Flash());
    }

    IEnumerator Die()
    {
        dead = true;
        rb.linearVelocity = Vector2.zero;
        foreach (Collider2D c in GetComponents<Collider2D>()) c.enabled = false;
        rb.simulated = false;
        if (animator != null)
        {
            if (bossMode) animator.SetBool("InAir", false);
            animator.SetTrigger("Dead");
        }
        yield return new WaitForSeconds(deathTime);
        OnDied?.Invoke();
        Destroy(gameObject);
    }

    IEnumerator Flash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = baseColor;
    }
}