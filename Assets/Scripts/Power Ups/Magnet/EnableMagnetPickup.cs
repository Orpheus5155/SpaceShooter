using System.Collections;
using UnityEngine;
using SpaceShooter;

/// Place this on the Magnet power-up prefab (with a 2D trigger collider).
/// When the player collects it, enables the Ship's child object named "Magnet"
/// (or a specified Transform) and optionally disables it after a duration.
[RequireComponent(typeof(Collider2D))]
public class EnableMagnetPickup : MonoBehaviour
{
    [Tooltip("Tag used to identify the player root or its child collider.")]
    public string playerTag = "Player";

    [Tooltip("If set, this specific child Transform will be enabled as Magnet. If null, searches by name.")]
    public Transform magnetChild;

    [Tooltip("Name of the child to enable when magnetChild is not assigned.")]
    public string magnetChildName = "Magnet";

    [Tooltip("If > 0, magnet will auto-disable after this many seconds.")]
    public float duration = 10f;

    [Tooltip("Optional visual/sfx prefab to spawn on pickup.")]
    public GameObject pickupEffect;

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;
        if (!string.IsNullOrEmpty(playerTag) && other.CompareTag(playerTag) == false)
        {
            // Support child collider on player: try parent tag
            var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
            if (root == null || (root.CompareTag(playerTag) == false && root.transform.root.CompareTag(playerTag) == false))
                return;
        }

        // Find Ship component on parent hierarchy to locate the Magnet child
        var ship = other.GetComponentInParent<Ship>();
        if (ship == null)
        {
            // Fallback: search by tag
            var playerGO = GameObject.FindGameObjectWithTag(playerTag);
            if (playerGO != null) ship = playerGO.GetComponent<Ship>();
        }
        if (ship == null) return;

        // Resolve magnet child
        Transform magnet = magnetChild;
        if (magnet == null)
        {
            magnet = ship.transform.Find(magnetChildName);
        }
        if (magnet == null)
        {
            Debug.LogWarning($"EnableMagnetPickup: Could not find Magnet child '{magnetChildName}' under Ship.");
            return;
        }

        // Enable magnet child
        magnet.gameObject.SetActive(true);

        var audioGO = GameObject.FindGameObjectWithTag("Audio");
        var audioMgr = audioGO != null ? audioGO.GetComponent<AudioManager>() : null;
        if (audioMgr != null && audioMgr.magnetPickup != null)
        {
            audioMgr.PlaySFX(audioMgr.magnetPickup);
        }

        // Optionally, enable MagnetAttractor if present
        var attractor = magnet.GetComponent<MagnetAttractor>();
        if (attractor != null)
        {
            // No explicit activation required for this implementation; it runs when enabled
        }

        if (pickupEffect)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        }

        if (duration > 0f)
        {
            ship.StartCoroutine(DisableAfterDelay(magnet.gameObject, duration));
        }

        Destroy(gameObject);
    }

    private IEnumerator DisableAfterDelay(GameObject go, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (go != null)
        {
            go.SetActive(false);
        }
    }
}
