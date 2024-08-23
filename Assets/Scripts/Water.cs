using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{

    [SerializeField] public LayerMask Bullet;


    public Animator animator;
    public GameObject water;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        water = GameObject.Find("liquidWater");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            water.SetActive(true);
            Destroy(other.gameObject);
            animator.SetBool("IsUsed", true);
            this.GetComponent<Water>().enabled = false;
        }
    }

}
