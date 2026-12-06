using UnityEngine;
using System.Collections;

public class PlayerAttackRadius : MonoBehaviour
{
    public int attackDamage = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Mobs")
        {
            // Get hit items health
            Item_Life itemLife = collision.gameObject.GetComponent<Item_Life>();

            // Register a hit on the other item
            itemLife.Hit(attackDamage);
        }
    }
}
