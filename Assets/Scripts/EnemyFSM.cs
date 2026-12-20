using System.Collections;
using UnityEngine;

/// <summary>
/// Конечный автомат врага (FSM на enum + switch).
/// Состояния: Idle → Chase → Attack → Dead.
/// Вынесен в отдельный класс: поведение инкапсулировано от остальных
/// компонентов (HP в EnemyHealth, параметры в EnemyStats).
///
/// Визуал состояний: красится КОЛЬЦО (stateVisual, StateRing) — корабль
/// остаётся нетронутым; если кольцо не назначено — fallback на свой спрайт.
///
/// Защита переходов: таблица CanTransition, Dead терминальное;
/// OnValidate не даёт поставить loseRadius ≤ aggroRadius (мигание невозможно).
/// Стрельба — пули из Object Pool (без Instantiate в рантайме).
/// </summary>
[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyFSM : MonoBehaviour
{
    public enum EnemyState { Idle, Chase, Attack, Dead }

    [Header("Ссылки")]
    [SerializeField] private EnemyStats stats;
    [SerializeField] private Transform firePoint;        // Можно пустым — дуло по умолчанию = центр врага
    [SerializeField] private SpriteRenderer stateVisual; // Кольцо состояния (StateRing)
    [SerializeField] private ObjectPool bulletPool;      // ПУЛЬ врага — вместо префаба

    [Header("Детекция")]
    [SerializeField, Tooltip("Радиус, в котором враг замечает игрока (Idle → Chase)")]
    private float aggroRadius = 8f;
    [SerializeField, Tooltip("Радиус потери игрока (Chase/Attack → Idle)")]
    private float loseRadius = 12f;
    [SerializeField, Tooltip("Длительность покоя (случайно от X до Y сек)")]
    private Vector2 idleDuration = new Vector2(2f, 5f);

    private EnemyState currentState;
    private float stateTimer;
    private float idleUntil;
    private float nextShotTime;
    private Transform player;

    private Vector2 FirePos => firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;

    // ---------- Жизненный цикл ----------

    private void Awake()
    {
        if (stateVisual == null) stateVisual = GetComponent<SpriteRenderer>();

        var health = GetComponent<EnemyHealth>();
        if (health != null) health.OnDied += HandleDied;
    }

    private void OnDestroy()
    {
        var health = GetComponent<EnemyHealth>();
        if (health != null) health.OnDied -= HandleDied;
    }

    private void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        OnStateEnter(EnemyState.Idle);
    }

    // ---------- Главный цикл ----------

    private void Update()
    {
        stateTimer += Time.deltaTime;
        if (player == null || stats == null) return;
        if (currentState == EnemyState.Dead) return;

        float dist = Vector2.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.Idle:
                if (dist <= aggroRadius)
                    ChangeState(EnemyState.Chase);
                break;

            case EnemyState.Chase:
                if (dist > loseRadius) { ChangeState(EnemyState.Idle); break; }
                if (dist <= stats.StopDistance) { ChangeState(EnemyState.Attack); break; }
                transform.position = Vector2.MoveTowards(
                    transform.position, player.position,
                    stats.MoveSpeed * Time.deltaTime);
                break;

            case EnemyState.Attack:
                if (dist > loseRadius) { ChangeState(EnemyState.Idle); break; }
                if (dist > stats.StopDistance + 0.5f) { ChangeState(EnemyState.Chase); break; }

                if (Time.time >= nextShotTime)
                {
                    nextShotTime = Time.time + stats.FireInterval;
                    Shoot();
                }
                break;
        }
    }

    // ---------- Переходы ----------

    public void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;

        if (!CanTransition(currentState, newState))
        {
            DebugLogger.LogWarning($"[EnemyFSM] ЗАПРЕЩЁННЫЙ переход: {currentState} → {newState}!");
            return;
        }

        OnStateExit(currentState);
        currentState = newState;
        stateTimer = 0f;
        OnStateEnter(newState);
    }

    private bool CanTransition(EnemyState from, EnemyState to)
    {
        switch (from)
        {
            case EnemyState.Idle:
                return to == EnemyState.Chase || to == EnemyState.Dead;
            case EnemyState.Chase:
                return to == EnemyState.Attack || to == EnemyState.Idle || to == EnemyState.Dead;
            case EnemyState.Attack:
                return to == EnemyState.Chase || to == EnemyState.Idle || to == EnemyState.Dead;
            case EnemyState.Dead:
                return false;
            default:
                return false;
        }
    }

    private void HandleDied() => ChangeState(EnemyState.Dead);

    public void SetStats(EnemyStats newStats) => stats = newStats;

    // ---------- Enter / Exit ----------

    private void OnStateEnter(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Idle:
                idleUntil = Time.time + Random.Range(idleDuration.x, idleDuration.y);
                SetColor(Color.green);
                break;
            case EnemyState.Chase:
                SetColor(Color.yellow);
                break;
            case EnemyState.Attack:
                SetColor(Color.red);
                nextShotTime = Time.time;
                break;
            case EnemyState.Dead:
                SetColor(Color.gray);
                break;
        }
        DebugLogger.Log($"[EnemyFSM] → {state} (вход)");
    }

    private void OnStateExit(EnemyState state)
    {
        DebugLogger.Log($"[EnemyFSM] {state} → (выход, прожито {stateTimer:F1}с)");
    }

    // ---------- Прочее ----------

    private void Shoot()
    {
        Vector2 dir = ((Vector2)player.position - FirePos).normalized;

        var bullet = bulletPool.Get();
        bullet.transform.position = FirePos;
        bullet.transform.rotation = Quaternion.identity;

        var b = bullet.GetComponent<EnemyBullet>();
        b.Pool = bulletPool;
        b.Init(dir, stats.BulletSpeed, stats.BulletDamage);

        DebugLogger.Log("[EnemyFSM] Враг выстрелил!");
    }

    private void SetColor(Color c)
    {
        if (stateVisual != null) stateVisual.color = c;
    }

    /// <summary>loseRadius всегда больше aggroRadius (иначе мерцание состояний).</summary>
    private void OnValidate()
    {
        if (loseRadius <= aggroRadius)
            loseRadius = aggroRadius + 2f;
    }
}