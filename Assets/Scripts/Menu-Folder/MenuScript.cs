using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    public void LoadMainGameScreen()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("CharacterSelectScene");
    }


    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");

    }

}
