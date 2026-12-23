using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 6f;
    public float lifetime = 6f;

    int damage;
    bool used;
    Vector2 dir;
    static readonly Color purple = new Color(0.8f, 0.3f, 1f);

    public void Launch(Vector2 direction, int dmg)
    {
        dir = direction;
        damage = dmg;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
        Fx.Trail(transform, purple);
    }

    void Update()
    {
        transform.position += (Vector3)(dir * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        if (other.GetComponent<PlayerController>() != null)
        {
            used = true;
            other.GetComponent<Health>().TakeDamage(damage);
            Explode();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Explode();
        }
    }

    void Explode()
    {
        Fx.Burst(transform.position, purple, 30, 6f, 0.22f, 0.6f);
        Destroy(gameObject);
    }
}
