using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 触发结局 : MonoBehaviour
{
    public GameObject panel;
    private void OnTriggerEnter2D(Collider2D other)
    {
        panel.SetActive(true);
        

    }
    private void Update()
    {
        if (Input.GetButtonDown("Jump")&&panel.activeSelf==true)
        {
            UnityEngine.Application.Quit();
            //按空格键结束运行
            
        }
    }


}
