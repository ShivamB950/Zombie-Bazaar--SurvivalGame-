using CodeMonkey;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameHandler : MonoBehaviour
{
    public HealthSystem healthSystem;
    public Transform pfhealthBar;
    public Transform playerCameraFollow;

    private void Start()
    {
        healthSystem = new HealthSystem(100);

        Transform healthBarTransform = Instantiate(pfhealthBar, new Vector3(-12, 5), Quaternion.identity);

        healthBarTransform.SetParent(playerCameraFollow);
        HealthBar healthBar = healthBarTransform.GetComponent<HealthBar>();

        healthBar.SetUp(healthSystem);
        Debug.Log("Our Health is " + healthSystem.GetHealthPercent());

        //healthSystem.Damage(10);
        //Debug.Log("Our Health is " + healthSystem.GetHealthPercent());

        

    }

    private void Update()
    {
        //heal();
        //damage();

    }

    //public void heal()
    //{

    //    //healthBar.SetUp(healthSystem);
    //    healthSystem.Heal(10);
    //    //Debug.Log("Our Health is " + healthSystem.GetHealth());


    //}
    //public void damage()
    //{
    //    //healthBar.SetUp(healthSystem);
    //    healthSystem.Damage(10);
    //    //Debug.Log("Our Health is " + healthSystem.GetHealth());



    //}

}
