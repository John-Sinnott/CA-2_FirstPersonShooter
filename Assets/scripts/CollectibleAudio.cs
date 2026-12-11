using UnityEngine;

public class CollectibleAudio : MonoBehaviour
{
    [Header("Collection Audio")]
    [SerializeField] AudioClip collectSound;

    [Range(0f, 1f)]
    [SerializeField] float volume = 1f;

    private bool _hasPlayed = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Prevent multiple collisions from playing the sound repeatedly.
        if (_hasPlayed)
            return;

        _hasPlayed = true;

        // Play the sound at the camera's position so it can be
        // heard clearly without being affected by pickup distance.
        // PlayClipAtPoint allows the sound to finish even after
        // the collectible has been destroyed.
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(
                collectSound,
                Camera.main.transform.position,
                volume
            );
        }
    }
}