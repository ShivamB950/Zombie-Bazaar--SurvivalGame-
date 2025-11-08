using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimRotation : MonoBehaviour
{
   

    // Update is called once per frame
    void Update()
    {
        LookAtMouse();
    }


    void LookAtMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);


        // Get direction from player to mouse
        Vector3 direction = mousePos - transform.position;
        direction.z = 0; // Ignore Z axis in 2D

        // Get angle in degrees
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Apply rotation
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        Vector3 localScale = transform.localScale;

        if (angle > 90f || angle < -90f)
        {
            localScale.y = -Mathf.Abs(localScale.y);
        }
        else
        {
            localScale.y = Mathf.Abs(localScale.y);
        }

        transform.localScale = localScale;


    }
}
