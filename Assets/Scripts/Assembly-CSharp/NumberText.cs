using System.Collections;
using TMPro;
using UnityEngine;

public class NumberText : MonoBehaviour
{
	public GameObject text;

	public float fadeDuration;

	public GameControllerScript gc;

	private CanvasGroup canvasGroup;

	private Coroutine currentFadeCoroutine;

	private void OnEnable()
	{
		if (currentFadeCoroutine != null)
		{
			StopCoroutine(currentFadeCoroutine);
			currentFadeCoroutine = null;
		}
		canvasGroup = text.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = text.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 1f;
		text.SetActive(value: true);
		currentFadeCoroutine = StartCoroutine(FadeOutAndHide());
	}

	private IEnumerator FadeOutAndHide()
	{
		if (gc != null)
		{
			TMP_Text component = text.GetComponent<TMP_Text>();
			if (component != null)
			{
				component.text = gc.NumberText;
				component.color = gc.NumberColor;
				component.fontSize = gc.NumberSize;
			}
		}
		if (gc != null)
		{
			yield return new WaitForSeconds(gc.ShowTime);
		}
		else
		{
			yield return new WaitForSeconds(1f);
		}
		float elapsedTime = 0f;
		while (elapsedTime < fadeDuration)
		{
			elapsedTime += Time.deltaTime;
			float t = elapsedTime / fadeDuration;
			canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
			yield return null;
		}
		canvasGroup.alpha = 0f;
		text.SetActive(value: false);
		currentFadeCoroutine = null;
	}

	private void OnDisable()
	{
		if (currentFadeCoroutine != null)
		{
			StopCoroutine(currentFadeCoroutine);
			currentFadeCoroutine = null;
		}
	}
}
