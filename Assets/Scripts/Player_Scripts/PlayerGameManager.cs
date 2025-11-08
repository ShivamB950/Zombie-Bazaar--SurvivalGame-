using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGameManager : MonoBehaviour
{
    private Sprite playerSprite;

    [Header("Assign all skins and their animators in the Inspector")]
    [SerializeField] private Sprite[] characterSprites;
    [SerializeField] private RuntimeAnimatorController[] animatorControllers;

    public GameObject player;

    private void Start()
    {
        int selectedSkinIndex = PlayerPrefs.GetInt("SelectedSkin", 0); // 🔹 Default to first if none selected

        // 🔹 Apply the selected sprite
        playerSprite = characterSprites[selectedSkinIndex];
        player.GetComponent<SpriteRenderer>().sprite = playerSprite;

        // 🔹 Apply the correct animator
        player.GetComponent<Animator>().runtimeAnimatorController = animatorControllers[selectedSkinIndex];

        Debug.Log("Loaded skin: " + selectedSkinIndex);
    }
}
