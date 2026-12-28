using System.Collections;
using UnityEngine;

public class FogEfektYonetici : MonoBehaviour
{
	[Header("Fog ve Etraf Renkleri")]
	public Color siyahFogRengi = Color.black;

	public Color beyazFogRengi = Color.white;

	public Color beyazEtrafRengi = Color.white;

	[Tooltip("Fog renk geçiş süresi (saniye)")]
	public float gecisSuresi = 1.5f;

	[Header("Chase Başlangıç ve Chase Music")]
	[Tooltip("Chase başlangıç ve chase music'in çaldığı AudioSource (boş bırakırsan sahnede otomatik arar)")]
	public AudioSource muzikKaynak;

	[Tooltip("Chase başlangıç klibi (varsa bu bitince asıl chase müziğine geçilir)")]
	public AudioClip chaseBaslangicKlibi;

	[Tooltip("Asıl chase music klibi (bu çalmaya başladığı an fog beyaz olur)")]
	public AudioClip chaseMusicKlibi;

	[Header("Fog Yoğunluğu (Opsiyonel)")]
	public bool fogAcilsin = true;

	[Range(0.001f, 0.25f)]
	public float aktifFogYogunlugu = 0.04f;

	[Header("Kırmızıya Dönmeyi Engelleme (İlk Çıkış Sonrası)")]
	public Light[] korunacakIsiklar;

	public Renderer[] korunacakRendererlar;

	[Header("İlk Çıkış Tetikleyicisi (Opsiyonel)")]
	public string cikisTagi = "Exit";

	public bool triggerIleIlkCikisAlgila = true;

	private bool baslangicCaldi;

	private bool chaseMuzigiBasladi;

	private bool ilkCikisAlindi;

	private Coroutine fogGecisRutini;

	private void Awake()
	{
		if (korunacakIsiklar == null || korunacakIsiklar.Length == 0)
		{
			korunacakIsiklar = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
		}
		if (muzikKaynak == null)
		{
			muzikKaynak = Object.FindFirstObjectByType<AudioSource>();
		}
	}

	private void Start()
	{
		RenderSettings.fog = fogAcilsin;
		RenderSettings.fogColor = siyahFogRengi;
		UygulaFogYogunlugu(aktifFogYogunlugu);
	}

	private void Update()
	{
		if (ilkCikisAlindi)
		{
			BeyazEtrafiKoru();
		}
		else
		{
			if (chaseMuzigiBasladi || !(muzikKaynak != null))
			{
				return;
			}
			if (chaseBaslangicKlibi != null && muzikKaynak.isPlaying && muzikKaynak.clip == chaseBaslangicKlibi)
			{
				baslangicCaldi = true;
			}
			if (chaseMusicKlibi != null && muzikKaynak.isPlaying && muzikKaynak.clip == chaseMusicKlibi)
			{
				ChaseMuzigiBasladi();
			}
			else if (baslangicCaldi && (!muzikKaynak.isPlaying || muzikKaynak.clip != chaseBaslangicKlibi))
			{
				if (chaseMusicKlibi != null && muzikKaynak.clip != chaseMusicKlibi)
				{
					muzikKaynak.clip = chaseMusicKlibi;
					muzikKaynak.loop = true;
					muzikKaynak.Play();
				}
				ChaseMuzigiBasladi();
			}
		}
	}

	public void ChaseMuzigiBasladi()
	{
		if (!ilkCikisAlindi && !chaseMuzigiBasladi)
		{
			chaseMuzigiBasladi = true;
			GecisBaslat(beyazFogRengi);
		}
	}

	public void IlkCikisAlindi()
	{
		if (!ilkCikisAlindi)
		{
			ilkCikisAlindi = true;
			BeyazEtrafiKoru();
			GecisBaslat(siyahFogRengi);
		}
	}

	private void GecisBaslat(Color hedefFogRengi)
	{
		if (fogGecisRutini != null)
		{
			StopCoroutine(fogGecisRutini);
		}
		fogGecisRutini = StartCoroutine(FogRengiGecisi(hedefFogRengi));
	}

	private IEnumerator FogRengiGecisi(Color hedefRenk)
	{
		RenderSettings.fog = true;
		Color baslangicRenk = RenderSettings.fogColor;
		float gecen = 0f;
		while (gecen < gecisSuresi)
		{
			gecen += Time.deltaTime;
			float t = Mathf.Clamp01(gecen / Mathf.Max(0.01f, gecisSuresi));
			RenderSettings.fogColor = Color.Lerp(baslangicRenk, hedefRenk, t);
			if (ilkCikisAlindi)
			{
				BeyazEtrafiKoru();
			}
			yield return null;
		}
		RenderSettings.fogColor = hedefRenk;
		if (ilkCikisAlindi)
		{
			BeyazEtrafiKoru();
		}
	}

	private void UygulaFogYogunlugu(float yogunluk)
	{
		if (RenderSettings.fogMode == FogMode.Exponential || RenderSettings.fogMode == FogMode.ExponentialSquared)
		{
			RenderSettings.fogDensity = yogunluk;
		}
	}

	private void BeyazEtrafiKoru()
	{
		RenderSettings.ambientLight = beyazEtrafRengi;
		if (korunacakIsiklar != null)
		{
			Light[] array = korunacakIsiklar;
			foreach (Light light in array)
			{
				if (light != null)
				{
					light.color = beyazEtrafRengi;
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
				renderer.sharedMaterial.color = beyazEtrafRengi;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (triggerIleIlkCikisAlgila && !string.IsNullOrEmpty(cikisTagi) && other.CompareTag(cikisTagi))
		{
			IlkCikisAlindi();
		}
	}
}
