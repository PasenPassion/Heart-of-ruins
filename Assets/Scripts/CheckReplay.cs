using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckReplay : MonoBehaviour
{
    public RoleInformation role;
    public GameObject panel;

    // Start is called before the first frame update
    void Start()
    {
        panel.SetActive(false);

        role = GetComponent<RoleInformation>();
    }

    // Update is called once per frame
    void Update()
    {
        if (role.health <= 0)
        {
            panel.SetActive(true);
            Destroy(gameObject);
        }
    }

    // Sent when another object enters a trigger collider attached to this object (2D physics only).
    
    
    
    // Sent when another object leaves a trigger collider attached to this object (2D physics only).
}
