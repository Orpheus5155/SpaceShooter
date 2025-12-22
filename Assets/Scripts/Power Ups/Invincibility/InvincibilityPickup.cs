using UnityEngine;

/// <summary>
/// Attach to the Invincibility prefab. When the Player enters its trigger,
/// activates the invincibility mode and destroys the pickup.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class InvincibilityPickup : MonoBehaviour
{
    public float durationSeconds = 25f;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerCollider(other)) return;
        ActivateAndDespawn();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsPlayerCollider(collision.collider)) return;
        ActivateAndDespawn();
    }

    private bool IsPlayerCollider(Collider2D col)
    {
        if (col == null) return false;
        // Ignore direct magnet collider so it doesn't collect this powerup
        if (col.GetComponent<SpaceShooter.MagnetAttractor>() != null) return false;
        // Direct tag check
        if (col.CompareTag("Player")) return true;

        // Child colliders: look up to parent/root
        var ship = col.GetComponentInParent<Ship>();
        if (ship != null) return true;

        var root = col.transform.root;
        if (root != null && root.gameObject.CompareTag("Player")) return true;

        return false;
    }

    private void ActivateAndDespawn()
    {
        // Pickup SFX (separate from invincibility sequence) — play 0.25s after collecting.
        var audioGO = GameObject.FindGameObjectWithTag("Audio");
        var audioMgr = audioGO != null ? audioGO.GetComponent<AudioManager>() : null;
        if (audioMgr != null && audioMgr.invincibilityPickup != null)
        {
            audioMgr.PlaySFXDelayed(audioMgr.invincibilityPickup, 0.25f);
        }

        if (InvincibilityManager.Instance != null)
        {
            // Only first pickup per wave should take effect
            if (!InvincibilityManager.Instance.IsInvincible && !InvincibilityManager.Instance.CollectedThisWave)
            {
                InvincibilityManager.Instance.ActivateInvincibility(durationSeconds);
            }
        }
        Destroy(gameObject);
    }
}
