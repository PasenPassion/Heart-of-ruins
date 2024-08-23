using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Gun2))]
public class GunSwitch2 : MonoBehaviour
{

    private Gun2 gun;
    // Start is called before the first frame update
    void Start()
    {
        gun = GetComponent<Gun2>();
        gun.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        gun.enabled = Input.GetButton("MyK");
        if (Input.GetButtonUp("MyK"))
        {
            gun.Timer = 0;
            gun.IsShoot = false;
        }
    }
}
