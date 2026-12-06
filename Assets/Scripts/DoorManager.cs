using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorManager : MonoBehaviour
{
    public int nextworld;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Player Radius Detection
        if (collision.name.Equals(player.name))
        {
            SceneManager.LoadScene(nextworld);
        }
    }
}
