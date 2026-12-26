using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WarningScreenScript : MonoBehaviour
{
	public string LoadScene;

	public Image blackScreen;

	private void Start()
	{
		Time.timeScale = 1f;
		StartCoroutine(Warning());
	}

	private IEnumerator Warning()
	{
		float alpha = 1f;
		for (int i = 0; i < 10; i++)
		{
			alpha -= 0.1f;
			blackScreen.color = new Color(0f, 0f, 0f, alpha);
			yield return new WaitForSeconds(0.05f);
		}
		yield return new WaitForSeconds(3.3f);
		for (int i = 0; i < 10; i++)
		{
			alpha += 0.1f;
			blackScreen.color = new Color(0f, 0f, 0f, alpha);
			yield return new WaitForSeconds(0.05f);
		}
		SceneManager.LoadScene(LoadScene);
	}
}
