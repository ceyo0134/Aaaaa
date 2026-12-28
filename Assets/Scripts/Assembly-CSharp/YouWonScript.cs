using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
	[Header("Sahne ve Zaman")]
	public float menuGecisSuresi = 10f;

	public string anaMenuSahneAdi = "MainMenu";

	public bool zamanlayiciCanvasAcilincaBaslasin = true;

	[Header("1. Animator")]
	public Animator girisAnimator;

	public string girisStateAdi = "";

	public float yedekAnimatorSuresi = 2f;

	[Header("2. Bunun Tadına Bak Sesi")]
	public AudioSource bununTadinaBakSource;

	public AudioClip bununTadinaBakClip;

	[Range(0f, 3f)]
	public float sesSeviyesi = 1f;

	[Header("3. Canvas ve Müzik")]
	public GameObject sonucCanvas;

	public AudioSource muzikSource;

	public AudioClip sonucMuzigi;

	public bool muzikDongudeOlsun = true;

	private float kalanSure;

	private bool sayacAktif;

	private void Awake()
	{
		Time.timeScale = 1f;
		if (sonucCanvas != null)
		{
			sonucCanvas.SetActive(value: false);
		}
	}

	private void Start()
	{
		kalanSure = menuGecisSuresi;
		sayacAktif = !zamanlayiciCanvasAcilincaBaslasin;
		StartCoroutine(BitisAkisi());
	}

	private void Update()
	{
		if (sayacAktif)
		{
			kalanSure -= Time.unscaledDeltaTime;
			if (kalanSure <= 0f)
			{
				Time.timeScale = 1f;
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				SceneManager.LoadScene(anaMenuSahneAdi);
			}
		}
	}

	private IEnumerator BitisAkisi()
	{
		if (girisAnimator != null)
		{
			yield return null;
			float gecenSure = 0f;
			while (girisAnimator != null && girisAnimator.enabled)
			{
				AnimatorStateInfo currentAnimatorStateInfo = girisAnimator.GetCurrentAnimatorStateInfo(0);
				bool num = string.IsNullOrEmpty(girisStateAdi) || currentAnimatorStateInfo.IsName(girisStateAdi);
				bool flag = !girisAnimator.IsInTransition(0);
				if (num && flag && !currentAnimatorStateInfo.loop && currentAnimatorStateInfo.normalizedTime >= 1f)
				{
					break;
				}
				gecenSure += Time.unscaledDeltaTime;
				if (string.IsNullOrEmpty(girisStateAdi) && currentAnimatorStateInfo.loop && gecenSure >= yedekAnimatorSuresi)
				{
					break;
				}
				yield return null;
			}
		}
		if (bununTadinaBakSource != null)
		{
			AudioClip audioClip = ((bununTadinaBakClip != null) ? bununTadinaBakClip : bununTadinaBakSource.clip);
			if (audioClip != null)
			{
				bununTadinaBakSource.Stop();
				bununTadinaBakSource.clip = audioClip;
				bununTadinaBakSource.volume = Mathf.Clamp01(sesSeviyesi);
				bununTadinaBakSource.Play();
				float gecenSure = audioClip.length;
				while (gecenSure > 0f)
				{
					gecenSure -= Time.unscaledDeltaTime;
					yield return null;
				}
			}
		}
		if (sonucCanvas != null)
		{
			sonucCanvas.SetActive(value: true);
		}
		if (muzikSource != null)
		{
			if (sonucMuzigi != null)
			{
				muzikSource.clip = sonucMuzigi;
			}
			muzikSource.loop = muzikDongudeOlsun;
			if (muzikSource.clip != null)
			{
				muzikSource.Play();
			}
		}
		if (zamanlayiciCanvasAcilincaBaslasin)
		{
			kalanSure = menuGecisSuresi;
			sayacAktif = true;
		}
	}
}
