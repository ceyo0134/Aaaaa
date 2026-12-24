using System.Collections;
using UnityEngine;

public class End : MonoBehaviour
{
	[Header("Çalınacak Ses")]
	public AudioClip audioClip;

	[Header("Bekleme")]
	public float delay = 0.5f;

	private AudioSource audioSource;

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
		StartCoroutine(PlaySoundAfterDelay());
	}

	private IEnumerator PlaySoundAfterDelay()
	{
		yield return new WaitForSeconds(delay);
		if (audioClip != null && audioSource != null)
		{
			audioSource.PlayOneShot(audioClip);
		}
		else
		{
			Debug.LogWarning("End: AudioClip veya AudioSource eksik!");
		}
	}
}
