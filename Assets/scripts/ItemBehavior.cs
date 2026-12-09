using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    // Available pickup types.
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
        if (_collected ||
            GameManager.CurrentState !=
            GameBehavior.GameState.Playing)
            return;

        switch (ItemType)
        {
            case PickupType.HealthPack:

                // Leave health packs available if health is full.
                if (GameManager.HP >= GameManager.MaxHP)
                    return;

                _collected = true;

                GameManager.HP += HealthRestore;

                Debug.Log("Health pack collected!");

                break;

            case PickupType.MissionItem:

                _collected = true;

                GameManager.Items += 1;

                Debug.Log("Energy cell collected!");

                break;
        }

        Destroy(gameObject);
    }
}