using UnityEngine;
using UnityEngine.SceneManagement;

public class Script : MonoBehaviour
{
	public AudioSource audioDevice;

	private bool played;

	public BlackFader fade;

	private void Start()
	{
		fade.StartCoroutine(fade.FadeOut());
	}

	private void Update()
	{
		if (!audioDevice.isPlaying & played)
		{
			if (PlayerPrefs.GetInt("Secret") == 0)
			{
				PlayerPrefs.SetInt("Secret", 1);
			}
			SceneManager.LoadScene("MainMenu");
			Debug.Log("sent to menu");
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.name == "Player") & !played)
		{
			audioDevice.Play();
			played = true;
		}
	}
}
