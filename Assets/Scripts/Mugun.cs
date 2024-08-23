using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mugun : MonoBehaviour
{
    public float timer=0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 0.5)
        {
            Destroy(gameObject);
            timer = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var main = other.GetComponent<RoleInformation>();
            if (main != null)
            {
                main.health -= 1;
                main.BeHit = true;
                Destroy(gameObject);
            }
        }
    }
}
