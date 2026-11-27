using System;
using UnityEngine;

public class PinballBumper : MonoBehaviour
{

    [SerializeField] private string ballTag = "Ball";

    [Header("Bumper Kick")]
    [SerializeField] private float kickSpeed = 1.5f;
    [SerializeField] private bool overrideBallSpeed = true;

    [Header("Scene Gizmos")]
    [SerializeField] private Color boundsColor = new Color(0.2f, 0.9f, 1f, 0.85f);
    [SerializeField] private Color selectedBoundsColor = new Color(1f, 0.75f, 0.1f, 1f);
    [SerializeField] private float gizmoHeight = 0.03f;

    public event Action<PinballBumper, Collision> OnBumperHit;

    private Collider _col;

    private void Awake()
    {
        _col = GetComponent<Collider>();
    }

    private void OnValidate()
    {
        if (_col == null)
            _col = GetComponent<Collider>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!string.IsNullOrEmpty(ballTag) && !collision.gameObject.CompareTag(ballTag))
            return;

        if (!collision.gameObject.TryGetComponent<Rigidbody>(out var ballRb))
            return;

        Vector3 dir = collision.transform.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f)
            dir = -collision.relativeVelocity.normalized;
        else
            dir.Normalize();

        Vector3 currentVel = ballRb.linearVelocity;
        Vector3 kickedVel = dir * kickSpeed;
        kickedVel.y = currentVel.y;

        if (overrideBallSpeed)
        {
            ballRb.linearVelocity = kickedVel;
        }
        else
        {
            ballRb.AddForce(dir * (kickSpeed * ballRb.mass), ForceMode.Impulse);
        }

        OnBumperHit?.Invoke(this, collision);
    }

    private void OnDrawGizmos()
    {
        DrawBumperBounds(boundsColor, drawKickPreview: false);
    }

    private void OnDrawGizmosSelected()
    {
        DrawBumperBounds(selectedBoundsColor, drawKickPreview: true);
    }

    private void DrawBumperBounds(Color color, bool drawKickPreview)
    {
        if (_col == null)
            _col = GetComponent<Collider>();

        if (_col == null)
            return;

        Gizmos.color = color;
        Vector3 scale = transform.lossyScale;
        float horizontalScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float verticalScale = Mathf.Max(0.0001f, Mathf.Abs(scale.y));
        float scaledHeight = gizmoHeight * verticalScale;

        switch (_col)
        {
            case SphereCollider sphere:
                {
                    Vector3 center = transform.position + Vector3.Scale(sphere.center, scale);
                    float worldRadius = sphere.radius * horizontalScale;
                    DrawCircle(center, worldRadius, scaledHeight);
                    break;
                }

            case CapsuleCollider capsule:
                {
                    Vector3 center = transform.position + Vector3.Scale(capsule.center, scale);
                    float worldRadius = capsule.radius * horizontalScale;
                    DrawCircle(center, worldRadius, scaledHeight);
                    break;
                }

            case BoxCollider box:
                {
                    Gizmos.matrix = transform.localToWorldMatrix;
                    Gizmos.DrawWireCube(box.center, box.size);
                    Gizmos.matrix = Matrix4x4.identity;
                    break;
                }

            default:
                {
                    Bounds b = _col.bounds;
                    Gizmos.DrawWireCube(b.center, b.size);
                    break;
                }
        }

        if (drawKickPreview)
        {
            float previewLength = Mathf.Clamp(kickSpeed * 0.008f, 0.01f, 0.05f);
            Vector3 start = transform.position + Vector3.up * (scaledHeight * 0.5f);
            Vector3 forward = transform.forward * previewLength;
            Gizmos.DrawRay(start, forward);
        }
    }

    private static void DrawCircle(Vector3 center, float radius, float height)
    {
        const int segments = 28;
        float angleStep = (Mathf.PI * 2f) / segments;

        Vector3 prevBottom = center + new Vector3(Mathf.Cos(0f) * radius, 0f, Mathf.Sin(0f) * radius);
        Vector3 prevTop = prevBottom + Vector3.up * height;

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep;
            Vector3 nextBottom = center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            Vector3 nextTop = nextBottom + Vector3.up * height;

            Gizmos.DrawLine(prevBottom, nextBottom);
            Gizmos.DrawLine(prevTop, nextTop);

            if (i % 7 == 0)
                Gizmos.DrawLine(nextBottom, nextTop);

            prevBottom = nextBottom;
            prevTop = nextTop;
        }
    }
}
