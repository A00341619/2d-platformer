using UnityEngine;

public class Item_Life : MonoBehaviour
{
    public int health;
    public GameObject Boar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Hit(int hitAmount)
    {
        if (health > 0)
        {
            health = health - hitAmount;
        }
        Debug.Log("Health is "+health+" and the game object is "+Boar);
        return;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
