using System.Collections;
using TMPro;
using UnityEngine;

public class NotebookPopup : MonoBehaviour
{
	[Header("UI")]
	public TMP_Text popupText;

	[Header("Ses")]
	public AudioSource audioSource;

	[Header("Ayarlar")]
	public float fadeDuration = 0.1f;

	public float totalDuration = 4f;

	private void Awake()
	{
		Color color = popupText.color;
		color.a = 0f;
		popupText.color = color;
	}

	public void ShowMessage(string message)
	{
		StopAllCoroutines();
		StartCoroutine(ShowRoutine(message));
	}

	private IEnumerator ShowRoutine(string message)
	{
		popupText.text = message;
		Color c = popupText.color;
		c.a = 0f;
		popupText.color = c;
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			c.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
			popupText.color = c;
			yield return null;
		}
		c.a = 1f;
		popupText.color = c;
		if (audioSource != null && audioSource.clip != null)
		{
			audioSource.Stop();
			audioSource.Play();
		}
		yield return new WaitForSeconds(totalDuration - fadeDuration * 2f);
		t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
			popupText.color = c;
			yield return null;
		}
		c.a = 0f;
		popupText.color = c;
		popupText.text = "";
	}
}
