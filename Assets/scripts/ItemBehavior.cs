using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    public GameBehavior GameManager;
    public int HealthRestore = 2;

    private bool _collected = false;

    void Start()
    {
        GameManager = GameObject.Find("Game_Manager")
            .GetComponent<GameBehavior>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player" && !_collected)
        {
            _collected = true;

            GameManager.HP += HealthRestore;
            GameManager.Items += 1;

            Destroy(gameObject);
        }
    }
}