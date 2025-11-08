using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadMenuManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        LoadMenuScreen();
    }


    public void LoadMenuScreen()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Menu-Game");
        }
    }
}
