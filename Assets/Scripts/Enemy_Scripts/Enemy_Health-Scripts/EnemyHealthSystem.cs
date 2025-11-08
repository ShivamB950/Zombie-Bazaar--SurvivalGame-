using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{

    [SerializeField] private int enemyHealth = 100;
    
    public int SetEnemyHealth(int health)
    {
        enemyHealth = health;
        return enemyHealth;
    }

    public int GetEnemyHealth()
    {
        return enemyHealth;
    }

    
    
}
