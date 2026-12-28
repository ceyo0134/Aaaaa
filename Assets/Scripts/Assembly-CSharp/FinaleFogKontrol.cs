using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

public class FinaleFogKontrol : MonoBehaviour
{
	[Header("Renk ve Fog Ayarları")]
	[Tooltip("Etrafın kalacağı beyaz renk")]
	public Color beyazRenk = Color.white;

	[Tooltip("İlk çıkış alındığında fog'un döneceği siyah renk")]
	public Color siyahFogRengi = Color.black;

	[Tooltip("Fog'un beyazdan siyaha geçiş süresi (saniye)")]
	public float gecisSuresi = 1.5f;

	[Tooltip("Geçiş sırasında fog'un açık kalmasını sağlar")]
	public bool fogAcilsin = true;

	[Range(0.001f, 0.25f)]
	public float hedefFogYogunlugu = 0.04f;

	[Tooltip("İlk çıkış alındıktan sonra fog rengini sürekli siyah olarak korur")]
	public bool siyahFoguKilitle = true;

	[Header("Kırmızı Işık/Renk Engelleme")]
	[Tooltip("Kırmızıya dönmesini istemediğin ışıklar")]
	public Light[] korunacakIsiklar;

	[Tooltip("Kırmızıya dönmesini istemediğin materyaller veya objelerin Renderer'ları")]
	public Renderer[] korunacakRendererlar;

	[Header("İlk Çıkış Algılama")]
	[Tooltip("Tüm defterler toplandığında otomatik hazırlık yapmak için GameController referansı")]
	public MonoBehaviour gameController;

	[Tooltip("İlk çıkış tetikleyicisinin tag'i")]
	public string cikisTagi = "Exit";

	[Tooltip("Çıkış objelerini buraya sürükleyebilirsin (oyuncu yaklaşınca veya tetiklenince algılar)")]
	public Transform[] cikisObjeleri;

	public Transform oyuncu;

	public float cikisYakinlikMesafesi = 3f;

	public bool triggerIleIlkCikisAlgila = true;

	public bool collisionIleIlkCikisAlgila = true;

	private bool tumDefterlerToplandı;

	private bool ilkCikisAlindi;

	private bool fogSiyahaGecti;

	private Coroutine fogGecisCoroutine;

	private void Awake()
	{
		if (korunacakIsiklar == null || korunacakIsiklar.Length == 0)
		{
			korunacakIsiklar = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
		}
		if (oyuncu == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				oyuncu = gameObject.transform;
			}
		}
	}

	private void Start()
	{
		RenderSettings.fog = fogAcilsin;
		BeyazEtrafiKoru();
	}

	private void Update()
	{
		if (!tumDefterlerToplandı && gameController != null && KontrolEtTumDefterlerToplandıMi(gameController))
		{
			TumDefterlerToplandiginda();
		}
		if (!ilkCikisAlindi && oyuncu != null && cikisObjeleri != null && cikisYakinlikMesafesi > 0f)
		{
			Transform[] array = cikisObjeleri;
			foreach (Transform transform in array)
			{
				if (transform != null && Vector3.Distance(oyuncu.position, transform.position) <= cikisYakinlikMesafesi)
				{
					IlkCikisAlindiginda();
					break;
				}
			}
		}
		if (ilkCikisAlindi)
		{
			BeyazEtrafiKoru();
			if (siyahFoguKilitle && fogSiyahaGecti)
			{
				RenderSettings.fog = true;
				RenderSettings.fogColor = siyahFogRengi;
			}
		}
	}

	public void TumDefterlerToplandiginda()
	{
		if (!tumDefterlerToplandı)
		{
			tumDefterlerToplandı = true;
			BeyazEtrafiKoru();
		}
	}

	public void IlkCikisAlindiginda()
	{
		tumDefterlerToplandı = true;
		if (!ilkCikisAlindi)
		{
			ilkCikisAlindi = true;
			BeyazEtrafiKoru();
			if (fogGecisCoroutine != null)
			{
				StopCoroutine(fogGecisCoroutine);
			}
			fogGecisCoroutine = StartCoroutine(FogBeyazdanSiyahaGecis());
		}
	}

	private IEnumerator FogBeyazdanSiyahaGecis()
	{
		RenderSettings.fog = true;
		Color baslangicRengi = RenderSettings.fogColor;
		float baslangicYogunlugu = RenderSettings.fogDensity;
		float gecenSure = 0f;
		while (gecenSure < gecisSuresi)
		{
			gecenSure += Time.deltaTime;
			float t = Mathf.Clamp01(gecenSure / Mathf.Max(0.01f, gecisSuresi));
			RenderSettings.fogColor = Color.Lerp(baslangicRengi, siyahFogRengi, t);
			if (RenderSettings.fogMode == FogMode.Exponential || RenderSettings.fogMode == FogMode.ExponentialSquared)
			{
				RenderSettings.fogDensity = Mathf.Lerp(baslangicYogunlugu, hedefFogYogunlugu, t);
			}
			BeyazEtrafiKoru();
			yield return null;
		}
		RenderSettings.fogColor = siyahFogRengi;
		if (RenderSettings.fogMode == FogMode.Exponential || RenderSettings.fogMode == FogMode.ExponentialSquared)
		{
			RenderSettings.fogDensity = hedefFogYogunlugu;
		}
		fogSiyahaGecti = true;
		BeyazEtrafiKoru();
	}

	private void BeyazEtrafiKoru()
	{
		RenderSettings.ambientLight = beyazRenk;
		if (korunacakIsiklar != null)
		{
			Light[] array = korunacakIsiklar;
			foreach (Light light in array)
			{
				if (light != null)
				{
					light.color = beyazRenk;
				}
			}
		}
		if (korunacakRendererlar == null)
		{
			return;
		}
		Renderer[] array2 = korunacakRendererlar;
		foreach (Renderer renderer in array2)
		{
			if (renderer != null && renderer.sharedMaterial != null && renderer.sharedMaterial.HasProperty("_Color"))
			{
				renderer.sharedMaterial.color = beyazRenk;
			}
		}
	}

	private bool KontrolEtTumDefterlerToplandıMi(MonoBehaviour controller)
	{
		// Oyunda maxNotebooks alani yok; her karede arama yapmadan ayni sonucu ver.
		return false;
	}

	private void CikisKontrolEt(Transform obj)
	{
		if (obj == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(cikisTagi) && obj.CompareTag(cikisTagi))
		{
			IlkCikisAlindiginda();
		}
		else
		{
			if (cikisObjeleri == null)
			{
				return;
			}
			Transform[] array = cikisObjeleri;
			foreach (Transform transform in array)
			{
				if (transform == obj || (transform != null && obj.IsChildOf(transform)))
				{
					IlkCikisAlindiginda();
					break;
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (triggerIleIlkCikisAlgila)
		{
			CikisKontrolEt(other.transform);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collisionIleIlkCikisAlgila)
		{
			CikisKontrolEt(collision.transform);
		}
	}
}
