using UnityEngine;
using System.Collections;

public class Teleport2 : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform teleportTarget;
    public GameObject thePlayer;

    public float TeleportCooldown = 1f;
    public float SpawnHeightOffset = 1.5f;

    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTeleporting || teleportTarget == null || thePlayer == null)
            return;

        // Check both the object and its root so the teleporter
        // also detects colliders attached to the player's children.
        if (other.transform.root.gameObject != thePlayer &&
            other.gameObject != thePlayer)
            return;

        StartCoroutine(TeleportPlayer());
    }

    private IEnumerator TeleportPlayer()
    {
        isTeleporting = true;

        Rigidbody rb = thePlayer.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // Reset the player's momentum so existing movement
            // is not carried through the teleporter.
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Teleport the Rigidbody above the destination
            // to prevent the player from spawning inside the ground.
            rb.position = teleportTarget.position + Vector3.up * SpawnHeightOffset;
            rb.rotation = teleportTarget.rotation;
        }
        else
        {
            // Move the player's Transform directly if no Rigidbody exists.
            thePlayer.transform.SetPositionAndRotation(
                teleportTarget.position + Vector3.up * SpawnHeightOffset,
                teleportTarget.rotation
            );
        }

        Debug.Log("Player teleported!");

        // Use a cooldown to prevent the teleporter from
        // activating repeatedly within a short period.
        yield return new WaitForSeconds(TeleportCooldown);

        isTeleporting = false;
    }
}