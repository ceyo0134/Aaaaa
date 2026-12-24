using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class UITextShake : MonoBehaviour
{
	[Header("Sallanma Ayarları")]
	public float shakeAmount = 2f;

	public float shakeSpeed = 35f;

	private RectTransform rectTransform;

	private Vector2 originalPos;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		originalPos = rectTransform.anchoredPosition;
	}

	private void OnEnable()
	{
		originalPos = rectTransform.anchoredPosition;
	}

	private void Update()
	{
		float x = Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f;
		float y = Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f;
		rectTransform.anchoredPosition = originalPos + new Vector2(x, y) * shakeAmount;
	}

	private void OnDisable()
	{
		rectTransform.anchoredPosition = originalPos;
	}
}
