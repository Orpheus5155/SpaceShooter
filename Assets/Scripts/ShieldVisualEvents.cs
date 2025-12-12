using UnityEngine;

namespace SpaceShooter
{
    // Attach this to the ShieldVisual GameObject (the one playing the animation)
    // so Animation Events have a receiver.
    [DisallowMultipleComponent]
    public class ShieldVisualEvents : MonoBehaviour
    {
        private SpriteRenderer _sr;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null)
            {
                _sr = gameObject.AddComponent<SpriteRenderer>();
            }
        }

        // Flexible single method to set sorting order via Animation Event Int parameter
        public void Anim_SetSortingOrder(int order)
        {
            if (_sr != null)
            {
                _sr.sortingOrder = order;
            }
        }

        // Backward-compatible specific methods
        public void Anim_SetSortingOrder0()
        {
            Anim_SetSortingOrder(0);
        }

        public void Anim_SetSortingOrder1()
        {
            Anim_SetSortingOrder(1);
        }
    }
}
