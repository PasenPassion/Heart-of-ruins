using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Gun3))]
public class GunSwitch3 : MonoBehaviour
{

    private Gun3 gun;
    // Start is called before the first frame update
    void Start()
    {
        gun = GetComponent<Gun3>();
        gun.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        gun.enabled = Input.GetButton("MyL");
        if (Input.GetButtonUp("MyL"))
        {
            gun.Timer = 0;
            gun.IsShoot = false;
        }
    }
}
