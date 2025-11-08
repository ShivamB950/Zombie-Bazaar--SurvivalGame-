using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    public Transform player;
    


    private void Start()
    {
        

    }
    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("Enemy has collided with " + collision.name);
        Player playerHealthScript = collision.GetComponent<Player>();

        if(playerHealthScript != null)
        {
        playerHealthScript.playerDamage();

        Debug.Log("Player Health is " + playerHealthScript.GetPlayerHealth());

        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Loot"))
        {
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>());
        }
    }



}
