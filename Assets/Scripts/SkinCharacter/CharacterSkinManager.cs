using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class CharacterSkinManager : MonoBehaviour
{
    [SerializeField] private string nextSceneName;

    public SpriteRenderer characterSpriteRenderer;
    public List<Sprite> characterSprites = new List<Sprite>();
    private int currentSkinIndex = 0;
    public GameObject playerPrefab;


    public void NextOption()
    {
        currentSkinIndex = currentSkinIndex + 1;

        if(currentSkinIndex >= characterSprites.Count)
        {
            currentSkinIndex = 0;
        }

        characterSpriteRenderer.sprite = characterSprites[currentSkinIndex];

        Debug.Log("Next Option");
    }

    public void BackOption()
    {
        currentSkinIndex = currentSkinIndex - 1;

        if (currentSkinIndex < 0)
        {
            currentSkinIndex = characterSprites.Count - 1;
        }

        characterSpriteRenderer.sprite = characterSprites[currentSkinIndex];
        Debug.Log("Back Option");
    }

    public void PlayGame()
    {
        PlayerPrefs.SetInt("SelectedSkin", currentSkinIndex); // 🔹 Save selected skin index
        PlayerPrefs.Save();

        SceneManager.LoadScene(nextSceneName);
    }
}
