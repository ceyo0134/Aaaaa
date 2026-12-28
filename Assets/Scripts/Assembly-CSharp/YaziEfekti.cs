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

	[Tooltip("Titreme hızı (Perlin Noise kullanıldığında etkilidir)")]
	public float titremeHizi = 35f;

	[Tooltip("True ise daha akıcı/organik titrer, False ise saf rastgele titrer")]
	public bool akiciTitreme = true;

	[Tooltip("Solarken titreme şiddeti ne kadar azalsın? (1 = aynı şiddet, 0.5 = yarı yarıya)")]
	[Range(0f, 1f)]
	public float solarkenTitremeCarpani = 0.7f;

	[Header("Fade (Kaybolma) Ayarları")]
	public float kaybolmaSuresi = 1f;

	private RectTransform rectTransform;

	private Vector3 baslangicPozisyonu;

	private TMP_Text tmpYazi;

	private float noiseSeedX;

	private float noiseSeedY;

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
		noiseSeedX = Random.Range(0f, 1000f);
		noiseSeedY = Random.Range(0f, 1000f);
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
		noiseSeedX = Random.Range(0f, 1000f);
		noiseSeedY = Random.Range(0f, 1000f);
		StopAllCoroutines();
		StartCoroutine(SallanVeKaybol());
	}

	private IEnumerator SallanVeKaybol()
	{
		float gecenSure = 0f;
		float toplamSure = sallanmaSuresi + kaybolmaSuresi;
		while (gecenSure < toplamSure)
		{
			gecenSure += Time.deltaTime;
			float num = 1f;
			if (gecenSure > sallanmaSuresi && kaybolmaSuresi > 0f)
			{
				float t = Mathf.Clamp01((gecenSure - sallanmaSuresi) / kaybolmaSuresi);
				if (tmpYazi != null)
				{
					Color color = tmpYazi.color;
					color.a = Mathf.Lerp(1f, 0f, t);
					tmpYazi.color = color;
				}
				num = Mathf.Lerp(1f, solarkenTitremeCarpani, t);
			}
			if (rectTransform != null)
			{
				Vector2 vector = TitremeOfsetiHesapla(gecenSure) * num;
				rectTransform.anchoredPosition = baslangicPozisyonu + new Vector3(vector.x, vector.y, 0f);
			}
			yield return null;
		}
		if (rectTransform != null)
		{
			rectTransform.anchoredPosition = baslangicPozisyonu;
		}
		if (tmpYazi != null)
		{
			Color color2 = tmpYazi.color;
			color2.a = 0f;
			tmpYazi.color = color2;
		}
		gameObject.SetActive(value: false);
	}

	private Vector2 TitremeOfsetiHesapla(float zaman)
	{
		if (akiciTitreme)
		{
			float num = zaman * titremeHizi;
			float x = (Mathf.PerlinNoise(noiseSeedX + num, noiseSeedX) * 2f - 1f) * sallanmaMiktari;
			float y = (Mathf.PerlinNoise(noiseSeedY, noiseSeedY + num) * 2f - 1f) * sallanmaMiktari;
			return new Vector2(x, y);
		}
		float x2 = Random.Range(-1f, 1f) * sallanmaMiktari;
		float y2 = Random.Range(-1f, 1f) * sallanmaMiktari;
		return new Vector2(x2, y2);
	}
}
