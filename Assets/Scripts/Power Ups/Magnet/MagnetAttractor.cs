using UnityEngine;

// Magnet attractor: nudges Collectible items to move toward a target (usually the Player).
namespace SpaceShooter
{
    public class MagnetAttractor : MonoBehaviour 
    {
        [Tooltip("Target transform to pull collectibles toward. Defaults to parent or self.")]
        public Transform target;

        [Tooltip("Speed at which collectibles are guided toward the target.")]
        public float pullSpeed = 5f;

        void Awake()
        {
            if (target == null)
            {
                target = transform.parent != null ? transform.parent : transform;
            }
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision == null) return;
            if (collision.gameObject.TryGetComponent<Collectible>(out var collectible))
            {
                collectible.SetTarget(target.position);
            }
        }
    }
}
