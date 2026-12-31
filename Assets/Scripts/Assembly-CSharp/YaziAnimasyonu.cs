using System.Collections;
using TMPro;
using UnityEngine;

public class YaziAnimasyonu : MonoBehaviour
{
	[Header("Ses Ayarları")]
	public AudioSource audioSource;

	public AudioClip ses;

	[Header("Patlama / Yaylanma (Scale) Ayarları")]
	public float acilmaSuresi = 0.25f;

	public Vector3 baslangicBoyutu = new Vector3(0.15f, 1.8f, 1f);

	[Header("Sallanma ve Süre Ayarları")]
	public float ekrandaKalmaSuresi = 2f;

	public float sallanmaMiktari = 8f;

	[Header("Fade (Kaybolma) Ayarları")]
	public float kaybolmaSuresi = 0.8f;

	private RectTransform rectTransform;

	private Vector3 baslangicPozisyonu;

	private TMP_Text tmpYazi;

	private Vector3 hedefBoyut = Vector3.one;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		if (rectTransform != null)
		{
			baslangicPozisyonu = rectTransform.anchoredPosition;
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
			rectTransform.localScale = baslangicBoyutu;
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
		StopAllCoroutines();
		StartCoroutine(TamPaketAnimasyon());
	}

	private IEnumerator TamPaketAnimasyon()
	{
		float gecenSure = 0f;
		while (gecenSure < acilmaSuresi)
		{
			gecenSure += Time.deltaTime;
			float num = Mathf.Clamp01(gecenSure / acilmaSuresi);
			float num2 = 1.70158f;
			float num3 = num2 + 1f;
			float t = 1f + num3 * Mathf.Pow(num - 1f, 3f) + num2 * Mathf.Pow(num - 1f, 2f);
			if (rectTransform != null)
			{
				rectTransform.localScale = Vector3.LerpUnclamped(baslangicBoyutu, hedefBoyut, t);
				float x = Random.Range(-1f, 1f) * sallanmaMiktari;
				float y = Random.Range(-1f, 1f) * sallanmaMiktari;
				rectTransform.anchoredPosition = baslangicPozisyonu + new Vector3(x, y, 0f);
			}
			yield return null;
		}
		gecenSure = 0f;
		while (gecenSure < ekrandaKalmaSuresi)
		{
			gecenSure += Time.deltaTime;
			if (rectTransform != null)
			{
				rectTransform.localScale = hedefBoyut;
				float x2 = Random.Range(-1f, 1f) * sallanmaMiktari;
				float y2 = Random.Range(-1f, 1f) * sallanmaMiktari;
				rectTransform.anchoredPosition = baslangicPozisyonu + new Vector3(x2, y2, 0f);
			}
			yield return null;
		}
		gecenSure = 0f;
		while (gecenSure < kaybolmaSuresi)
		{
			gecenSure += Time.deltaTime;
			float a = Mathf.Lerp(1f, 0f, gecenSure / kaybolmaSuresi);
			if (rectTransform != null)
			{
				rectTransform.localScale = hedefBoyut;
				float x3 = Random.Range(-1f, 1f) * sallanmaMiktari;
				float y3 = Random.Range(-1f, 1f) * sallanmaMiktari;
				rectTransform.anchoredPosition = baslangicPozisyonu + new Vector3(x3, y3, 0f);
			}
			if (tmpYazi != null)
			{
				Color color = tmpYazi.color;
				color.a = a;
				tmpYazi.color = color;
			}
			yield return null;
		}
		if (rectTransform != null)
		{
			rectTransform.anchoredPosition = baslangicPozisyonu;
			rectTransform.localScale = hedefBoyut;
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
