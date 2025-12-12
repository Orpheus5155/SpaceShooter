using UnityEngine;


public class CircularMover : MonoBehaviour
{
    [Header("Circle Settings")]
    [Tooltip("Center point of the circular path. If empty, uses initial position as center.")]
    public Transform center;

    [Tooltip("Radius of the circle.")]
    public float radius = 1.5f;

    [Tooltip("Angular speed in radians per second. Positive = counterclockwise, negative = clockwise.")]
    public float angularSpeed = 2.0f;

    [Tooltip("Initial angle offset in radians.")]
    public float initialAngle = 0f;

    [Header("Drift Settings")]
    [Tooltip("Constant leftward drift speed in units per second.")]
    public float leftDriftSpeed = 1.0f;

    private Vector3 _centerPos;
    private float _theta;

        void OnEnable()
    {
        _centerPos = center != null ? center.position : transform.position;
        _theta = initialAngle;
    }

        private void FixedUpdate()
    {
        // Use fixedDeltaTime in FixedUpdate for consistent motion
        _theta += angularSpeed * Time.fixedDeltaTime;
            // Leftward drift moves the circle center to the left over time
            _centerPos += Vector3.left * leftDriftSpeed * Time.fixedDeltaTime;
        var offset = new Vector3(Mathf.Cos(_theta), Mathf.Sin(_theta), 0f) * radius;
        transform.position = _centerPos + offset;

        // Despawn if out of bounds based on current position
        var pos = transform.position;
        if (pos.x < -1f || pos.y < -1f || pos.y > 11f)
        {
            Destroy(gameObject);
        }
    }
}

