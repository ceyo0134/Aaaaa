using System.Collections;
using UnityEngine;

public class ChaseMuzikKontrol : MonoBehaviour
{
	public AudioClip mus_ChaseIntro;

	public AudioClip TamamUlanAskerChase;

	[Header("Geçiş Süresi Ayarı (Saniye)")]
	public float gecisSuresi = 5.266f;

	private AudioSource ozelKanal;

	private bool basladi;

	private int baslangicDefterSayisi = -1;

	private void Awake()
	{
		if (mus_ChaseIntro != null)
		{
			mus_ChaseIntro.LoadAudioData();
		}
		if (TamamUlanAskerChase != null)
		{
			TamamUlanAskerChase.LoadAudioData();
		}
		ozelKanal = gameObject.AddComponent<AudioSource>();
		ozelKanal.playOnAwake = false;
		ozelKanal.spatialBlend = 0f;
		ozelKanal.volume = 1f;
	}

	private void Update()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Notebook");
		if (baslangicDefterSayisi == -1 && array.Length != 0)
		{
			baslangicDefterSayisi = array.Length;
		}
		if (!basladi && baslangicDefterSayisi > 0 && array.Length <= baslangicDefterSayisi - 3)
		{
			basladi = true;
			StartCoroutine(GecikmesizCal());
		}
	}

	private IEnumerator GecikmesizCal()
	{
		if (mus_ChaseIntro != null)
		{
			ozelKanal.loop = false;
			ozelKanal.clip = mus_ChaseIntro;
			ozelKanal.Play();
			yield return new WaitForSecondsRealtime(gecisSuresi);
		}
		if (TamamUlanAskerChase != null)
		{
			ozelKanal.loop = true;
			ozelKanal.clip = TamamUlanAskerChase;
			ozelKanal.Play();
		}
	}
}
