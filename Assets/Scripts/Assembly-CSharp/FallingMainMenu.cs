using System.Collections;
using TMPro;
using UnityEngine;

public class FallingMainMenu : MonoBehaviour
{
	[Header("Düşecek Objeler")]
	[Tooltip("Düşecek beyaz ekran / panel objesi. Boşsa bu objenin RectTransform'unu alır.")]
	public RectTransform beyazEkran;

	[Tooltip("Birlikte düşecek Text (TMP) objesi (ayrı obje ise hareket ettirir, alt objeyse zaten birlikte düşer).")]
	public TMP_Text text;

	[Header("Fizik / Düşüş Ayarları")]
	public bool baslangictaOtomatikCalistir = true;

	[Tooltip("Ekranda durma süresi (saniye).")]
	public float beklemeSuresi = 0.35f;

	[Tooltip("Düşmeye başlarken ilk hız (px/sn).")]
	public float baslangicHizi = 260f;

	[Tooltip("Videodaki gibi hızlanarak düşme ivmesi.")]
	public float dususIvmesi = 4800f;

	[Tooltip("Aşağı doğru ineceği mesafe.")]
	public float dususMesafesi = 1600f;

	[Tooltip("Düşüş bittikten sonra objeleri kapatır.")]
	public bool bitinceKapat = true;

	private Vector2 ekranIlkKonum;

	private RectTransform yaziRect;

	private Vector2 yaziIlkKonum;

	private bool ayriYaziHareketEtsin;

	private Coroutine aktifCoroutine;

	private void Awake()
	{
		if (beyazEkran == null)
		{
			beyazEkran = GetComponent<RectTransform>();
		}
		if (beyazEkran != null)
		{
			ekranIlkKonum = beyazEkran.anchoredPosition;
		}
		if (text != null)
		{
			yaziRect = text.rectTransform;
			if (yaziRect != null && yaziRect != beyazEkran)
			{
				ayriYaziHareketEtsin = !yaziRect.IsChildOf(beyazEkran);
				yaziIlkKonum = yaziRect.anchoredPosition;
			}
		}
	}

	private void Start()
	{
		if (baslangictaOtomatikCalistir)
		{
			Calistir();
			return;
		}
		if (beyazEkran != null)
		{
			beyazEkran.gameObject.SetActive(value: false);
		}
		if (yaziRect != null && yaziRect != beyazEkran)
		{
			yaziRect.gameObject.SetActive(value: false);
		}
	}

	public void Calistir()
	{
		if (!(beyazEkran == null))
		{
			if (aktifCoroutine != null)
			{
				StopCoroutine(aktifCoroutine);
			}
			aktifCoroutine = StartCoroutine(DususAkisi());
		}
	}

	private IEnumerator DususAkisi()
	{
		beyazEkran.gameObject.SetActive(value: true);
		beyazEkran.anchoredPosition = ekranIlkKonum;
		if (yaziRect != null && yaziRect != beyazEkran)
		{
			yaziRect.gameObject.SetActive(value: true);
			if (ayriYaziHareketEtsin)
			{
				yaziRect.anchoredPosition = yaziIlkKonum;
			}
		}
		if (beklemeSuresi > 0f)
		{
			yield return new WaitForSecondsRealtime(beklemeSuresi);
		}
		float hizY = baslangicHizi;
		float katEdilen = 0f;
		while (katEdilen < dususMesafesi)
		{
			float num = Time.unscaledDeltaTime;
			if (num > 0.05f)
			{
				num = 0.05f;
			}
			hizY += dususIvmesi * num;
			float num2 = hizY * num;
			katEdilen += num2;
			Vector2 anchoredPosition = beyazEkran.anchoredPosition;
			anchoredPosition.y -= num2;
			beyazEkran.anchoredPosition = anchoredPosition;
			if (ayriYaziHareketEtsin && yaziRect != null)
			{
				Vector2 anchoredPosition2 = yaziRect.anchoredPosition;
				anchoredPosition2.y -= num2;
				yaziRect.anchoredPosition = anchoredPosition2;
			}
			yield return null;
		}
		if (bitinceKapat)
		{
			beyazEkran.gameObject.SetActive(value: false);
			if (yaziRect != null && yaziRect != beyazEkran)
			{
				yaziRect.gameObject.SetActive(value: false);
			}
		}
		aktifCoroutine = null;
	}
}
