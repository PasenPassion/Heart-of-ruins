using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gravity : MonoBehaviour
{

    [SerializeField] public LayerMask Bullet;

    private Rigidbody2D rb;
    public GameObject role;
    public Animator animator;
    private float rota;
    // Start is called before the first frame update
    void Start()
    {
        rb = GameObject.Find("MainRole").GetComponent<Rigidbody2D>();
        role = GameObject.Find("MainRole");
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            rb.gravityScale = -rb.gravityScale;
            rota = role.transform.rotation.z;
            if (rota == 0)
            {
                role.transform.rotation = Quaternion.Euler(0, 0, -180);
            }
            else
            {
                role.transform.rotation = Quaternion.Euler(0, 0, 0);

            }
            animator.SetBool("IsUsed", true);
            //this.GetComponent<Gravity>().enabled = false;
        }
    }
}
