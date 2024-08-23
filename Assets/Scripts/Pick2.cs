using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pick2 : MonoBehaviour
{
    private GameObject mainRole;
    private RoleInformation role;

    [SerializeField] private LayerMask Player;


    // Start is called before the first frame update
    void Start()
    {
        mainRole = GameObject.Find("MainRole");
        role = GameObject.Find("MainRole").GetComponent<RoleInformation>();

    }

    // Update is called once per frame
    void Update()
    {
        if (IsPicked() && Input.GetButtonDown("MyS"))
        {
            Destroy(gameObject);
            if (role.health < 20)
            {
                role.health++;
            }
        }
    }

    private bool IsPicked()
    {
        return Physics2D.OverlapCircle(this.transform.position, 0.4f, Player);
    }
}
