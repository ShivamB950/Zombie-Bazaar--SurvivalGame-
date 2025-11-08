using CodeMonkey.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayeAimWeapons : MonoBehaviour
{
    public event EventHandler<OnShootEventArgs> OnShoot;

    public class OnShootEventArgs : EventArgs
    {
        public Vector3 gunEndPosition;
        public Vector3 shootPosition;
        public Vector3 shellPosition;
    }

    private Transform aimTransform;
    private Animator aimanimator;
    [SerializeField] private Transform aimGunEndPositionTransform;
    [SerializeField] private Transform aimShellEndPositionTransform;
    


    private void Awake()
    {
        aimanimator = GetComponentInChildren<Animator>();
        //aimGunEndPosition = transform.Find("Aim/Visual/GunEndPosition");



    }


    // Update is called once per frame
    private void Update()
    {
        //LookAtMouse();
        PlayerHandleShooting();

       
    }


    

    private void PlayerHandleShooting()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = UtilsClass.GetMouseWorldPosition();
            aimanimator.SetTrigger("Shoot");
            OnShoot?.Invoke(this,new OnShootEventArgs
            {
                gunEndPosition = aimGunEndPositionTransform.position,
                shellPosition = aimShellEndPositionTransform.position,
                shootPosition = mousePosition
            });
        }
    }

   
}
