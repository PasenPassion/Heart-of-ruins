using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Gun))]
public class GunSwitch : MonoBehaviour
{

    private Gun gun;
    // Start is called before the first frame update
    void Start()
    {
        gun = GetComponent<Gun>();
        gun.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        gun.enabled = Input.GetButton("MyJ");
        if (Input.GetButtonUp("MyJ"))
        {
            gun.Timer = 0;
            gun.IsShoot = false;
        }
    }
}
