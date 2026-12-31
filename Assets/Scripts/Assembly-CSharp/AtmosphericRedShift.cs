using System.Collections;
using UnityEngine;

public class AtmosphericRedShift : MonoBehaviour
{
	private Color originalAmbientLight;

	private bool isRed;

	private void Start()
	{
		originalAmbientLight = RenderSettings.ambientLight;
	}

	public void TriggerRedAtmosphere(float transitionDuration = 1.2f)
	{
		if (!isRed)
		{
			StartCoroutine(FadeToRed(transitionDuration));
		}
	}

	private IEnumerator FadeToRed(float duration)
	{
		isRed = true;
		Color startColor = RenderSettings.ambientLight;
		Color targetColor = new Color(0.6f, 0.05f, 0.05f);
		float elapsedTime = 0f;
		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			RenderSettings.ambientLight = Color.Lerp(startColor, targetColor, elapsedTime / duration);
			yield return null;
		}
		RenderSettings.ambientLight = targetColor;
	}
}
