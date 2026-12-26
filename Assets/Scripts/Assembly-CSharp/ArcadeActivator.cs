using System.Collections;
using UnityEngine;

public class ArcadeActivator : MonoBehaviour
{
	public BlackFader blackScreen;

	public GameObject ObjectasksUI;

	public AudioClip activation;

	public AudioSource audioDevice;

	public GameControllerScript gc;

	public IEnumerator FadeIn()
	{
		Time.timeScale = 0f;
		gc.isObjectasks = true;
		audioDevice.PlayOneShot(activation);
		yield return blackScreen.StartCoroutine(blackScreen.FadeIn());
		Object.Instantiate(ObjectasksUI);
		if (PlayerPrefs.GetInt("Objectasks") == 0)
		{
			PlayerPrefs.SetInt("Objectasks", 1);
		}
		yield return blackScreen.StartCoroutine(blackScreen.FadeOut());
		Time.timeScale = 1f;
	}
}
