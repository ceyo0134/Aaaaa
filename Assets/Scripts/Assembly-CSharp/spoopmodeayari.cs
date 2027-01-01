using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class spoopmodeayari : MonoBehaviour
{
	[Header("Flash")]
	[Tooltip("Optional full-screen UI Image. A white overlay is created if this is empty.")]
	public Image flashImage;

	public float flashDelay = 5f;

	public float flashFadeDuration = 0.5f;

	[Header("Speed after Spoop starts")]
	public float baldiSpeedDelay = 4f;

	[Min(0f)]
	public float speedMultiplier = 1.25f;

	public float playerSpeedDelay = 5f;

	public float spoopWalkSpeed = 12.5f;

	public float spoopRunSpeed = 20f;

	public float spoopSlowSpeed = 5f;

	[Header("Finale: first exit")]
	[Tooltip("Optional replacement sprite applied to Baldi when the first finale exit is reached.")]
	public Sprite finaleBaldiSprite;

	[Tooltip("Set above zero to replace Baldi's speed when the first finale exit is reached. Zero keeps the current speed.")]
	[Min(0f)]
	public float finaleBaldiSpeed;

	[Tooltip("Only this AudioSource has its pitch animated when the first finale exit is reached.")]
	public AudioSource finaleAudioSource;

	[Min(0f)]
	public float finalePitch = 0.25f;

	[Min(0f)]
	public float finalePitchTransitionDuration = 2f;

	[Header("Camera roll")]
	public float cameraRollDelay = 5f;

	[Range(0f, 50f)]
	public float cameraRollAngle = 50f;

	public float cameraRollDuration = 1f;

	[Header("Camera field of view")]
	public float fieldOfViewDelay = 5f;

	[Range(1f, 179f)]
	public float spoopFieldOfView = 70f;

	private GameControllerScript gameController;

	private CameraScript cameraScript;

	private bool effectsStarted;

	private bool firstFinaleExitHandled;

	private void Awake()
	{
		gameController = GetComponent<GameControllerScript>();
		if (gameController == null)
		{
			gameController = UnityEngine.Object.FindObjectOfType<GameControllerScript>();
		}
		if (gameController != null && gameController.playerCamera != null)
		{
			cameraScript = gameController.playerCamera.GetComponent<CameraScript>();
		}
		EnsureFlashImage();
	}

	private void Update()
	{
		if (gameController != null && gameController.finaleMode)
		{
			DisableBaldiAnimators();
		}
		if (!firstFinaleExitHandled && gameController != null && gameController.finaleMode && gameController.exitsReached >= 1)
		{
			firstFinaleExitHandled = true;
			RenderSettings.fog = true;
			ApplyFinaleBaldiChanges();
			StartCoroutine(AnimateSceneAudioPitch());
		}
		if (!effectsStarted && gameController != null && gameController.spoopMode)
		{
			effectsStarted = true;
			RenderSettings.fog = false;
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = Color.white;
			StartCoroutine(ApplyBaldiSpeedBoost());
			StartCoroutine(ApplyPlayerSpeeds());
			StartCoroutine(FlashWhite(0f));
			StartCoroutine(FlashWhite(flashDelay));
			StartCoroutine(RollCamera());
			StartCoroutine(SetFieldOfView());
		}
	}

	private void DisableBaldiAnimators()
	{
		if (gameController == null || gameController.baldiScrpt == null)
		{
			return;
		}
		BaldiScript baldiScrpt = gameController.baldiScrpt;
		if (baldiScrpt.baldiAnimator != null)
		{
			baldiScrpt.baldiAnimator.enabled = false;
		}
		Animator[] componentsInChildren = baldiScrpt.GetComponentsInChildren<Animator>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].enabled = false;
			}
		}
	}

	private void ApplyFinaleBaldiChanges()
	{
		if (gameController == null || gameController.baldiScrpt == null)
		{
			return;
		}
		BaldiScript baldiScrpt = gameController.baldiScrpt;
		if (finaleBaldiSpeed > 0f)
		{
			baldiScrpt.speed = finaleBaldiSpeed;
		}
		if (finaleBaldiSprite != null)
		{
			SpriteRenderer componentInChildren = baldiScrpt.GetComponentInChildren<SpriteRenderer>();
			if (componentInChildren != null)
			{
				componentInChildren.sprite = finaleBaldiSprite;
			}
		}
	}

	private IEnumerator AnimateSceneAudioPitch()
	{
		if (finaleAudioSource == null)
		{
			yield break;
		}
		float startingPitch = finaleAudioSource.pitch;
		float duration = Mathf.Max(0f, finalePitchTransitionDuration);
		if (duration <= 0f)
		{
			finaleAudioSource.pitch = finalePitch;
			yield break;
		}
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.unscaledDeltaTime;
			float t = Mathf.Clamp01(elapsed / duration);
			if (finaleAudioSource != null)
			{
				finaleAudioSource.pitch = Mathf.Lerp(startingPitch, finalePitch, t);
			}
			yield return null;
		}
		if (finaleAudioSource != null)
		{
			finaleAudioSource.pitch = finalePitch;
		}
	}

	private void EnsureFlashImage()
	{
		if (flashImage != null && flashImage.rectTransform.lossyScale.sqrMagnitude < 0.001f)
		{
			flashImage = null;
		}
		if (flashImage == null)
		{
			GameObject gameObject = new GameObject("Spoop Flash Canvas", typeof(Canvas));
			Canvas component = gameObject.GetComponent<Canvas>();
			component.renderMode = RenderMode.ScreenSpaceOverlay;
			component.overrideSorting = true;
			component.sortingOrder = 32767;
			GameObject gameObject2 = new GameObject("Spoop Flash Image", typeof(RectTransform), typeof(Image));
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			flashImage = gameObject2.GetComponent<Image>();
		}
		RectTransform rectTransform = flashImage.rectTransform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		Color white = Color.white;
		white.a = 0f;
		flashImage.color = white;
		flashImage.raycastTarget = false;
		flashImage.enabled = false;
		Canvas canvas = flashImage.canvas;
		if (canvas != null)
		{
			canvas.overrideSorting = true;
			canvas.sortingOrder = 32767;
		}
	}

	private IEnumerator FlashWhite(float delay)
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, delay));
		flashImage.enabled = true;
		Color color = Color.white;
		color.a = 1f;
		flashImage.color = color;
		if (flashFadeDuration > 0f)
		{
			float elapsed = 0f;
			while (elapsed < flashFadeDuration)
			{
				elapsed += Time.unscaledDeltaTime;
				color.a = 1f - Mathf.Clamp01(elapsed / flashFadeDuration);
				flashImage.color = color;
				yield return null;
			}
		}
		color.a = 0f;
		flashImage.color = color;
		flashImage.enabled = false;
	}

	private IEnumerator ApplyBaldiSpeedBoost()
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, baldiSpeedDelay));
		if (gameController != null && gameController.baldiScrpt != null)
		{
			gameController.baldiScrpt.speed *= speedMultiplier;
		}
	}

	private IEnumerator ApplyPlayerSpeeds()
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, playerSpeedDelay));
		if (gameController != null && gameController.player != null)
		{
			gameController.player.walkSpeed = spoopWalkSpeed;
			gameController.player.runSpeed = spoopRunSpeed;
			gameController.player.slowSpeed = spoopSlowSpeed;
		}
	}

	private IEnumerator SetFieldOfView()
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, fieldOfViewDelay));
		if (gameController != null && gameController.playerCamera != null)
		{
			gameController.playerCamera.fieldOfView = spoopFieldOfView;
		}
	}

	private IEnumerator RollCamera()
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, cameraRollDelay));
		if (!(cameraScript == null))
		{
			float duration = Mathf.Max(0.01f, cameraRollDuration);
			float elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += Time.unscaledDeltaTime;
				float num = Mathf.Clamp01(elapsed / duration);
				float num2 = 1f - num;
				cameraScript.spoopRoll = Mathf.Sin(num * MathF.PI * 4f) * cameraRollAngle * num2;
				yield return null;
			}
			cameraScript.spoopRoll = 0f;
		}
	}
}
