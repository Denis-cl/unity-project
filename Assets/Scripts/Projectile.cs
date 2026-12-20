using UnityEngine;

/// <summary>
/// Снаряд пушки игрока. Летит по прямой, наносит урон врагу (EnemyHealth),
/// возвращается в Object Pool по истечении lifeTime или при попадании.
/// Фолбэк: если пул не назначен — обычный Destroy.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifeTime = 3f;

    /// <summary>Назначается стреляющим после Get() — куда возвращаться.</summary>
    public ObjectPool Pool { get; set; }

    private Vector2 direction;
    private float speed;
    private float life;

    public void Init(Vector2 dir, float spd)
    {
        direction = dir;
        speed = spd;
        life = lifeTime;   // таймер сбрасывается при каждом переиспользовании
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
        if (other.CompareTag("Player")) return;   // в себя не стреляем

        var enemyHealth = other.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
            DebugLogger.Log("[Projectile] Попадание по врагу!");
        }

        Despawn();   // вместо Destroy — возврат в пул
    }

    private void Despawn()
    {
        if (Pool != null) Pool.Return(gameObject);
        else Destroy(gameObject);
    }
}