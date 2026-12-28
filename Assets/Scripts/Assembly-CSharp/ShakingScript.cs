using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ShakingScript : MonoBehaviour
{
	public float miktar = 12f;

	public float donmeDerecesi;

	public float hiz = 50f;

	public float yMiktari = 12f;

	private RectTransform rect;

	private Vector2 ilkPozisyon;

	private Quaternion ilkRotasyon;

	private float zaman;

	private float seed;

	private void Awake()
	{
		rect = GetComponent<RectTransform>();
		ilkPozisyon = rect.anchoredPosition;
		ilkRotasyon = rect.localRotation;
		seed = Random.value * 1000f;
	}

	private void LateUpdate()
	{
		zaman += Time.deltaTime;
		float y = zaman * hiz;
		float num = Noise(seed + 503.1f, y);
		float num2 = Noise(seed + 714.7f, y);
		float num3 = Noise(seed + 579.3f, y);
		rect.anchoredPosition = ilkPozisyon + new Vector2(num * miktar, num2 * yMiktari);
		rect.localRotation = ilkRotasyon * Quaternion.Euler(0f, 0f, num3 * donmeDerecesi);
	}

	private float Noise(float x, float y)
	{
		return Mathf.PerlinNoise(x, y) * 2f - 1f;
	}

	private void OnDisable()
	{
		if (!(rect == null))
		{
			rect.anchoredPosition = ilkPozisyon;
			rect.localRotation = ilkRotasyon;
		}
	}
}
