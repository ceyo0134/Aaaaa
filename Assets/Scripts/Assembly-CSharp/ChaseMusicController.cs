using UnityEngine;

public class ChaseMusicController : MonoBehaviour
{
	[Header("Müzik Ayarları")]
	public AudioSource chaseAudioSource;

	public string cikisTagi = "Exit";

	private bool ilkCikisAlindi;

	private void Awake()
	{
		if (chaseAudioSource == null)
		{
			chaseAudioSource = GetComponent<AudioSource>();
		}
	}

	public void IlkCikisAlindi()
	{
		if (!ilkCikisAlindi)
		{
			ilkCikisAlindi = true;
			MuzigiDurdur();
		}
	}

	public void MuzigiDurdur()
	{
		if (chaseAudioSource != null)
		{
			chaseAudioSource.loop = false;
			chaseAudioSource.Stop();
			chaseAudioSource.clip = null;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			IlkCikisAlindi();
		}
	}

	public void CikisTemasiKontrol(Collider cikisCollider)
	{
		if (!string.IsNullOrEmpty(cikisTagi) && cikisCollider.CompareTag(cikisTagi))
		{
			IlkCikisAlindi();
		}
	}
}
