using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun3 : MonoBehaviour
{
    public float Cooldown = 0.5f;// 冷却时间
    public float Timer = 0;
    public GameObject BulletPrefab;// 子弹的预制体
    public bool IsShoot = false;
    public float RotateSpeed = 10;

    private RoleInformation role;
    // Start is called before the first frame update
    void Start()
    {
        role = GameObject.Find("MainRole").GetComponent<RoleInformation>();
    }

    // Update is called once per frame
    void Update()
    {
        // 计算冷却时间
        Timer += Time.deltaTime;
        // 当时间大于冷却时间则执行发射函数
        if (Timer > Cooldown && !IsShoot && role.magic >= 10)
        {
            role.magic -= 10;
            Timer = 0;
            // 执行发射函数
            Shoot();
            IsShoot = true;
        }
    }

    public void Shoot()
    {
        var clone = Instantiate(BulletPrefab);
        var bullet = clone.GetComponent<Bullet3>();
        bullet.transform.rotation = transform.rotation;
        bullet.forward = transform.rotation * Vector3.up;
        bullet.transform.position = transform.position;

    }
}
