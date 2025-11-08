using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreSystem : MonoBehaviour, IPracDataPersistence
{
    [SerializeField] private Text playerScoreText;
    [SerializeField] private WeaponTracerSystem weaponTracerSystemScript;
    [SerializeField] private Text highScoreText;

    private int playerScore;
    

    public int PlayerScore { get; set; }   // public setter — anyone can assign





    private void Start()
    {
        if(playerScoreText == null)
        {
            playerScoreText = GameObject.Find("ScoreText")?.GetComponent<Text>();
        }

        highScoreText.text = PlayerPrefs.GetInt("HighScore", 0).ToString();


    }

    private void OnEnable()
    {
        if (weaponTracerSystemScript != null)
            WeaponTracerSystem.OnEnemyDestroyed += OnEnemyDestroyed; //  Subscribe

        
    }

    private void OnDisable()
    {
        if (weaponTracerSystemScript != null)
            WeaponTracerSystem.OnEnemyDestroyed -= OnEnemyDestroyed; //  Unsubscribe

        
    }

    private void OnEnemyDestroyed()
    {
        playerScore++;

        if (playerScore > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", playerScore);
            highScoreText.text = playerScore.ToString();
        }

        UpdateScoreUI();
        Debug.Log("Score Updated to: " + playerScore);
    }

    private void UpdateScoreUI()
    {
        if (playerScoreText != null)
            playerScoreText.text = playerScore.ToString();

    }

    public void ResetScore()
    {
        PlayerPrefs.DeleteAll();
        highScoreText.text = "0";
    }


    //public void LoadData(GameData data)
    //{
    //    playerScore = data.killCount;
    //    UpdateScoreUI();
    //}



    //public void SaveData(ref GameData data)
    //{
    //    data.killCount = playerScore;
    //}


    // IPracDataPersistence implementation for practice mode.

    public void LoadPracData(PracGameData pracGameData)
    {
        playerScore = pracGameData.pracKillCount;
        UpdateScoreUI();
    }

    public void SavePracData(ref PracGameData pracGameData)
    {
        pracGameData.pracKillCount = playerScore;
    }






    public int GetFinalScore()
    {
        return playerScore;
    }
}
