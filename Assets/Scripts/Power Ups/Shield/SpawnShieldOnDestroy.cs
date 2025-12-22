using UnityEngine;

namespace SpaceShooter
{
    public class SpawnShieldOnDestroy : MonoBehaviour
    {
        private static bool s_IsQuitting = false;
        [Tooltip("Shield powerup prefab to spawn when this object is destroyed.")]
        public GameObject shieldPowerupPrefab;

        [Tooltip("Magnet powerup prefab to spawn when this object is destroyed.")]
        public GameObject magnetPowerupPrefab;

        [Tooltip("Invincibility powerup prefab to spawn when this object is destroyed.")]
        public GameObject invincibilityPowerupPrefab;


        [Range(0f, 1f)]
        [Tooltip("Chance to spawn the shield powerup (0-1). 0.25 = 25%.")]
        public float spawnChance = 0.25f;

        [Tooltip("Optional random offset radius from the destruction point.")]
        public float spawnRadius = 0.0f;

        [Tooltip("Optional rotation for spawned powerup.")]
        public Vector3 spawnEuler = Vector3.zero;

        [Tooltip("If true, logs spawn decisions to the Console.")]
        public bool debugLogs = false;

        // ForceSpawn removed: always uses random chance gate only.

        private bool _spawned;

        private void OnApplicationQuit()
        {
            s_IsQuitting = true;
        }

        private void OnDestroy()
        {
            // Avoid spawning due to prefab unloading in editor
            if (!Application.isPlaying) return;
            // Skip when quitting the application or unloading the scene
            if (s_IsQuitting) return;
            var scn = gameObject.scene;
            if (!scn.IsValid() || !scn.isLoaded) return;
            if (_spawned) return;
            _spawned = true;

            // Block powerup spawns while invincibility is active
            if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
            {
                if (debugLogs) Debug.Log("[SpawnShieldOnDestroy] Invincibility active - skipping powerup spawn.");
                return;
            }

            // Only attempt a spawn if chance passes
            if (Random.value > spawnChance) return;

            // Decide which powerup to spawn with weights:
            // Shield 40%, Magnet 40%, Invincibility 20% (if assigned).
            bool hasShield = shieldPowerupPrefab != null;
            bool hasMagnet = magnetPowerupPrefab != null;
            bool hasInv = invincibilityPowerupPrefab != null;

            // If invincibility already collected this wave, do not offer it
            if (hasInv && InvincibilityManager.Instance != null && InvincibilityManager.Instance.CollectedThisWave)
            {
                hasInv = false;
            }

            if (!hasShield && !hasMagnet && !hasInv)
            {
                if (debugLogs) Debug.Log("[SpawnShieldOnDestroy] No powerup prefabs assigned. No spawn.");
                return;
            }
            // Weighted choice only among available ones
            GameObject prefab = null;
            float r = Random.value;
            if (hasShield && hasMagnet && hasInv)
            {
                // 0.0-0.4 Shield, 0.4-0.8 Magnet, 0.8-1.0 Invincibility
                if (r < 0.4f) prefab = shieldPowerupPrefab;
                else if (r < 0.8f) prefab = magnetPowerupPrefab;
                else prefab = invincibilityPowerupPrefab;
            }
            else if (hasShield && hasMagnet && !hasInv)
            {
                // Split 50/50 when invincibility not available
                prefab = (r < 0.5f) ? shieldPowerupPrefab : magnetPowerupPrefab;
            }
            else if (hasShield && !hasMagnet && hasInv)
            {
                // Normalize weights: Shield ~67%, Inv ~33%
                prefab = (r < 0.6667f) ? shieldPowerupPrefab : invincibilityPowerupPrefab;
            }
            else if (!hasShield && hasMagnet && hasInv)
            {
                // Normalize weights: Magnet ~67%, Inv ~33%
                prefab = (r < 0.6667f) ? magnetPowerupPrefab : invincibilityPowerupPrefab;
            }
            else
            {
                // Only one available
                prefab = hasShield ? shieldPowerupPrefab : hasMagnet ? magnetPowerupPrefab : invincibilityPowerupPrefab;
            }

            var pos = transform.position + (spawnRadius > 0 ? (Vector3)Random.insideUnitCircle * spawnRadius : Vector3.zero);
            var rot = Quaternion.Euler(spawnEuler);
            var go = Instantiate(prefab, pos, rot);
            if (debugLogs)
            {
                Debug.Log($"[SpawnShieldOnDestroy] Spawned powerup '{prefab?.name ?? "<null>"}' at {pos}");
            }

            // Ensure the spawned powerup has a 2D trigger collider for pickup
            var col = go.GetComponent<Collider2D>();
            if (col == null)
            {
                col = go.AddComponent<CircleCollider2D>();
                ((CircleCollider2D)col).radius = 0.5f;
            }
            col.isTrigger = true;

            // Attach correct pickup script
            // Attach appropriate pickup script if not already present
            if (prefab == shieldPowerupPrefab)
            {
                var wrongMagnet = go.GetComponent<EnableMagnetPickup>();
                if (wrongMagnet != null) Destroy(wrongMagnet);
                var wrongInv = go.GetComponent<InvincibilityPickup>();
                if (wrongInv != null) Destroy(wrongInv);
                if (go.GetComponent<ShieldPickup>() == null)
                {
                    if (debugLogs) Debug.Log("[SpawnShieldOnDestroy] Adding ShieldPickup to spawned object.");
                    go.AddComponent<ShieldPickup>();
                }
            }
            else if (prefab == magnetPowerupPrefab)
            {
                var wrongShield = go.GetComponent<ShieldPickup>();
                if (wrongShield != null) Destroy(wrongShield);
                var wrongInv = go.GetComponent<InvincibilityPickup>();
                if (wrongInv != null) Destroy(wrongInv);
                if (go.GetComponent<EnableMagnetPickup>() == null)
                {
                    if (debugLogs) Debug.Log("[SpawnShieldOnDestroy] Adding EnableMagnetPickup to spawned object.");
                    go.AddComponent<EnableMagnetPickup>();
                }
            }
            else if (prefab == invincibilityPowerupPrefab)
            {
                var wrongShield = go.GetComponent<ShieldPickup>();
                if (wrongShield != null) Destroy(wrongShield);
                var wrongMagnet = go.GetComponent<EnableMagnetPickup>();
                if (wrongMagnet != null) Destroy(wrongMagnet);
                if (go.GetComponent<InvincibilityPickup>() == null)
                {
                    if (debugLogs) Debug.Log("[SpawnShieldOnDestroy] Adding InvincibilityPickup to spawned object.");
                    go.AddComponent<InvincibilityPickup>();
                }
            }
        }
    }
}
