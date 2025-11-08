using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LootBag : MonoBehaviour
{
    [SerializeField] private float dropForce = 500f;


    public GameObject droppedItemsPrefab;
    public List<Loot> lootList = new List<Loot>();



    Loot GetGroppedItem()
    {
        int randomNumber = Random.Range(1, 101);
        List<Loot> possibleItems = new List<Loot>();

        foreach (Loot item in lootList)
        {
            if (randomNumber <= item.dropChance)
            {
                possibleItems.Add(item);

            }
        }

        if (possibleItems.Count > 0)
        {
            Loot droppedItem = possibleItems[Random.Range(0, possibleItems.Count)];
            return droppedItem;
        }
        Debug.Log("No items dropped");
        return null;

    }

    public void InstantiateLoot(Vector3 spawnPosition)
    {
        Loot droppedItem = GetGroppedItem();

        if(droppedItem != null)
        {
            GameObject lootGameObject = Instantiate(droppedItemsPrefab, spawnPosition, Quaternion.identity);
            lootGameObject.GetComponent<SpriteRenderer>().sprite = droppedItem.lootSprite;

            lootGameObject.GetComponent<DroppedLootPickup>().SetLootData(droppedItem);

            Vector2 dropDirection = new Vector2(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));

            lootGameObject.GetComponent<Rigidbody2D>().AddForce(dropDirection * dropForce, ForceMode2D.Impulse);

            
        }
    }
}
