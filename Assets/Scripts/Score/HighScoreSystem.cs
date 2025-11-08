using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HighScoreSystem : MonoBehaviour
{ 
    [SerializeField]
    private Text highScoreText;

    private int highScore;
    private ScoreSystem scoreSystem;

    private void Start()
    {
        scoreSystem = FindObjectOfType<ScoreSystem>();
        
        highScoreCheck();
    }


    
    private void highScoreCheck() 
    { 
         
        highScoreText.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
        



    }
    //private void UpdateHighScoreUI() 
    //{ 
    //    if (highScoreText != null) highScoreText.text = highScore.ToString(); 
    
    //}

    //public void LoadPracData(PracGameData data) 
    //{ 
    //    highScore = data.highScore; UpdateHighScoreUI(); 
    //}

    //public void SavePracData(ref PracGameData data) 
    //{ 
    //    data.highScore = highScore; 
    
    //} 



}