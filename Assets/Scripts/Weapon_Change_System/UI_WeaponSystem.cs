using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Item;

public class UI_WeaponSystem : MonoBehaviour
{
    [SerializeField] private Sprite weaponSpriteRenderer;
    [SerializeField] private Transform weaponTransform;
    [SerializeField] private UI_Shop ui_shop;
    
    private void Start()
    {
        //Sprite newWeaponSprite = ui_shop.TryBuyItem
    }

    public Sprite ChangePlayerWeapon(Sprite newWeaponSprite, ItemType itemType)
    {
        if (weaponSpriteRenderer != null && newWeaponSprite != null)
        {
            weaponSpriteRenderer = newWeaponSprite;

            weaponTransform.GetComponent<SpriteRenderer>().sprite = weaponSpriteRenderer;
            weaponTransform.localScale = Item.GetSize(itemType);

        }
        return newWeaponSprite;
    }

    public Sprite GetSpriteRender()
    {
        return weaponSpriteRenderer;
    }

    public Transform GetWeaponTransform() 
    { 
        return weaponTransform;
    }


}
