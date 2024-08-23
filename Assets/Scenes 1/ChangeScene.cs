using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
	public void GotoNextLevel()
	{
		SceneManager.LoadScene("Game");//要切换到的场景
	}
}
