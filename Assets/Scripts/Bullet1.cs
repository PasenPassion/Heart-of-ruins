using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Bullet1 : MonoBehaviour
{
    public Vector3 forward = Vector3.zero;
    public float Speed = 10;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += forward * Speed * Time.deltaTime;
        Vector3 viewportPoint = Camera.main.WorldToViewportPoint(transform.position);
        if (viewportPoint.x < 0f || viewportPoint.x > 1f || viewportPoint.y < 0f || viewportPoint.y > 1f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            var enemy = other.GetComponent<FSM>();
            if (enemy != null)
            {
                enemy.parameter.getHit = true;
                enemy.parameter.health -= 2;
                Destroy(gameObject);
            }
        }
        
    }
}
