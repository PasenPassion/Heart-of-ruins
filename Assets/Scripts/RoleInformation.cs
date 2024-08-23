using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class RoleInformation : MonoBehaviour
{
    public int health = 20;
    public int magic = 10;
    public float timer=0;
    public Animator animator;
    public FSM fsm;
    public bool BeHit = false;
    private AnimatorStateInfo info;

    //public Animator enemy;
    // Start is called before the first frame update
    void Start()
    {
        fsm = GameObject.Find("Enemy").GetComponent<FSM>();
        //enemy = GameObject.Find("Enemy").GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 3&&magic<10)
        {
            magic++;
            timer = 0;
        }
        if (BeHit)
        {
            animator.Play("getHit");
            info = animator.GetCurrentAnimatorStateInfo(0);
            if (info.normalizedTime > 0.95f)
            {
                BeHit = false;
            }

        }

        if (magic > 10)
        {
            magic = 10;
        }
        if (health > 20)
        {
            health = 20;
        }
    }
}
