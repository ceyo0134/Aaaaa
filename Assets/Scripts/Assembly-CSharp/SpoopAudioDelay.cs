using System.Collections;
using UnityEngine;

public class SpoopAudioDelay : MonoBehaviour
{
	[SerializeField]
	private GameControllerScript gameController;

	[SerializeField]
	private AudioSource audioSource;

	[SerializeField]
	private Camera targetCamera;

	[SerializeField]
	private GameObject motionBlurObject;

	[SerializeField]
	private float delayAfterSpoop = 3f;

	[SerializeField]
	private float fovAnimationDuration = 0.2f;

	[SerializeField]
	private float fov = 80f;

	[SerializeField]
	private float targetFov = 70f;

	private IEnumerator Start()
	{
		if (audioSource != null)
		{
			audioSource.Stop();
		}
		if (gameController == null)
		{
			gameController = Object.FindObjectOfType<GameControllerScript>();
		}
		if (gameController == null)
		{
			Debug.LogError("Could not find GameControllerScript for SpoopAudioDelay.", this);
			yield break;
		}
		while (!gameController.spoopMode)
		{
			yield return null;
		}
		yield return new WaitForSeconds(delayAfterSpoop);
		if (audioSource != null)
		{
			audioSource.Play();
		}
		if (targetCamera == null)
		{
			targetCamera = Camera.main;
		}
		if (motionBlurObject != null)
		{
			motionBlurObject.SetActive(value: true);
		}
		else
		{
			Debug.LogWarning("Assign the camera's motion blur component to SpoopAudioDelay.", this);
		}
		if (targetCamera != null)
		{
			StartCoroutine(AnimateFov());
		}
	}

	private IEnumerator AnimateFov()
	{
		float animationDuration = Mathf.Max(0.01f, fovAnimationDuration);
		while (true)
		{
			targetCamera.fieldOfView = fov;
			float elapsed = 0f;
			while (elapsed < animationDuration)
			{
				elapsed += Time.deltaTime;
				targetCamera.fieldOfView = Mathf.Lerp(fov, targetFov, Mathf.Clamp01(elapsed / animationDuration));
				yield return null;
			}
			targetCamera.fieldOfView = targetFov;
			yield return new WaitForSeconds(animationDuration);
		}
	}
}
