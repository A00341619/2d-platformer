using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnailManager : MonoBehaviour
{

    // Always Target the Player 
    GameObject target;
    public string targetName;
    
    // Attack Damage
    public int attackDamage = 5;

    // Set the Speed 
    public int movementSpeed;

    // Get the Rigidbody of the GO
    public Rigidbody2D rb;

    // Calculate where the player is 
    private Vector2 calculatedDirection;

    // Calculate the Distance between the player
    private Vector2 calculatedDistance;

    // Get Components
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public int maxDistance = 6;
    public int minDistance = 2;
    public bool canAttack = true;

    // Chase Distance 


    // Start is called before the first frame update
    void Start()
    {
        // Find the Player Instance
        target = GameObject.Find(targetName);

        // Attach the components
        rb = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        calculatedDistance = target.transform.position - gameObject.transform.position;
        // If the direcction.x is less than 0
        if (calculatedDirection.x < 0) 
        {
            spriteRenderer.flipX = false; 
        }
        else
        {
            spriteRenderer.flipX = true; 
        }
    }

        private void FixedUpdate()
    {
        calculatedDistance = target.transform.position - gameObject.transform.position;
        if (Mathf.Abs(calculatedDistance.x) <= maxDistance)
        {
            Debug.Log("Snail in range and moving");
            // Calculate the Direction to Run
            calculatedDirection = (target.transform.position - gameObject.transform.position).normalized;
            // Calculate the Distance from the player
             // Set the Walking animation bool to true
            animator.SetBool("Walking", true);

            // Check the Distance is greater than min Distance
            if (Mathf.Abs(calculatedDistance.x) >= minDistance)
            {
                // Move to the Players Position
                rb.linearVelocity = new Vector2(calculatedDirection.x * movementSpeed, rb.linearVelocity.y);

            }
            // Stop moving if we're too close
            else
            {
                // Set the Walking animation bool to true
                animator.SetBool("Walking", false);
                rb.linearVelocity = new Vector2(0, 0);
            }
            if (canAttack && Mathf.Abs(calculatedDistance.x) <= 2 && Mathf.Abs(calculatedDistance.x) >= -2 && Mathf.Abs(calculatedDistance.y) <= 1 && Mathf.Abs(calculatedDistance.y) >= -1) {
                // Get a reference to the player life
                StartCoroutine(takeDamage(1)); 
            }
        }
        else {
            animator.SetBool("Walking", false);
            rb.linearVelocity = new Vector2(0, 0);
        }
}

IEnumerator takeDamage(float timer)
        {
            canAttack = false;

            // Get a reference to the player life
            Item_Life itemLife = target.GetComponent<Item_Life>();
            // Call the HIT and remove 5 HP
            Debug.Log("Snail hit");
            itemLife.Hit(5);
            yield return new WaitForSeconds(timer);
            canAttack = true;
        }
    }
