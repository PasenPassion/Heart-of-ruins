using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Check : MonoBehaviour
{
    public RoleInformation role;

    // Start is called before the first frame update
    void Start()
    {
        role = GameObject.Find("MainRole").GetComponent<RoleInformation>();

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 viewportPoint = Camera.main.WorldToViewportPoint(transform.position);
        if (viewportPoint.x < 0f || viewportPoint.x > 1f || viewportPoint.y < 0f || viewportPoint.y > 1f)
        {
            role.health = 0;
        }
    }
}
