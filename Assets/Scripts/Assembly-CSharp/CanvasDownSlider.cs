using System.Collections;
using UnityEngine;

public class CanvasDownSlider : MonoBehaviour
{
	public float delay = 2f;

	public float duration = 0.3f;

	public float moveDistance = 500f;

	private RectTransform rect;

	private Vector2 startPosition;

	private Vector2 targetPosition;

	private void Start()
	{
		rect = GetComponent<RectTransform>();
		startPosition = rect.anchoredPosition;
		targetPosition = startPosition + Vector2.down * moveDistance;
		StartCoroutine(SlideDown());
	}

	private IEnumerator SlideDown()
	{
		yield return new WaitForSeconds(delay);
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / duration;
			t = Mathf.SmoothStep(0f, 1f, t);
			rect.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
			yield return null;
		}
		rect.anchoredPosition = targetPosition;
	}
}
