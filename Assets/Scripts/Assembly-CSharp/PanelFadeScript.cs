using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelFadeScript : MonoBehaviour
{
	[Header("Fade Panel")]
	public CanvasGroup targetCanvasGroup;

	[Header("Scene")]
	public string targetScene = "MenuScene";

	[Header("Times")]
	public float waitBeforeFade = 5f;

	public float fadeDuration = 3f;

	public float waitAfterFade = 3f;

	private void Start()
	{
		if (targetCanvasGroup == null)
		{
			Debug.LogError("CanvasGroup atanmamış!");
			return;
		}
		targetCanvasGroup.alpha = 0f;
		StartCoroutine(ExecuteTransition());
	}

	private IEnumerator ExecuteTransition()
	{
		yield return new WaitForSeconds(waitBeforeFade);
		float elapsed = 0f;
		while (elapsed < fadeDuration)
		{
			elapsed += Time.deltaTime;
			targetCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
			yield return null;
		}
		targetCanvasGroup.alpha = 1f;
		yield return new WaitForSeconds(waitAfterFade);
		SceneManager.LoadScene(targetScene);
	}
}
