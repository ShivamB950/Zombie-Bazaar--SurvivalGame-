using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PracDataPersistenceManager : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string pracFileName;
    [SerializeField] private bool pracUseEncryption;

    private PracGameData pracGameData;
    private List<IPracDataPersistence> pracDataPersistenceObjects;
    private PracFileDataHandler pracDataHandler;
    

    public static PracDataPersistenceManager pracInstance { get; private set; }


    private void Awake()
    {
        if(pracInstance != null)
        {
            Debug.LogError("Found more than one Prac Data Persistence Manager in the scene. Destroying the newest one.");
            
        }

        pracInstance = this;
    }

    private void Start()
    {
        this.pracDataPersistenceObjects = FindAllPracDataPersistenceObjects();
        this.pracDataHandler = new PracFileDataHandler(Application.persistentDataPath, pracFileName, pracUseEncryption);
        PracLoadGame();
    }


    public void PracNewGame()
    {
        this.pracGameData = new PracGameData();
    }
    public void PracLoadGame()
    {
        this.pracGameData = pracDataHandler.Load(); 

        if (this.pracGameData == null)
        {
            Debug.LogWarning("No game data found. A new game must be started before data can be saved. Starting a new game.");
            PracNewGame();
        }

        foreach (IPracDataPersistence pracDataPersistenceObj in pracDataPersistenceObjects)
        {
            pracDataPersistenceObj.LoadPracData(pracGameData);
            Debug.Log(pracDataPersistenceObj.GetType().Name + " loaded data");
        }
        //Debug.Log("Prac Game data loaded. Practice score: " + pracGameData.pracKillCount);
        Debug.Log("Prac Game data loaded. Practice score: " + pracGameData.highScore);
    }

    public void PracSaveGame()
    {
        foreach(IPracDataPersistence pracDataPersistenceObj in pracDataPersistenceObjects)
        {
            pracDataPersistenceObj.SavePracData(ref pracGameData);
            Debug.Log(pracDataPersistenceObj.GetType().Name + " saved data");
        }

        //Debug.Log("Prac Game data saved. Practice score: " + pracGameData.pracKillCount);
        Debug.Log("Prac Game data saved. High Score: " + pracGameData.highScore);
        pracDataHandler.Save(pracGameData);
    }

    private void OnApplicationQuit()
    {
        PracSaveGame();
    }


    private List<IPracDataPersistence> FindAllPracDataPersistenceObjects()
    {
        IEnumerable<IPracDataPersistence> pracDataPersistenceObjects = FindObjectsOfType<MonoBehaviour>().OfType<IPracDataPersistence>();

        return new List<IPracDataPersistence>(pracDataPersistenceObjects);
    }

}
