using UnityEngine;

/// Adds a temporary outward drift to a burst star, so it expands away from the origin
/// while other movement (like MoveRightLeft) continues.
public class StarBurstDrift : MonoBehaviour
{
    private Vector2 _direction = Vector2.right;
    private float _speed = 0f;
    private float _decayRate = 4f;
    private float _duration = 0.5f;
    private float _elapsed = 0f;
    private bool _initialized = false;

    public void Initialize(Vector2 direction, float initialSpeed, float decayRate, float duration)
    {
        _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
        _speed = Mathf.Max(0f, initialSpeed);
        _decayRate = Mathf.Max(0f, decayRate);
        _duration = Mathf.Max(0f, duration);
        _elapsed = 0f;
        _initialized = true;
    }

    private void FixedUpdate()
    {
        if (!_initialized) return;

        // Move outward
        var pos = transform.position;
        pos += (Vector3)(_direction * _speed * Time.fixedDeltaTime);
        transform.position = pos;

        // Decay speed towards 0
        _speed = Mathf.Max(0f, _speed - _decayRate * Time.fixedDeltaTime);

        // Track duration and self-disable
        _elapsed += Time.fixedDeltaTime;
        if (_elapsed >= _duration)
        {
            // Remove component after finished to keep things light
            Destroy(this);
        }
    }
}
