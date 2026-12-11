using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    // Allows the same script to be used for health packs and energy cells.
    public enum PickupType
    {
        HealthPack,
        MissionItem
    }

    [Header("Pickup Settings")]
    public PickupType ItemType = PickupType.HealthPack;

    public int HealthRestore = 2;

    public GameBehavior GameManager;

    private bool _collected = false;

    void Start()
    {
        GameManager = GameObject.Find("Game_Manager")
            .GetComponent<GameBehavior>();
    }

    // Supports pickups using either physical colliders or trigger colliders.
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            CollectItem();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            CollectItem();
        }
    }

    void CollectItem()
    {
        // Prevent duplicate collections and only allow pickups
        // during active gameplay.
        if (_collected ||
            GameManager.CurrentState !=
            GameBehavior.GameState.Playing)
            return;

        // Determine the pickup's behaviour based on its assigned type.
        switch (ItemType)
        {
            case PickupType.HealthPack:

                // Leave health packs available if the player
                // already has full health.
                if (GameManager.HP >= GameManager.MaxHP)
                    return;

                _collected = true;

                GameManager.HP += HealthRestore;

                Debug.Log("Health pack collected!");

                break;

            case PickupType.MissionItem:

                _collected = true;

                // Update the mission item count through the Game Manager,
                // which also handles scoring and mission completion.
                GameManager.Items += 1;

                Debug.Log("Energy cell collected!");

                break;
        }

        Destroy(gameObject);
    }
}