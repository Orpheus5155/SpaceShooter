using UnityEngine;

/// Attach this to the Ship's child collider object (e.g., ShipCollider)
/// to forward trigger events to the parent Ship component.
public class ShipColliderForwarder : MonoBehaviour
{
    private Ship _ship;

    void Awake()
    {
        _ship = GetComponentInParent<Ship>();
        if (_ship == null)
        {
            Debug.LogWarning("ShipColliderForwarder: No Ship found in parent hierarchy.");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_ship == null) return;
        // Forward the event by invoking a public method on Ship
        _ship.HandleChildTriggerEnter(other);
    }
}
