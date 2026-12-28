using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShiftButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public Color normalColor = Color.white;

	public Color activeColor = Color.green;

	public static bool IsShiftActive;

	private Graphic buttonGraphic;

	private Vector3 originalScale;

	private Coroutine animCoroutine;

	private void Start()
	{
		originalScale = transform.localScale;
		buttonGraphic = GetComponent<Graphic>();
		UpdateVisuals();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		IsShiftActive = !IsShiftActive;
		UpdateVisuals();
		if (animCoroutine != null)
		{
			StopCoroutine(animCoroutine);
		}
		animCoroutine = StartCoroutine(PlayScaleAnimation(0.85f));
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (animCoroutine != null)
		{
			StopCoroutine(animCoroutine);
		}
		animCoroutine = StartCoroutine(PlayScaleAnimation(1f));
	}

	private void UpdateVisuals()
	{
		if (buttonGraphic != null)
		{
			buttonGraphic.color = (IsShiftActive ? activeColor : normalColor);
		}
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
