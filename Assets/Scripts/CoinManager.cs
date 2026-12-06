using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Something has collided");
        // Is the player colliding with a collectable? 
        if (collision.collider.name == "Character")
        {
            PlayerInventory coins = player.GetComponent<PlayerInventory>();
            coins.coingrabbed();
            // Destory the collectable
            Destroy(gameObject);

            // Debug the new Total
            Debug.Log("Player has collided");

        }
    }
}