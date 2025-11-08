using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraFollow : MonoBehaviour
{
    public Transform player;   // Drag your player object here in Inspector
    public float smoothSpeed = 0.125f; // How smooth the camera follows

    void LateUpdate()
    {
        PlayerCamFollow();
    }

    private void PlayerCamFollow()
    {
        if (player != null)
        {
            Vector3 targetPosition = player.position;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
            transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
        }
    }
}
