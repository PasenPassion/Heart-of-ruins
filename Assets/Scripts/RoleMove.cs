using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleMove : MonoBehaviour
{
    public Animator animator;
    private bool DoubleJump = false;

    public float jumpingPower = 8f;
    public float Speed = 1f;//这个速度在这里改没用，要改的话在人物挂的脚本公开数据那里直接改


    // 刚体
    [SerializeField] private Rigidbody2D rb;
    // 地面检查点
    [SerializeField] private Transform groundCheck;

    // 检查层
    [SerializeField] private LayerMask groundLayer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //水平移动
        var h = Input.GetAxis("Horizontal");
        transform.position += Speed * Time.deltaTime * new Vector3(h, 0, 0);
        if(h != 0)
        {
            transform.localScale = new Vector3(h > 0 ? 1 : -1, transform.localScale.y, 1);
        }
        //切换跑步动画
        animator.SetBool("IsRun", h != 0);
        //跑步攻击动画
        if (Input.GetButtonDown("MyJ") && h != 0)
        {
            animator.SetBool("IsRunAttack", true);
        }
        else
        {
            animator.SetBool("IsRunAttack", false);
        }

        //攻击动画
        if (Input.GetButtonDown("MyJ"))
        {
            animator.SetBool("IsAttack1", true);
        }
        else
        {
            animator.SetBool("IsAttack1", false);
        }
        if (Input.GetButtonDown("MyK"))
        {
            animator.SetBool("IsAttack2", true);
        }
        else
        {
            animator.SetBool("IsAttack2", false);
        }
        if (Input.GetButtonDown("MyL"))
        {
            animator.SetBool("IsAttack3", true);
        }
        else
        {
            animator.SetBool("IsAttack3", false);
        }

        //跳跃
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
        }

        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }
        //二段跳跃
        if (Input.GetButtonDown("Jump") && !IsGrounded() && !DoubleJump)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
            DoubleJump = true;
        }
        if (IsGrounded())
        {
            DoubleJump = false;
        }

        //判断跳跃动画
        if (animator != null)
        {
            animator.SetBool("IsJump", !IsGrounded());
            animator.SetBool("IsDoubleJump", DoubleJump);
        }
    }


    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }
}
