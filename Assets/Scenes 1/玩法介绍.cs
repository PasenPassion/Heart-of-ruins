using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 玩法介绍 : MonoBehaviour
{
	public GameObject panel;
	public void Instructor()
    {
        panel.SetActive(true);
        //此处添加读取空格键面板不可见的代码
        if (Input.GetButtonDown("Jump"))
            panel.SetActive(false);
    }
}
