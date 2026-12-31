using System.Collections;
using TMPro;
using UnityEngine;

public class OzelYaziEfekti : MonoBehaviour
{
	[Header("Ses Ayarları")]
	public AudioSource audioSource;

	public AudioClip ses;

	[Header("Animasyon Ayarları")]
	public float uzamaSuresi = 0.25f;

	public float sallanmaMiktari = 6f;

	public float hedefUzamaY = 2.2f;

	public float sagaFirlamaHizi = 1400f;

	public float kaybolmaSuresi = 0.4f;

	private RectTransform rectTransform;

	private Vector2 baslangicPozisyonu;

	private Vector3 baslangicScale;

	private TMP_Text tmpYazi;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		if (rectTransform != null)
		{
			baslangicPozisyonu = rectTransform.anchoredPosition;
			baslangicScale = rectTransform.localScale;
		}
		tmpYazi = GetComponent<TMP_Text>();
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
		}
	}

	private void OnEnable()
	{
		if (rectTransform != null)
		{
			rectTransform.anchoredPosition = baslangicPozisyonu;
			rectTransform.localScale = baslangicScale;
		}
		if (tmpYazi != null)
		{
			Color color = tmpYazi.color;
			color.a = 1f;
			tmpYazi.color = color;
		}
		if (audioSource != null && ses != null)
		{
			audioSource.PlayOneShot(ses);
		}
		StartCoroutine(NetYaziAnimasyonu());
	}

	private IEnumerator NetYaziAnimasyonu()
	{
		float gecenSure = 0f;
		while (gecenSure < uzamaSuresi)
		{
			gecenSure += Time.deltaTime;
			float t = Mathf.Clamp01(gecenSure / uzamaSuresi);
			if (rectTransform != null)
			{
				float x = Random.Range(-1f, 1f) * sallanmaMiktari;
				float y = Random.Range(-1f, 1f) * sallanmaMiktari;
				rectTransform.anchoredPosition = baslangicPozisyonu + new Vector2(x, y);
				float y2 = Mathf.Lerp(baslangicScale.y, baslangicScale.y * hedefUzamaY, t);
				rectTransform.localScale = new Vector3(baslangicScale.x, y2, baslangicScale.z);
			}
			yield return null;
		}
		float firlamaGecen = 0f;
		Vector2 anlikPos = ((rectTransform != null) ? rectTransform.anchoredPosition : baslangicPozisyonu);
		while (firlamaGecen < kaybolmaSuresi)
		{
			firlamaGecen += Time.deltaTime;
			float num = firlamaGecen / kaybolmaSuresi;
			if (rectTransform != null)
			{
				float x2 = anlikPos.x + num * sagaFirlamaHizi;
				rectTransform.anchoredPosition = new Vector2(x2, anlikPos.y);
			}
			if (tmpYazi != null)
			{
				Color color = tmpYazi.color;
				color.a = Mathf.Lerp(1f, 0f, num);
				tmpYazi.color = color;
			}
			yield return null;
		}
		if (rectTransform != null)
		{
			rectTransform.anchoredPosition = baslangicPozisyonu;
			rectTransform.localScale = baslangicScale;
		}
		if (tmpYazi != null)
		{
			Color color2 = tmpYazi.color;
			color2.a = 0f;
			tmpYazi.color = color2;
		}
		gameObject.SetActive(false);
	}
}
