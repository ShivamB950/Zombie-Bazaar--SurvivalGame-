using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public Text survivalTimeText;
    public Text killsText;
    

    void Start()
    {
        int minutes = Mathf.FloorToInt(GameStatsScript.survivalTime / 60f);
        int seconds = Mathf.FloorToInt(GameStatsScript.survivalTime % 60f);

        survivalTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        killsText.text = $"{GameStatsScript.totalKills}";
    }
}
