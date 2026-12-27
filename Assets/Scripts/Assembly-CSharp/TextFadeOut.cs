using System.Collections;
using TMPro;
using UnityEngine;

public class TextFadeOut : MonoBehaviour
{
	public TMP_Text text;

	public float fadeDuration = 2f;

	[System.NonSerialized]
	public Color originalColor;

	private void Start()
	{
		if (text == null)
		{
			text = GetComponent<TMP_Text>();
		}
		originalColor = text.color;
		text.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
		AntigravityMod.ApplyAntigravityText(this);
	}

	public IEnumerator FadeOut()
	{
		AntigravityMod.ApplyAntigravityText(this);
		return Fade();
	}

	private IEnumerator Fade()
	{
		text.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);
		float elapsed = 0f;
		while (elapsed < fadeDuration)
		{
			elapsed += Time.deltaTime;
			text.color = new Color(originalColor.r, originalColor.g, originalColor.b, Mathf.Lerp(1f, 0f, elapsed / fadeDuration));
			yield return null;
		}
		text.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
	}
}
