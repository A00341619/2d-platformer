using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerInventory : MonoBehaviour
{

    // Coins Value
    public int coins = 0;
    public TextMeshProUGUI guiCoins;
    public AudioSource coinAudio;
    // Reference the Collectables Audio Source 



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        guiCoins.text = "Coins: " + coins.ToString();
    }
    public void coingrabbed()
    {
        coins = coins+1;
        coinAudio.Play();
    }
}
