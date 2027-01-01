using System.Collections;
using UnityEngine;

public class spoopmodeaudiosource : MonoBehaviour
{
	[Header("Clips played during Spoop Mode")]
	public AudioClip firstAudioClip;

	public AudioClip nextAudioClip;

	public float switchDelay = 5f;

	public AudioSource audioSource;

	private GameControllerScript gameController;

	private bool started;

	private void Awake()
	{
		gameController = GetComponent<GameControllerScript>();
		if (gameController == null)
		{
			gameController = Object.FindObjectOfType<GameControllerScript>();
		}
		if (audioSource == null)
		{
			GameObject gameObject = new GameObject("Spoop Mode AudioSource");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			audioSource = gameObject.AddComponent<AudioSource>();
		}
		audioSource.playOnAwake = false;
	}

	private void Update()
	{
		if (!started && gameController != null && gameController.spoopMode)
		{
			started = true;
			StartCoroutine(PlayFirstThenNext());
		}
	}

	private IEnumerator PlayFirstThenNext()
	{
		if (gameController != null && gameController.GameCustomer != null && gameController.GameCustomer.baldiSong != null)
		{
			gameController.GameCustomer.baldiSong.Stop();
		}
		if (firstAudioClip != null)
		{
			audioSource.clip = firstAudioClip;
			audioSource.Play();
		}
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, switchDelay));
		if (nextAudioClip != null)
		{
			audioSource.Stop();
			audioSource.clip = nextAudioClip;
			audioSource.Play();
		}
	}
}
