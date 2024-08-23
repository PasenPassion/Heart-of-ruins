using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Anniu2 : MonoBehaviour
{
    [SerializeField] public LayerMask Brick;
    [SerializeField] public LayerMask Player;

    public Animator anniu;
    public GameObject bridge;
    public float timer = 0;
    public float Speed = 3;
    public float cool = 1;

// Start is called before the first frame update
void Start()
    {
        anniu = GetComponent<Animator>();
        bridge = GameObject.Find("Trans2");
    }

    // Update is called once per frame
    void Update()
    {
        if (IsBrickUsing() || IsRoleUsing())
        {
            anniu.SetBool("IsUse", true);
            timer += Time.deltaTime;
            bridge.transform.position += new Vector3(0, 1, 0) * Speed * Time.deltaTime;
            if (timer > cool)
            {
                Speed = -Speed;
                timer = 0;
            }
        }
        else
        {
            anniu.SetBool("IsUse", false);

        }

    }

    private bool IsRoleUsing()
    {
        return Physics2D.OverlapCircle(this.transform.position, 0.2f, Player);
    }
    private bool IsBrickUsing()
    {
        return Physics2D.OverlapCircle(this.transform.position, 0.2f, Brick);
    }
}
