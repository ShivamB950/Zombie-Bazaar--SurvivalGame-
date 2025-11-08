using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Item
{ 

    public  enum ItemType
    {
        // Weapon Sprites
        _sniperSprite,
        _shotgunSprite,
        _assaultRifleSprite,
        _pistolSprite,


         // Player Sprites

        _samuraiSprite,
        _fighterSprite,
        _psdSprite,
        _shinobiSprite,



    }

    public static int GetCost(ItemType itemType)
    {
        switch (itemType) {
            default:



                case ItemType.     _shotgunSprite:  return 200;
                case ItemType.      _sniperSprite:  return 400;
                case ItemType._assaultRifleSprite:  return 400;
                case ItemType.      _pistolSprite:  return 100;




        }
    }

    public static Sprite GetSprite(ItemType itemType)
    {
        switch (itemType)
        {
            default:



            case ItemType.      _sniperSprite:      return GameAssets.i._sniperSprite;
            case ItemType.     _shotgunSprite:      return GameAssets.i._shotgunSprite;
            case ItemType._assaultRifleSprite:      return GameAssets.i._assualtRifleSprite;
            case ItemType.      _pistolSprite:      return GameAssets.i._pistolSprite;



        }
    }

    public static Vector3 GetSize(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType._pistolSprite: return new Vector3(2f, 2f, 2f);
            case ItemType._shotgunSprite: return new Vector3(1f, 1f, 1f);
            case ItemType._assaultRifleSprite: return new Vector3(3f, 3f, 1f);
            case ItemType._sniperSprite: return new Vector3(0.5f, 0.5f, 1f);
            default: return Vector3.one;
        }
    }

    public static Sprite GetPlayerSprite(ItemType itemType)
    {
        switch(itemType)
        {
            default:

            case ItemType._samuraiSprite: return GameAssets.i._samuraiSprite;
            case ItemType._fighterSprite: return GameAssets.i._fighterSprite;  
            case ItemType._shinobiSprite: return GameAssets.i._shinobiSprite;
                
        }
    }


}

