using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadeAndDestroy : MonoBehaviour
{
	public float delayBeforeExplode = 1f;

	public float fadeDuration = 2f;

	public float bumpScaleMultiplier = 1.4f;

	public float scaleReturnSpeed = 12f;

	private Vector3 originalScale;

	private SpriteRenderer[] spriteRenderers;

	private Image[] uiImages;

	private TextMeshProUGUI[] tmpTexts;

	private Text[] legacyTexts;

	private Renderer[] renderers;

	private List<Color> originalSpriteColors = new List<Color>();

	private List<Color> originalImageColors = new List<Color>();

	private List<Color> originalTmpColors = new List<Color>();

	private List<Color> originalLegacyColors = new List<Color>();

	private List<Color> originalRendererColors = new List<Color>();

	private void Start()
	{
		originalScale = transform.localScale;
		spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
		uiImages = GetComponentsInChildren<Image>();
		tmpTexts = GetComponentsInChildren<TextMeshProUGUI>();
		legacyTexts = GetComponentsInChildren<Text>();
		renderers = GetComponentsInChildren<Renderer>();
		MakeEverythingBlackAndStoreOriginals();
		StartCoroutine(ExplodeRoutine());
	}

	private void MakeEverythingBlackAndStoreOriginals()
	{
		SpriteRenderer[] array = spriteRenderers;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			if (spriteRenderer != null)
			{
				originalSpriteColors.Add(spriteRenderer.color);
				spriteRenderer.color = new Color(0f, 0f, 0f, spriteRenderer.color.a);
			}
		}
		Image[] array2 = uiImages;
		foreach (Image image in array2)
		{
			if (image != null)
			{
				originalImageColors.Add(image.color);
				image.color = new Color(0f, 0f, 0f, image.color.a);
			}
		}
		TextMeshProUGUI[] array3 = tmpTexts;
		foreach (TextMeshProUGUI textMeshProUGUI in array3)
		{
			if (textMeshProUGUI != null)
			{
				originalTmpColors.Add(textMeshProUGUI.color);
				textMeshProUGUI.color = new Color(0f, 0f, 0f, textMeshProUGUI.color.a);
			}
		}
		Text[] array4 = legacyTexts;
		foreach (Text text in array4)
		{
			if (text != null)
			{
				originalLegacyColors.Add(text.color);
				text.color = new Color(0f, 0f, 0f, text.color.a);
			}
		}
		Renderer[] array5 = renderers;
		foreach (Renderer renderer in array5)
		{
			if (renderer != null && renderer.material != null)
			{
				originalRendererColors.Add(renderer.material.color);
				renderer.material.color = new Color(0f, 0f, 0f, renderer.material.color.a);
			}
		}
	}

	private IEnumerator ExplodeRoutine()
	{
		yield return new WaitForSeconds(delayBeforeExplode);
		RestoreOriginalColors();
		transform.localScale = originalScale * bumpScaleMultiplier;
		StartCoroutine(ReturnToOriginalScale());
		float timer = 0f;
		while (timer < fadeDuration)
		{
			timer += Time.deltaTime;
			float t = timer / fadeDuration;
			for (int i = 0; i < spriteRenderers.Length; i++)
			{
				if (spriteRenderers[i] != null)
				{
					Color color = originalSpriteColors[i];
					spriteRenderers[i].color = new Color(color.r, color.g, color.b, Mathf.Lerp(color.a, 0f, t));
				}
			}
			for (int j = 0; j < uiImages.Length; j++)
			{
				if (uiImages[j] != null)
				{
					Color color2 = originalImageColors[j];
					uiImages[j].color = new Color(color2.r, color2.g, color2.b, Mathf.Lerp(color2.a, 0f, t));
				}
			}
			for (int k = 0; k < tmpTexts.Length; k++)
			{
				if (tmpTexts[k] != null)
				{
					Color color3 = originalTmpColors[k];
					tmpTexts[k].color = new Color(color3.r, color3.g, color3.b, Mathf.Lerp(color3.a, 0f, t));
				}
			}
			for (int l = 0; l < legacyTexts.Length; l++)
			{
				if (legacyTexts[l] != null)
				{
					Color color4 = originalLegacyColors[l];
					legacyTexts[l].color = new Color(color4.r, color4.g, color4.b, Mathf.Lerp(color4.a, 0f, t));
				}
			}
			for (int m = 0; m < renderers.Length; m++)
			{
				if (renderers[m] != null && renderers[m].material != null)
				{
					Color color5 = originalRendererColors[m];
					renderers[m].material.color = new Color(color5.r, color5.g, color5.b, Mathf.Lerp(color5.a, 0f, t));
				}
			}
			yield return null;
		}
		Object.Destroy(gameObject);
	}

	private IEnumerator ReturnToOriginalScale()
	{
		while (Vector3.Distance(transform.localScale, originalScale) > 0.001f)
		{
			transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * scaleReturnSpeed);
			yield return null;
		}
		transform.localScale = originalScale;
	}

	private void RestoreOriginalColors()
	{
		for (int i = 0; i < spriteRenderers.Length; i++)
		{
			if (spriteRenderers[i] != null)
			{
				spriteRenderers[i].color = originalSpriteColors[i];
			}
		}
		for (int j = 0; j < uiImages.Length; j++)
		{
			if (uiImages[j] != null)
			{
				uiImages[j].color = originalImageColors[j];
			}
		}
		for (int k = 0; k < tmpTexts.Length; k++)
		{
			if (tmpTexts[k] != null)
			{
				tmpTexts[k].color = originalTmpColors[k];
			}
		}
		for (int l = 0; l < legacyTexts.Length; l++)
		{
			if (legacyTexts[l] != null)
			{
				legacyTexts[l].color = originalLegacyColors[l];
			}
		}
		for (int m = 0; m < renderers.Length; m++)
		{
			if (renderers[m] != null && renderers[m].material != null)
			{
				renderers[m].material.color = originalRendererColors[m];
			}
		}
	}
}
