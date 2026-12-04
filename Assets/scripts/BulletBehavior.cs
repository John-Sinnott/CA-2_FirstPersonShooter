using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public float OnscreenDelay = 3f;
    public float ImpactForce = 5f;
    public int Damage = 1;

    private bool _hasHit;

    void Start()
    {
        Destroy(gameObject, OnscreenDelay);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (_hasHit)
            return;

        _hasHit = true;

        // Find the enemy and apply damage.
        EnemyBehavior enemy =
            collision.gameObject.GetComponentInParent<EnemyBehavior>();

        if (enemy != null)
        {
            enemy.TakeDamage(Damage);
            enemy.ApplyKnockback(transform.forward);
        }

        // Apply physical force to movable objects.
        Rigidbody hitRB = collision.rigidbody;

        if (hitRB != null && !hitRB.isKinematic)
        {
            hitRB.AddForceAtPosition(
                transform.forward * ImpactForce,
                collision.GetContact(0).point,
                ForceMode.Impulse
            );
        }

        // Destroy the bullet after impact.
        Destroy(gameObject);
    }
}