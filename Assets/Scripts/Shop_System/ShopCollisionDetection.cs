using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopCollisionDetection : MonoBehaviour
{
    [SerializeField] private UI_Shop uiShop;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("BlkPlayer"))
        {

            IShopCustomer shopCustomer = collision.GetComponent<IShopCustomer>();
            Debug.Log("Player entered shop area");
            if (shopCustomer != null) 
            {
                uiShop.Show(shopCustomer);
            }

            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("BlkPlayer"))
        {
            Debug.Log("Player exited shop area");
            uiShop.Hide();
        }
    }
}



