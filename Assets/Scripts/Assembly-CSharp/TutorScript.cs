using System.Collections;
using UnityEngine;

public class TutorScript : MonoBehaviour
{
	public AudioSource audioDevice;

	public GameObject canvas;

	private void Start()
	{
		StartCoroutine(Kahretsin());
		canvas.SetActive(value: false);
	}

	private IEnumerator Kahretsin()
	{
		yield return new WaitForSeconds(1.3f);
		audioDevice.Play();
		yield return new WaitForSeconds(1.3f);
		canvas.SetActive(value: true);
		yield return new WaitForSeconds(3.7f);
		Application.Quit();
	}
}
