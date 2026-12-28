using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraSequenceMove : MonoBehaviour
{
	private enum Asama
	{
		Ileri = 0,
		Donus = 1,
		GeriIleri = 2,
		CanvasBekleniyor = 3,
		Bitti = 4,
		SesBekleniyor = 5,
		GecisBekleniyor = 6
	}

	[Header("Hareket Ayarları")]
	public float ileriMesafe = 10f;

	public float hiz = 3f;

	[Header("Ses Ayarları")]
	public GameObject baldi;

	private AudioSource baldiSes;

	private bool sesCalindi;

	[Header("UI Ayarları")]
	public GameObject uiCanvas;

	private bool uiAcildi;

	[Header("Sahne Geçişi")]
	public float gecisBeklemeSuresi = 1.5f;

	private float bekleZamani;

	[Header("Canvas Bekleme")]
	public float canvasBeklemeSuresi = 0.5f;

	private Asama asama;

	private Vector3 baslangicPozisyon;

	private Vector3 hedefPozisyon;

	private Quaternion baslangicRotasyon;

	private Quaternion hedefRotasyon;

	private float donusSuresi = 0.3f;

	private float donusZamani;

	private void Start()
	{
		baslangicPozisyon = transform.position;
		hedefPozisyon = baslangicPozisyon + transform.forward * ileriMesafe;
		if (baldi != null)
		{
			baldiSes = baldi.GetComponent<AudioSource>();
		}
	}

	private void Update()
	{
		switch (asama)
		{
		case Asama.Ileri:
			transform.position = Vector3.MoveTowards(transform.position, hedefPozisyon, hiz * Time.deltaTime);
			if (Vector3.Distance(transform.position, hedefPozisyon) < 0.01f)
			{
				baslangicRotasyon = transform.rotation;
				hedefRotasyon = baslangicRotasyon * Quaternion.Euler(0f, 180f, 0f);
				donusZamani = 0f;
				asama = Asama.Donus;
			}
			break;
		case Asama.Donus:
		{
			donusZamani += Time.deltaTime;
			float num = Mathf.Clamp01(donusZamani / donusSuresi);
			transform.rotation = Quaternion.Slerp(baslangicRotasyon, hedefRotasyon, num);
			if (num >= 1f)
			{
				baslangicPozisyon = transform.position;
				hedefPozisyon = baslangicPozisyon + transform.forward * (ileriMesafe * 0.65f);
				asama = Asama.GeriIleri;
			}
			break;
		}
		case Asama.GeriIleri:
			transform.position = Vector3.MoveTowards(transform.position, hedefPozisyon, hiz * Time.deltaTime);
			if (Vector3.Distance(transform.position, hedefPozisyon) < 0.01f)
			{
				bekleZamani = 0f;
				asama = Asama.CanvasBekleniyor;
			}
			break;
		case Asama.CanvasBekleniyor:
			bekleZamani += Time.deltaTime;
			if (bekleZamani >= canvasBeklemeSuresi)
			{
				asama = Asama.Bitti;
			}
			break;
		case Asama.Bitti:
			if (!sesCalindi)
			{
				if (baldiSes != null)
				{
					baldiSes.Play();
				}
				if (uiCanvas != null && !uiAcildi)
				{
					uiCanvas.SetActive(value: true);
					uiAcildi = true;
				}
				sesCalindi = true;
			}
			asama = Asama.SesBekleniyor;
			break;
		case Asama.SesBekleniyor:
			if (baldiSes == null || !baldiSes.isPlaying)
			{
				bekleZamani = 0f;
				asama = Asama.GecisBekleniyor;
			}
			break;
		case Asama.GecisBekleniyor:
			bekleZamani += Time.deltaTime;
			if (bekleZamani >= gecisBeklemeSuresi)
			{
				SceneManager.LoadScene("MainMenu");
			}
			break;
		}
	}
}
