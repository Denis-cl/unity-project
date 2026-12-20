using UnityEngine;

/// <summary>
/// Пуля врага. Летит по прямой, наносит урон ТОЛЬКО игроку.
/// Возвращается в Object Pool по таймеру или при попадании.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 4f;

    public ObjectPool Pool { get; set; }

    private Vector2 direction;
    private float speed;
    private int damage;
    private float life;

    public void Init(Vector2 dir, float spd, int dmg)
    {
        direction = dir;
        speed = spd;
        damage = dmg;
        life = lifeTime;
    }

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        life -= Time.deltaTime;
        if (life <= 0f) Despawn();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(damage);

        DebugLogger.Log("[EnemyBullet] Пуля попала в игрока!");
        Despawn();
    }

    private void Despawn()
    {
        if (Pool != null) Pool.Return(gameObject);
        else Destroy(gameObject);
    }
}