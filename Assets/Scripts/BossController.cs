using UnityEngine;

public class BossController : MonoBehaviour
{
    public Transform player;
    public Transform shootPoint;
    public GameObject projectilePrefab;
    public float firstAttackDelay = 2f;
    public float attackInterval = 2.5f;     // birkac saniyede bir mermi
    public int projectileDamage = 15;

    Animator anim;
    Health health;
    Health playerHealth;
    float timer;
    bool dead;

    void Start()
    {
        anim = GetComponent<Animator>();
        health = GetComponent<Health>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<Health>();
        timer = firstAttackDelay;
        health.OnHurt += () =>
        {
            // Spam vurusta boss kilitlenmesin: hurt animasyonu araliklarla, saldiri sirasinda hic oynamaz
            bool attacking = anim.GetCurrentAnimatorStateInfo(0).IsName("Boss_Attack") || anim.GetBool("Attack");
            if (attacking || Time.time - lastHurtAnim < 1.2f) return;
            lastHurtAnim = Time.time;
            anim.SetTrigger("Hurt");
        };
        health.OnDied += OnDied;
    }

    void Update()
    {
        if (dead || playerHealth.IsDead) return;

        // oyuncuya don
        Vector3 s = transform.localScale;
        s.x = (player.position.x < transform.position.x ? -1f : 1f) * Mathf.Abs(s.x);
        transform.localScale = s;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            anim.SetTrigger("Attack");
            timer = attackInterval;
        }
    }

    // Boss_Attack animasyonundaki "ShootProjectile" eventi bu fonksiyonu cagirir.
    float lastShot = -10f;
    float lastHurtAnim = -10f;
    public void ShootProjectile()
    {
        if (dead || playerHealth.IsDead) return;
        if (Time.time - lastShot < 1f) return;   // ayni saldiridan cift mermi cikmasin
        lastShot = Time.time;
        Vector2 origin = shootPoint.position;
        // hedef: oyuncunun x'i, yerden 1 birim yukseklik (oyuncu havadaysa mermi altindan gecer -> ziplayarak kacilabilir)
        Vector2 target = new Vector2(player.position.x, transform.position.y + 1f);
        Vector2 dir = (target - origin).normalized;

        var go = Instantiate(projectilePrefab, origin, Quaternion.identity);
        go.GetComponent<Projectile>().Launch(dir, projectileDamage);
        Fx.Burst(origin, new Color(0.8f, 0.3f, 1f), 25, 4f, 0.2f, 0.4f);   // boss saldiri parcacigi
    }

    void OnDied()
    {
        dead = true;
        anim.SetTrigger("Die");
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        Fx.Burst(transform.position + Vector3.up * 2f, new Color(0.8f, 0.3f, 1f), 60, 7f, 0.25f, 1f);
    }
}
