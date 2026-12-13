using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public float OnscreenDelay = 3f;
    public float ImpactForce = 5f;
    public int Damage = 1;

    [Header("Visual Effects")]
    public GameObject BulletImpact;

    private bool _hasHit;

    void Start()
    {
        // Remove bullets that miss their target to prevent
        // unused objects from building up in the scene.
        Destroy(gameObject, OnscreenDelay);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Prevent a single bullet from registering multiple hits.
        if (_hasHit)
            return;

        _hasHit = true;

        // Get the point of impact and the surface normal.
        ContactPoint contact = collision.GetContact(0);

        // Spawn the impact particles slightly outside the surface
        // to prevent the effect from clipping into the object.
        if (BulletImpact != null)
        {
            Instantiate(
                BulletImpact,
                contact.point + contact.normal * 0.01f,
                Quaternion.LookRotation(contact.normal)
            );
        }

        // Search the hit object and its parents for EnemyBehavior,
        // allowing hits on colliders attached to enemy child objects.
        EnemyBehavior enemy =
            collision.gameObject.GetComponentInParent<EnemyBehavior>();

        if (enemy != null)
        {
            enemy.TakeDamage(Damage);
            enemy.ApplyKnockback(transform.forward);
        }

        // Apply impact force to objects that respond to physics.
        Rigidbody hitRB = collision.rigidbody;

        if (hitRB != null && !hitRB.isKinematic)
        {
            // Apply an instant force at the point of impact,
            // allowing the object to move or rotate when shot.
            hitRB.AddForceAtPosition(
                transform.forward * ImpactForce,
                contact.point,
                ForceMode.Impulse
            );
        }

        Destroy(gameObject);
    }
}