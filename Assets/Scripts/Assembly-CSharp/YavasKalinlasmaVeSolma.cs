using System.Collections;
using TMPro;
using UnityEngine;

public class YavasKalinlasmaVeSolma : MonoBehaviour
{
	[Header("Ses Ayarları")]
	public AudioSource audioSource;

	public AudioClip ses;

	[Header("Animasyon Ayarları")]
	public float animasyonSuresi = 1.5f;

	public float hedefKalinlikX = 2f;

	private RectTransform rectTransform;

	private Vector3 baslangicScale;

	private TMP_Text tmpYazi;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		if (rectTransform != null)
		{
			baslangicScale = rectTransform.localScale;
		}
		tmpYazi = GetComponent<TMP_Text>();
	}

	private void OnEnable()
	{
		if (rectTransform != null)
		{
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
		StartCoroutine(KalinlasVeSolCoroutine());
	}

	private IEnumerator KalinlasVeSolCoroutine()
	{
		float gecenSure = 0f;
		Vector3 basScale = ((rectTransform != null) ? rectTransform.localScale : Vector3.one);
		Vector3 hedefScale = new Vector3(basScale.x * hedefKalinlikX, basScale.y, basScale.z);
		Color basRengi = ((tmpYazi != null) ? tmpYazi.color : Color.white);
		while (gecenSure < animasyonSuresi)
		{
			gecenSure += Time.deltaTime;
			float t = Mathf.Clamp01(gecenSure / animasyonSuresi);
			float t2 = Mathf.SmoothStep(0f, 1f, t);
			if (rectTransform != null)
			{
				rectTransform.localScale = Vector3.Lerp(basScale, hedefScale, t2);
			}
			if (tmpYazi != null)
			{
				Color color = basRengi;
				color.a = Mathf.Lerp(1f, 0f, t);
				tmpYazi.color = color;
			}
			yield return null;
		}
		if (rectTransform != null)
		{
			rectTransform.localScale = hedefScale;
		}
		if (tmpYazi != null)
		{
			Color color2 = basRengi;
			color2.a = 0f;
			tmpYazi.color = color2;
		}
		gameObject.SetActive(false);
	}
}
