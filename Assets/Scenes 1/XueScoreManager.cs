using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class XueScoreManager : MonoBehaviour
{
    public Text TextScore;
    public RoleInformation role;

    private void Update()
    {
        role = GameObject.Find("MainRole").GetComponent<RoleInformation>();
        string outputStr = "血量：" + role.health;//人物脚本里的的血量值
        Debug.Log(outputStr);
        if (TextScore != null)
        {
            TextScore.text = outputStr;
        }
    }
}
