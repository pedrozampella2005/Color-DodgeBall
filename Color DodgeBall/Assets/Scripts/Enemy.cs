using UnityEngine;

public enum EnemyColor { Blue, Orange, Red }

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private EnemyColor color;

    private static readonly string[] BallTags = { "Blue", "Orange", "Red" };
    private Rigidbody2D body;
    private Transform targetPoint;
    private TimerManager timerManager;
    public bool IsResolved { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (timerManager == null) timerManager = FindAnyObjectByType<TimerManager>();
    }

    public void SetTarget(Transform target) => targetPoint = target;
    public void SetTimer(TimerManager timer) => timerManager = timer;

    private void FixedUpdate()
    {
        if (IsResolved || targetPoint == null)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 delta = (Vector2)targetPoint.position - body.position;
        body.linearVelocity = Vector2.ClampMagnitude(delta / Time.fixedDeltaTime, speed);
    }

    public bool TryHit(Ball ball)
    {
        if (IsResolved || !ball.CompareTag(BallTags[(int)color])) return false;
        IsResolved = true;
        if (timerManager != null) timerManager.RegisterKill();
        Destroy(gameObject);
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsResolved || !other.CompareTag("DeadPoint")) return;
        IsResolved = true;
        Destroy(gameObject);
    }
}
