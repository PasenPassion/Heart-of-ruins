using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet2 : MonoBehaviour
{
    public Vector3 forward = Vector3.zero;
    public float Speed = 10;
    public float RotateSpeed = 10;
    public float Rotate = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += forward * Speed * Time.deltaTime;
        Rotate -= RotateSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, 0, Rotate);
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
                enemy.parameter.health -= 5;
                Destroy(gameObject);
            }
        }

    }
}
