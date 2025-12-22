using UnityEngine;

public class WarningIcon : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private float blinkSpeed = 8f; // tốc độ nhấp nháy

    private Transform missile;  // tên lửa gắn kèm
    private float stopX;        // khi missile.x <= stopX thì tắt icon
    private Color _color;

    void Awake()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null) _color = sr.color;
    }

    void Update()
    {
        // nhấp nháy
        if (sr != null)
        {
            float a = 0.5f + 0.5f * Mathf.Sin(Time.time * blinkSpeed);
            _color.a = a;
            sr.color = _color;
        }

        // nếu có missile thì theo dõi để tắt icon
        if (missile == null) return;

        if (missile.position.x <= stopX)
        {
            Destroy(gameObject);
        }
    }

    public void AttachToMissile(Transform missileTransform, float screenXToHide)
    {
        missile = missileTransform;
        stopX = screenXToHide;
    }
}
