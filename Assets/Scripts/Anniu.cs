using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anniu : MonoBehaviour
{
    [SerializeField] public LayerMask Brick;
    [SerializeField] public LayerMask Player;

    public Animator anniu;
    public Animator Trans;
    public SurfaceEffector2D surface;
    // Start is called before the first frame update
    void Start()
    {
        anniu = GetComponent<Animator>();
        Trans = GameObject.Find("Transform").GetComponent<Animator>();
        surface = GameObject.Find("Transform").GetComponent<SurfaceEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsBrickUsing() || IsRoleUsing())
        {
            anniu.SetBool("IsUse", true);
            Trans.SetBool("IsUse", true);
            surface.enabled = true;
        }
        else
        {
            anniu.SetBool("IsUse", false);
            Trans.SetBool("IsUse", false);
            surface.enabled = false;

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
