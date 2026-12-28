using System.Collections;
using TMPro;
using UnityEngine;

public class YaziEfekti : MonoBehaviour
{
	[Header("Ses Ayarları")]
	public AudioSource audioSource;

	public AudioClip ses;

	[Header("Sallanma Ayarları")]
	public float sallanmaSuresi = 3f;

	public float sallanmaMiktari = 10f;

	[Header("Fade (Kaybolma) Ayarları")]
	public float kaybolmaSuresi = 1f;

	private RectTransform rectTransform;

	private Vector3 baslangicPozisyonu;

	private TMP_Text tmpYazi;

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
		StartCoroutine(SallanVeKaybol());
	}

	private IEnumerator SallanVeKaybol()
	{
		float gecenSure = 0f;
		while (gecenSure < sallanmaSuresi)
		{
			gecenSure += Time.deltaTime;
			if (rectTransform != null)
			{
				float x = Random.Range(-1f, 1f) * sallanmaMiktari;
				float y = Random.Range(-1f, 1f) * sallanmaMiktari;
				rectTransform.anchoredPosition = baslangicPozisyonu + new Vector3(x, y, 0f);
			}
			yield return null;
		}
		if (rectTransform != null)
		{
			rectTransform.anchoredPosition = baslangicPozisyonu;
		}
		float fadeSure = 0f;
		while (fadeSure < kaybolmaSuresi)
		{
			fadeSure += Time.deltaTime;
			float a = Mathf.Lerp(1f, 0f, fadeSure / kaybolmaSuresi);
			if (tmpYazi != null)
			{
				Color color = tmpYazi.color;
				color.a = a;
				tmpYazi.color = color;
			}
			yield return null;
		}
		base.gameObject.SetActive(value: false);
	}
}
