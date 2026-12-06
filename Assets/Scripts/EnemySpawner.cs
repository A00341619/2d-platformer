using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject Enemy;
    public int enemyCount;
    public int spawnTimer;
    private bool spawnControl = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator spawnEnemy(float timer)
        {
            // Wait before destroying
            yield return new WaitForSeconds(timer);

            // Spawn the Enemy
            Instantiate(Enemy, gameObject.transform);

            // Remove from the Enemy Count
            enemyCount--;

            // Switch the Spawn Flag
            spawnControl = false;
        }
    private void OnTriggerStay2D(Collider2D collision)
    {
        // IF - Enemy Count > 0 and Spawn Control is False
        if(enemyCount > 0 && !spawnControl) {

            // Start the Coroutine
            StartCoroutine(spawnEnemy(spawnTimer));

            // Spawn Control is True
            spawnControl = true;
        }
    }
}
