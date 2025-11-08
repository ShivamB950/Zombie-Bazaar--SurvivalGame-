using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Systems")]
    public ScoreSystem scoreSystem; // assign in Inspector

    private void Awake()
    {
        // Singleton pattern — ensures only one GameManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("GameManager initialized and persistent across scenes.");
    }
}
