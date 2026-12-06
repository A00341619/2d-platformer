using System.Collections;
using UnityEngine;

public class Enemy_Manager : MonoBehaviour
{
    
    private Animator animator;
    private Item_Life itemLife;
    private bool deathTriggered = false;
    public int destroyTimer = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        itemLife = gameObject.GetComponent<Item_Life>();
    }

    

    // Update is called once per frame
    void Update()
    {
        // Kill the Game Object if the Enemy dies
        if (itemLife.health <=0 || deathTriggered == true)
        {
            // Trigger the Death Animation
            animator.SetBool("Death", true);
            
            // Prevent the code running again in Update
            deathTriggered = true;

            // Start the Timer to DESTROY the Game Object
            StartCoroutine(DestroyGameObject(destroyTimer));
        }
         // Create a Timer using the Coroutine - Suspended Execution
    }
    IEnumerator DestroyGameObject(int delayTime)
        {
            // Wait before running the next line of code
            yield return new WaitForSeconds(delayTime);

            // Destroy the Game Obbject we're attached
            Destroy(gameObject);
        }
}
