using CodeMonkey.Utils;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UI_Shop : MonoBehaviour
{
    private Transform shopItemTemplate;
    private Transform container;
    private IShopCustomer shopCustomer;
    

    private void Awake()
    {
        container = transform.Find("container");
        shopItemTemplate = container.Find("shopItemTemplate");
        shopItemTemplate.gameObject.SetActive(true);
    }

    private void Start()
    {
        //Debug.Log("Sprite: " + Item.GetSprite(Item.ItemType._sniperSprite));
        //Debug.Log("Cost: " + Item.GetCost(Item.ItemType._sniperSprite));
        //CreateItemButton(Item.ItemType._pistolSprite, Item.GetSprite(Item.ItemType._pistolSprite), "Sniper", Item.GetCost(Item.ItemType._pistolSprite), 3);
        CreateItemButton(Item.ItemType._shotgunSprite , Item.GetSprite(Item.ItemType._shotgunSprite), "ShotGun", Item.GetCost(Item.ItemType._shotgunSprite), 3);
        CreateItemButton(Item.ItemType._sniperSprite, Item.GetSprite(Item.ItemType._sniperSprite) ,"Sniper", Item.GetCost(Item.ItemType._sniperSprite), 5);
        CreateItemButton(Item.ItemType._assaultRifleSprite, Item.GetSprite(Item.ItemType._assaultRifleSprite), "AR", Item.GetCost(Item.ItemType._assaultRifleSprite), 7);
        CreateItemButton(Item.ItemType._pistolSprite, Item.GetSprite(Item.ItemType._pistolSprite), "Pistol", Item.GetCost(Item.ItemType._pistolSprite), 9);

        Hide();
    }

    private void CreateItemButton(Item.ItemType itemType,Sprite itemSprite, string itemName, int itemCost, int positionIndex)
    {
        Transform shopItemTransform = Instantiate(shopItemTemplate, container);
        RectTransform shopItemRectTransform = shopItemTransform.GetComponent<RectTransform>(); //study about this.
        
        float shopItemHeight = 30f;
        shopItemRectTransform.anchoredPosition = new Vector2(97, -shopItemHeight * positionIndex);
        shopItemTransform.Find("costText").GetComponent<TextMeshProUGUI>().SetText(itemCost.ToString());
        shopItemTransform.Find("itemName").GetComponent<TextMeshProUGUI>().SetText(itemName);

        shopItemTransform.Find("itemImage").GetComponent<UnityEngine.UI.Image>().sprite = itemSprite;
        shopItemTransform.GetComponent<Button_UI>().ClickFunc = () =>
        {
            //Clicked On item shop button
            TryBuyItem(itemType);
        };


    }

    private Sprite TryBuyItem(Item.ItemType itemType)
    {
        if(shopCustomer.TrySpendGoldAmount(Item.GetCost(itemType)))
        {
            //can Afford
            shopCustomer.BoughtItem(itemType);
            UI_WeaponSystem playerWeapon = FindObjectOfType<UI_WeaponSystem>();
            return playerWeapon.ChangePlayerWeapon(Item.GetSprite(itemType), itemType);

        }
        return null;
    }

    public void Show(IShopCustomer shopCustomer)
    {
        this.shopCustomer = shopCustomer;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        
    }
    


}
