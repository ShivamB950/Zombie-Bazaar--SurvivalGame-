using UnityEngine;
using UnityEngine.UI;

public class SurvivalTimer : MonoBehaviour
{
    public Text timerText;

    private float survivalTime = 0f;
    private bool isAlive = true;

    void Update()
    {
        if (isAlive)
        {
            survivalTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(survivalTime / 60f);
        int seconds = Mathf.FloorToInt(survivalTime % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StopTimer()
    {
        isAlive = false;
    }

    public float GetFinalTime()
    {
        return survivalTime;
    }
}
