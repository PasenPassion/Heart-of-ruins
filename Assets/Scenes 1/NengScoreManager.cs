using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NengScoreManager : MonoBehaviour
{
    public Text TextScore;
    public RoleInformation role;
    private void Update()
    {
        role = GameObject.Find("MainRole").GetComponent<RoleInformation>();
        string outputStr = "能量：" + role.magic;//人物脚本里的的能量值
        Debug.Log(outputStr);
        if (TextScore != null)
        {
            TextScore.text = outputStr;
        }
    }
}
