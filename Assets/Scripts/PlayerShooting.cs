using UnityEngine;

/// <summary>
/// Стрельба игрока: ПРОБЕЛ — выстрел в направлении курсора.
/// Снаряды берутся из Object Pool (без Instantiate в рантайме).
/// </summary>
public class PlayerShooting : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private PlayerStats stats;
    [SerializeField] private Transform gun;
    [SerializeField] private Transform firePoint;
    [SerializeField] private ObjectPool projectilePool;   // вместо prefab

    [SerializeField] private float fireRate = 0.25f;

    private Camera cam;
    private float nextFireTime;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (cam == null || stats == null) return;

        // Прицеливание: пушка поворачивается к курсору
        Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 toMouse = mouseWorld - (Vector2)transform.position;
        float angle = Mathf.Atan2(toMouse.y, toMouse.x) * Mathf.Rad2Deg;
        if (gun != null) gun.rotation = Quaternion.Euler(0, 0, angle);

        if (!Input.GetKey(KeyCode.Space)) return;
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;
        Fire(toMouse.normalized);
    }

    private void Fire(Vector2 direction)
    {
        var proj = projectilePool.Get();
        proj.transform.position = firePoint.position;
        proj.transform.rotation = Quaternion.identity;

        var p = proj.GetComponent<Projectile>();
        p.Pool = projectilePool;
        p.Init(direction, stats.ProjectileSpeed);

        DebugLogger.Log("[PlayerShooting] Выстрел!");
    }
}