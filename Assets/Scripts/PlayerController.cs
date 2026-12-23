using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Hareket")]
    public float moveSpeed = 6f;
    public float jumpForce = 13f;

    [Header("Zemin kontrolu")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Saldiri")]
    public Transform attackPoint;
    public float attackRange = 1.3f;
    public int attackDamage = 10;
    public float attackCooldown = 0.45f;

    public Animator anim;

    Rigidbody2D rb;
    Health health;
    bool isGrounded;
    bool isDead;
    float moveInput;
    float lockTimer;      // saldiri / hasar aninda hareketi kilitler
    float cooldownTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        if (anim == null) anim = GetComponent<Animator>();
    }

    void Start()
    {
        health.OnHurt += OnHurt;
        health.OnDied += OnDied;
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        lockTimer -= Time.deltaTime;
        cooldownTimer -= Time.deltaTime;
        bool locked = lockTimer > 0f;

        moveInput = locked ? 0f : Input.GetAxisRaw("Horizontal");

        if (!locked && isGrounded && Input.GetButtonDown("Jump"))
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (!locked && cooldownTimer <= 0f && (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0)))
        {
            anim.SetTrigger("Attack");
            cooldownTimer = attackCooldown;
            lockTimer = 0.35f;
        }

        Flip();
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetFloat("YVelocity", rb.linearVelocity.y);
        anim.SetBool("IsGrounded", isGrounded);
    }

    void FixedUpdate()
    {
        float x = isDead ? 0f : moveInput * moveSpeed;
        rb.linearVelocity = new Vector2(x, rb.linearVelocity.y);
    }

    void Flip()
    {
        Vector3 s = transform.localScale;
        if (moveInput > 0) s.x = Mathf.Abs(s.x);
        else if (moveInput < 0) s.x = -Mathf.Abs(s.x);
        transform.localScale = s;
    }

    // Player_Attack1 animasyonundaki "AttackHit" eventi bu fonksiyonu cagirir.
    public void AttackHit()
    {
        Fx.Burst(attackPoint.position, new Color(1f, 0.95f, 0.5f), 18, 4f, 0.15f, 0.35f);   // her saldirida parcacik
        foreach (var c in Physics2D.OverlapCircleAll(attackPoint.position, attackRange))
        {
            var boss = c.GetComponent<BossController>();
            if (boss == null) continue;
            var h = boss.GetComponent<Health>();
            if (h != null && !h.IsDead)
            {
                h.TakeDamage(attackDamage);
                Fx.Burst(c.bounds.center, new Color(1f, 0.25f, 0.2f), 30, 6f, 0.2f, 0.5f);
            }
        }
    }

    void OnHurt()
    {
        anim.SetTrigger("Hurt");
        lockTimer = 0.3f;
        Fx.Burst(transform.position + Vector3.up, new Color(1f, 0.2f, 0.2f), 20, 5f, 0.15f, 0.4f);
    }

    void OnDied()
    {
        isDead = true;
        moveInput = 0f;
        anim.SetTrigger("Die");
        Fx.Burst(transform.position + Vector3.up, new Color(0.9f, 0.9f, 0.9f), 40, 6f, 0.2f, 0.8f);
    }

    public bool IsDead => isDead;

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        if (groundCheck != null) Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
