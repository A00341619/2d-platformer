using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageBoxManager : MonoBehaviour
{
    public GameObject target;
    private bool targetDetected = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (targetDetected)
        {
            StartCoroutine(takeDamage(1)); 
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Player Radius Detection
        if (collision.name.Equals(target.name))
        {

            //Debug.Log("Exit: " + collision.name);
            targetDetected = true;

        }
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        // Player Radius Detection
        if (collision.name.Equals(target.name))
        {

            //Debug.Log("Exit: " + collision.name);
            targetDetected = false;

        }
    }

IEnumerator takeDamage(float timer)
    {

        // Get a reference to the player life
        Item_Life itemLife = target.GetComponent<Item_Life>();
        // Call the HIT and remove 5 HP
        itemLife.Hit(1);
        yield return new WaitForSeconds(timer);
    }
}