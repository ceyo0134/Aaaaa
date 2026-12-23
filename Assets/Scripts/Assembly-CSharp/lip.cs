using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class lip : MonoBehaviour
{
	[Header("Ses Kaynağı")]
	[Tooltip("Sesi takip edilecek AudioSource objesini buraya sürükle")]
	public AudioSource secilenAudioSource;

	[Header("Sprite Ayarları")]
	[Tooltip("Sessizden yüksek sese doğru sırala (örn: 0 = kapalı, 1 = hafif açık, 2 = açık)")]
	public List<Sprite> secilenSpritelar = new List<Sprite>();

	[Tooltip("Ses şiddeti çarpanı (hassasiyeti ayarlamak için)")]
	public float hassasiyet = 15f;

	[Tooltip("Sprite değişim yumuşatma hızı")]
	public float gecisHizi = 12f;

	[Header("İsteğe Bağlı Pozisyon Hareketi")]
	public bool pozisyonHareketiAktif;

	public Vector2 hareketMesafesi = new Vector2(0f, 0.08f);

	private SpriteRenderer spriteRenderer;

	private float[] sampleData = new float[256];

	private float mevcutSeviye;

	private Vector3 baslangicPozisyonu;

	private void Start()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();
		baslangicPozisyonu = base.transform.localPosition;
		if (secilenAudioSource == null)
		{
			secilenAudioSource = GetComponent<AudioSource>();
		}
	}

	private void Update()
	{
		float b = 0f;
		if (secilenAudioSource != null && secilenAudioSource.isPlaying && secilenSpritelar.Count > 0)
		{
			secilenAudioSource.GetOutputData(sampleData, 0);
			float num = 0f;
			for (int i = 0; i < sampleData.Length; i++)
			{
				num += Mathf.Abs(sampleData[i]);
			}
			b = Mathf.Clamp01(num / (float)sampleData.Length * hassasiyet);
		}
		mevcutSeviye = Mathf.Lerp(mevcutSeviye, b, Time.deltaTime * gecisHizi);
		if (secilenSpritelar.Count > 0)
		{
			int index = Mathf.Clamp(Mathf.FloorToInt(mevcutSeviye * (float)secilenSpritelar.Count), 0, secilenSpritelar.Count - 1);
			if (secilenSpritelar[index] != null)
			{
				spriteRenderer.sprite = secilenSpritelar[index];
			}
		}
		if (pozisyonHareketiAktif)
		{
			Vector3 vector = new Vector3(hareketMesafesi.x * mevcutSeviye, hareketMesafesi.y * mevcutSeviye, 0f);
			base.transform.localPosition = baslangicPozisyonu + vector;
		}
	}

	public void AudioSourceDegistir(AudioSource yeniKaynak)
	{
		secilenAudioSource = yeniKaynak;
	}
}
