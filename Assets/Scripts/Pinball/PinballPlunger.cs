using UnityEngine;

public class PinballPlunger : MonoBehaviour
{
    [Header("Launch Axis & Travel")]
    [SerializeField] private Vector3 launchAxis = Vector3.forward;
    [SerializeField] private float maxPullDistance = 0.06f;
    [SerializeField] private float forwardOvershoot = 0.015f;

    [Header("Timing & Speed")]
    [SerializeField] private float pullSpeed = 0.25f;
    [SerializeField] private float launchSpeed = 6.0f;
    [SerializeField] private float returnSpeed = 0.35f;

    private Rigidbody _rb;
    private Vector3 _restPos;
    private Vector3 _axisDir;
    private float _currentTravel; // negative = pulled back, positive = pushed forward
    private bool _isCharging;
    private bool _isLaunching;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        _axisDir = launchAxis.sqrMagnitude > 0.0001f ? launchAxis.normalized : Vector3.forward;
        _restPos = transform.position;
    }

    public void Charging(bool isCharging)
    {
        if (isCharging)
        {
            _isCharging = true;
            _isLaunching = false;
        }
        else
        {
            _isCharging = false;
            _isLaunching = true;
        }
    }


    private void FixedUpdate()
    {
        if (_isCharging)
        {
            float targetPull = -Mathf.Abs(maxPullDistance);
            _currentTravel = Mathf.MoveTowards(_currentTravel, targetPull, pullSpeed * Time.fixedDeltaTime);
        }
        else if (_isLaunching)
        {
            float targetForward = Mathf.Abs(forwardOvershoot);
            _currentTravel = Mathf.MoveTowards(_currentTravel, targetForward, launchSpeed * Time.fixedDeltaTime);

            if (Mathf.Approximately(_currentTravel, targetForward))
            {
                _isLaunching = false;
            }
        }
        else
        {
            _currentTravel = Mathf.MoveTowards(_currentTravel, 0f, returnSpeed * Time.fixedDeltaTime);
        }

        Vector3 targetPos = _restPos + _axisDir * _currentTravel;
        _rb.MovePosition(targetPos);
    }
}
