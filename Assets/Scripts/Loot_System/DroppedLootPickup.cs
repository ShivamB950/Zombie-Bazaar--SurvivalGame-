using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroppedLootPickup : MonoBehaviour
{
    private Loot lootData; // Reference to the dropped loot data
    [SerializeField] float destroyTime = 5f;



    private void Update()
    {

        destroyTime -= Time.deltaTime;


        if (destroyTime <= 0f)
        {
            Destroy(gameObject);
        }
    }
    public void SetLootData(Loot data)
    {
        lootData = data;
    }

    public Loot GetLootData()
    {
        return lootData;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BlkPlayer"))
        {
           
            Debug.Log(lootData.lootName + " picked up!");
            Destroy(gameObject);

            if(lootData.lootName == "Health")
            {
                Player playerHealthScript = collision.GetComponent<Player>();
                if (playerHealthScript != null)
                {
                    playerHealthScript.playerHeal();
                }
            }

        }
    }
}
