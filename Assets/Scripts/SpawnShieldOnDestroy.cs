using UnityEngine;

namespace SpaceShooter
{
    public class SpawnShieldOnDestroy : MonoBehaviour
    {
        [Tooltip("Prefab to spawn when this object is destroyed.")]
        public GameObject shieldPowerupPrefab;

        [Range(0f, 1f)]
        [Tooltip("Chance to spawn the shield powerup (0-1). 0.25 = 25%.")]
        public float spawnChance = 0.25f;

        [Tooltip("Optional random offset radius from the destruction point.")]
        public float spawnRadius = 0.0f;

        [Tooltip("Optional rotation for spawned powerup.")]
        public Vector3 spawnEuler = Vector3.zero;

        private bool _spawned;

        private void OnDestroy()
        {
            // Avoid spawning due to prefab unloading in editor
            if (!Application.isPlaying) return;
            if (_spawned) return;
            _spawned = true;

            if (shieldPowerupPrefab == null) return;
            if (Random.value > spawnChance) return;

            var pos = transform.position + (spawnRadius > 0 ? (Vector3)Random.insideUnitCircle * spawnRadius : Vector3.zero);
            var rot = Quaternion.Euler(spawnEuler);
            var go = Instantiate(shieldPowerupPrefab, pos, rot);

            // Ensure pickup component exists
            if (go.GetComponent<ShieldPickup>() == null)
            {
                go.AddComponent<ShieldPickup>();
            }
        }
    }
}
