using System.Collections;
using UnityEngine;

public class NotebookImageFade : MonoBehaviour
{
	public static NotebookImageFade Instance;

	public CanvasGroup canvasGroup;

	public float fadeInDuration = 2f;

	public float showTime = 1f;

	public float fadeOutDuration = 4f;

	public AudioSource sound;

	private void Awake()
	{
		Instance = this;
		canvasGroup.alpha = 0f;
		canvasGroup.blocksRaycasts = false;
		canvasGroup.interactable = false;
	}

	public void Play()
	{
		StopAllCoroutines();
		StartCoroutine(Routine());
	}

	private IEnumerator Routine()
	{
		if (sound != null)
		{
			sound.Play();
		}
		float t = 0f;
		while (t < fadeInDuration)
		{
			t += Time.deltaTime;
			canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t / fadeInDuration);
			yield return null;
		}
		canvasGroup.alpha = 1f;
		yield return new WaitForSeconds(showTime);
		t = 0f;
		while (t < fadeOutDuration)
		{
			t += Time.deltaTime;
			canvasGroup.alpha = Mathf.SmoothStep(1f, 0f, t / fadeOutDuration);
			yield return null;
		}
		canvasGroup.alpha = 0f;
	}
}
