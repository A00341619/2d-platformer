using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAgroZone : MonoBehaviour
{

    public GameObject target;
    public GameObject enemy;
    public float movementSpeed;

    private Rigidbody2D enemyRigidBody;
    private Vector2 calculatedDirection;

    private Vector2 calculatedDistance;
    private bool targetDetected = false;

    private bool canAttack = true;

    private Animator enemyAnimator;
    private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        enemyRigidBody = enemy.GetComponent<Rigidbody2D>();

        enemyAnimator = enemy.GetComponent<Animator>();

        spriteRenderer = enemy.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (targetDetected)
        {
            enemyAnimator.SetBool("boar_Run", true);

            if (calculatedDirection.x < 0)
            {
                spriteRenderer.flipX = false;
            }
            else { 
                spriteRenderer.flipX = true;
            }
        }
        else {
            enemyAnimator.SetBool("boar_Run", false);
        } 
        


    }

    private void FixedUpdate()
    {
        if (targetDetected)
        {
            // Calculate the Direction to Run
            calculatedDirection = (target.transform.position - enemy.transform.position).normalized;
            
            // Calculate the Distance from the player
            calculatedDistance = target.transform.position - enemy.transform.position;
            // Check the Distance is greater than 2
            if (Mathf.Abs(calculatedDistance.x) >= 1.5)
            {
                //Debug.Log(calculatedDirection + " --- " + calculatedDistance + " --- " + Mathf.Abs(calculatedDistance.x));
                
                // Move to the Players Position
                enemyRigidBody.linearVelocity = new Vector2(calculatedDirection.x * movementSpeed, enemyRigidBody.linearVelocity.y);
            }
            // Stop moving if we're too close
            else
            {
                enemyRigidBody.linearVelocity = new Vector2(0, 0);
            }

            if (canAttack && Mathf.Abs(calculatedDistance.x) <= 2 && Mathf.Abs(calculatedDistance.x) >= -2 && Mathf.Abs(calculatedDistance.y) <= 2 && Mathf.Abs(calculatedDistance.y) >= -1) {
                // Get a reference to the player life
                StartCoroutine(takeDamage(1)); 
            }
        }
        // Stop moving
        else
        {
            enemyRigidBody.linearVelocity = new Vector2(0, 0);
        }
}

IEnumerator takeDamage(float timer)
        {
            canAttack = false;

            // Get a reference to the player life
            Item_Life itemLife = target.GetComponent<Item_Life>();
            // Call the HIT and remove 5 HP
            itemLife.Hit(5);
            yield return new WaitForSeconds(timer);
            canAttack = true;
        }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Player Radius Detection
        if (collision.name.Equals(target.name))
        {
            // Debug.Log("Enter: " + collision.name);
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
}