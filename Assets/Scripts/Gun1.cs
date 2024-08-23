using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun1 : MonoBehaviour
{
    public float Cooldown = 0.5f;// 冷却时间
    public float Timer = 0;
    public GameObject BulletPrefab;// 子弹的预制体
    public bool IsShoot = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // 计算冷却时间
        Timer += Time.deltaTime;
        // 当时间大于冷却时间则执行发射函数
        if (Timer > Cooldown)
        {
            Timer = 0;
            // 执行发射函数
           // Shoot();
        }
    }

    public void Shoot()
    {
        var clone = Instantiate(BulletPrefab);
        clone.transform.position = transform.position;

    }
}
