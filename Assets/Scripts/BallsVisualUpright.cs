using UnityEngine;

public class BallsVisualUpright : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody ballRb;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform knightVisual; // Optional: keeps Knight centered at (0,0,0)

    [Header("Snappy Speed Facing")]
    [SerializeField] private bool faceBySpeedDirection = true;
    [SerializeField] private float minMoveSpeed = 0.25f;
    [SerializeField] private float baseTurnSpeed = 28f;
    [SerializeField] private float fastTurnSpeed = 65f;
    [SerializeField] private float fastSpeedThreshold = 8f;
    [SerializeField] private bool snapOnFastShots = true;
    [SerializeField] private float modelYawOffset = 0f;

    [Header("Run Animation Sync")]
    [SerializeField] private float runThreshold = 0.25f;
    [SerializeField] private float maxBallSpeed = 14f;
    [SerializeField] private float minAnimSpeed = 0.85f;
    [SerializeField] private float maxAnimSpeed = 2.4f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int RunSpeedMultiplierHash = Animator.StringToHash("RunSpeedMultiplier");

    private float currentYaw;
    private bool initialized;

    private void Start()
    {
        currentYaw = transform.eulerAngles.y;
        initialized = true;
    }

    private void LateUpdate()
    {
        if (ballRb == null) return;
        if (!initialized) Start();

        // Keep Knight locked at local zero if assigned
        if (knightVisual != null)
        {
            knightVisual.localPosition = Vector3.zero;
        }

        // Horizontal (XZ) velocity directly from physics
        Vector3 flatVel = new Vector3(ballRb.linearVelocity.x, 0f, ballRb.linearVelocity.z);
        float speed = flatVel.magnitude;

        // 1. Face direct movement direction, scaling turn speed up with ball speed
        if (faceBySpeedDirection && speed >= minMoveSpeed)
        {
            float targetYaw = Mathf.Atan2(flatVel.x, flatVel.z) * Mathf.Rad2Deg + modelYawOffset;

            if (snapOnFastShots && speed >= fastSpeedThreshold)
            {
                currentYaw = targetYaw;
            }
            else
            {
                float speedT = Mathf.Clamp01(speed / Mathf.Max(0.01f, fastSpeedThreshold));
                float turnRate = Mathf.Lerp(baseTurnSpeed, fastTurnSpeed, speedT);
                currentYaw = Mathf.MoveTowardsAngle(currentYaw, targetYaw, turnRate * Time.deltaTime * 10f);
            }
        }

        // Always stay upright in world space (pitch = 0, roll = 0)
        transform.rotation = Quaternion.Euler(0f, currentYaw, 0f);

        // 2. Sync Idle/Running state and leg cycle speed with ball speed
        if (animator != null)
        {
            float animSpeedParam = speed > runThreshold ? speed : 0f;
            animator.SetFloat(SpeedHash, animSpeedParam);

            float animRatio = Mathf.Clamp01(speed / Mathf.Max(0.01f, maxBallSpeed));
            float multiplier = Mathf.Lerp(minAnimSpeed, maxAnimSpeed, animRatio);
            animator.SetFloat(RunSpeedMultiplierHash, multiplier);
        }
    }
}

