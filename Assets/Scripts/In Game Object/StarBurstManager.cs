using System.Collections.Generic;
using UnityEngine;

public class StarBurstManager : MonoBehaviour
{
    public static StarBurstManager Instance { get; private set; }

    [Header("Burst Settings")]
    [Tooltip("Collectible star prefab to spawn on damage.")]
    public GameObject burstStarPrefab; // Should have Collectible + collider

    [Tooltip("Scatter radius around the player where stars appear.")]
    public float scatterRadius = 0.75f;

    [Tooltip("If true, spawn stars in a ring around the player (evenly spaced).")]
    public bool spawnInRing = true;

    [Tooltip("Leftward move speed range for burst stars.")]
    public Vector2 leftMoveSpeedRange = new Vector2(3f, 7f);

    [Tooltip("Optional random vertical drift applied at spawn.")]
    public Vector2 verticalOffsetRange = new Vector2(-0.5f, 0.5f);

    [Header("Radial Drift (outward)")]
    [Tooltip("Outward radial speed range applied at spawn (in addition to left drift).")]
    public Vector2 outwardSpeedRange = new Vector2(2f, 6f);
    [Tooltip("How quickly the outward speed decays to 0 (units per second).")]
    public float outwardDecayRate = 6f;
    [Tooltip("How long to maintain outward drift before disabling the helper.")]
    public float outwardDuration = 0.6f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void BurstFromPlayer(Transform player)
    {
        if (player == null) return;
        if (StarCounter.Instance == null) return;
        int count = StarCounter.Instance.GetStars();
        if (count <= 0) return;

        // Always clear the player's rings immediately.
        // Only scatter half of what the player previously had.
        StarCounter.Instance.ResetStars();

        int burstCount = count / 2;
        if (burstCount <= 0) return;

        SpawnBurst(burstCount, player.position);
    }

    public void SpawnBurst(int count, Vector3 origin)
    {
        GameObject sourcePrefab = burstStarPrefab;
        if (sourcePrefab == null)
        {
            Debug.LogWarning("[StarBurstManager] burstStarPrefab not assigned. Please set a collectible star prefab.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Vector3 pos;
            if (spawnInRing && count > 1)
            {
                float angle = (Mathf.PI * 2f) * (i / (float)count);
                float jitter = Random.Range(-scatterRadius * 0.15f, scatterRadius * 0.15f);
                float r = Mathf.Max(0.05f, scatterRadius + jitter);
                pos = origin + new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, 0f);
            }
            else
            {
                Vector2 rand = Random.insideUnitCircle * scatterRadius;
                float yOffset = Random.Range(verticalOffsetRange.x, verticalOffsetRange.y);
                pos = origin + new Vector3(rand.x, rand.y + yOffset, 0f);
            }
            var go = Instantiate(sourcePrefab, pos, Quaternion.identity);

            // Ensure leftward drift
            var mrl = go.GetComponent<MoveRightLeft>();
            if (mrl == null)
            {
                mrl = go.AddComponent<MoveRightLeft>();
            }
            mrl.moveSpeed = Random.Range(leftMoveSpeedRange.x, leftMoveSpeedRange.y);

            // Add outward (radial) drift component so the star moves away from the player as well
            var drift = go.GetComponent<StarBurstDrift>();
            if (drift == null)
            {
                drift = go.AddComponent<StarBurstDrift>();
            }
            Vector2 dir = (pos - origin).normalized;
            float oSpeed = Random.Range(outwardSpeedRange.x, outwardSpeedRange.y);
            drift.Initialize(dir, oSpeed, outwardDecayRate, outwardDuration);

            // Ensure it's collectible
            var col = go.GetComponent<Collectible>();
            if (col == null)
            {
                col = go.AddComponent<Collectible>();
            }
            // Favor immediate collection when near player via magnet; default Collectible behavior will handle pickup
        }
    }

    // Scene-fallback removed: always use the assigned burstStarPrefab
}
