using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class SpoopLighting : MonoBehaviour
{
	[SerializeField]
	private GameControllerScript gameController;

	[SerializeField]
	private Color spoopAmbientColor = new Color(0.25f, 0.05f, 0.05f);

	[SerializeField]
	private float spoopAmbientIntensity = 1f;

	[SerializeField]
	private float transitionDuration = 2f;

	private IEnumerator Start()
	{
		if (gameController == null)
		{
			gameController = Object.FindObjectOfType<GameControllerScript>();
		}
		if (gameController == null)
		{
			Debug.LogError("SpoopLighting: GameControllerScript sahnede bulunamadı.", this);
			yield break;
		}
		while (!gameController.spoopMode)
		{
			yield return null;
		}
		Color startColor = RenderSettings.ambientLight;
		float startIntensity = RenderSettings.ambientIntensity;
		RenderSettings.ambientMode = AmbientMode.Flat;
		float duration = Mathf.Max(0.01f, transitionDuration);
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / duration);
			RenderSettings.ambientLight = Color.Lerp(startColor, spoopAmbientColor, t);
			RenderSettings.ambientIntensity = Mathf.Lerp(startIntensity, spoopAmbientIntensity, t);
			yield return null;
		}
		RenderSettings.ambientLight = spoopAmbientColor;
		RenderSettings.ambientIntensity = spoopAmbientIntensity;
	}
}
