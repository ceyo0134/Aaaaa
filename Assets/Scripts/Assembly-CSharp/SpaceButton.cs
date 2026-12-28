using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpaceButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public static bool IsLookingBehind;

	private Vector3 originalScale;

	private Coroutine animCoroutine;

	private void Start()
	{
		originalScale = transform.localScale;
	}

	private void OnDisable()
	{
		IsLookingBehind = false;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		IsLookingBehind = true;
		if (animCoroutine != null)
		{
			StopCoroutine(animCoroutine);
		}
		animCoroutine = StartCoroutine(PlayScaleAnimation(0.85f));
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		IsLookingBehind = false;
		if (animCoroutine != null)
		{
			StopCoroutine(animCoroutine);
		}
		animCoroutine = StartCoroutine(PlayScaleAnimation(1f));
	}

	private IEnumerator PlayScaleAnimation(float targetScaleFactor)
	{
		float duration = 0.05f;
		float elapsed = 0f;
		Vector3 initialScale = transform.localScale;
		Vector3 targetScale = originalScale * targetScaleFactor;
		while (elapsed < duration)
		{
			elapsed += Time.unscaledDeltaTime;
			transform.localScale = Vector3.Lerp(initialScale, targetScale, elapsed / duration);
			yield return null;
		}
		transform.localScale = targetScale;
	}
}
