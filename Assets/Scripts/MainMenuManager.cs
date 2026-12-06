using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public int startSceneID;

    public void StartGame() {
        // Load the Scene with the Start Scene ID
        SceneManager.LoadScene(startSceneID);
    }
    public void QuitGame() {
        // Quit the Game
        Application.Quit();
    }
}
