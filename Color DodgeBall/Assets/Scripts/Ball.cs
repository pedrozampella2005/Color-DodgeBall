using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D), typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    public string colorName;
    public float speed;
    public float culldownTime;
    [Min(0.1f)] public float lifetime = 1.5f;

    private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(12);
    private ContactFilter2D filter;
    private CircleCollider2D shape;
    private Rigidbody2D body;
    private Vector2 direction;
    private float expires;
    private bool consumed;

    private void Awake()
    {
        shape = GetComponent<CircleCollider2D>();
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        filter.useTriggers = true;
        expires = Time.time + lifetime;
    }

    public void Launch(Vector2 aim)
    {
        direction = aim.normalized;
    }

    private void FixedUpdate()
    {
        if (consumed) return;
        if (Time.fixedTime >= expires)
        {
            Consume();
            return;
        }

        // El barrido usa el radio real de la pelota en todo el tramo del paso físico.
        float step = speed * Time.fixedDeltaTime;
        int count = shape.Cast(direction, filter, hits, step);
        float nearestDistance = float.PositiveInfinity;
        Collider2D nearest = null;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (hit.distance >= nearestDistance) continue;
            if (!IsTarget(hit.collider)) continue;
            nearest = hit.collider;
            nearestDistance = hit.distance;
        }
        if (nearest != null)
        {
            ResolveContact(nearest);
            return;
        }
        body.MovePosition(body.position + direction * step);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!consumed && IsTarget(other)) ResolveContact(other);
    }

    private static bool IsTarget(Collider2D other)
    {
        if (other.TryGetComponent(out Enemy enemy)) return !enemy.IsResolved;
        return !other.isTrigger && other.CompareTag("Floor");
    }

    private void ResolveContact(Collider2D other)
    {
        Consume();
        if (other.TryGetComponent(out Enemy enemy))
        {
            if (enemy.TryHit(this)) CourtAudio.Hit();
            else CourtAudio.Miss();
        }
    }

    private void Consume()
    {
        consumed = true;
        shape.enabled = false;
        Destroy(gameObject);
    }
}
