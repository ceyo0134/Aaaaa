using System.Collections;
using UnityEngine;

public class spoopmodehudoynama : MonoBehaviour
{
	public const float StartDelay = 5f;

	public const float RotationDuration = 0.1f;

	public const float PauseDuration = 0.1f;

	public const float RotationAngle = 0.5f;

	private GameControllerScript gameController;

	private RectTransform[] hudItems;

	private Quaternion[] startingRotations;

	private bool animationStarted;

	private void Start()
	{
		gameController = Object.FindObjectOfType<GameControllerScript>();
		if (gameController == null || gameController.player == null || gameController.player.hud == null)
		{
			enabled = false;
			return;
		}
		Transform transform = gameController.player.hud.transform;
		int childCount = transform.childCount;
		if (childCount == 0)
		{
			enabled = false;
			return;
		}
		hudItems = new RectTransform[childCount];
		startingRotations = new Quaternion[childCount];
		for (int i = 0; i < childCount; i++)
		{
			hudItems[i] = transform.GetChild(i).GetComponent<RectTransform>();
			if (hudItems[i] != null)
			{
				startingRotations[i] = hudItems[i].localRotation;
			}
		}
	}

	private void Update()
	{
		if (!animationStarted && gameController != null && gameController.spoopMode)
		{
			animationStarted = true;
			StartCoroutine(AnimateHud());
		}
	}

	private IEnumerator AnimateHud()
	{
		yield return new WaitForSecondsRealtime(5f);
		while (true)
		{
			yield return RotateHudTo(-0.5f);
			yield return new WaitForSecondsRealtime(0.1f);
			yield return RotateHudTo(0.5f);
			yield return new WaitForSecondsRealtime(0.1f);
			yield return RotateHudTo(-0.5f);
			yield return new WaitForSecondsRealtime(0.1f);
		}
	}

	private IEnumerator RotateHudTo(float angle)
	{
		Quaternion[] from = new Quaternion[hudItems.Length];
		Quaternion[] to = new Quaternion[hudItems.Length];
		for (int i = 0; i < hudItems.Length; i++)
		{
			if (!(hudItems[i] == null))
			{
				from[i] = hudItems[i].localRotation;
				to[i] = startingRotations[i] * Quaternion.Euler(0f, 0f, angle);
			}
		}
		float elapsed = 0f;
		while (elapsed < 0.1f)
		{
			elapsed += Time.unscaledDeltaTime;
			float t = Mathf.Clamp01(elapsed / 0.1f);
			for (int j = 0; j < hudItems.Length; j++)
			{
				if (hudItems[j] != null)
				{
					hudItems[j].localRotation = Quaternion.Slerp(from[j], to[j], t);
				}
			}
			yield return null;
		}
		for (int k = 0; k < hudItems.Length; k++)
		{
			if (hudItems[k] != null)
			{
				hudItems[k].localRotation = to[k];
			}
		}
	}
}
