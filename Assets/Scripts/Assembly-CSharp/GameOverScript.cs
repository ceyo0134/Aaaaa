using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class GameOverScript : MonoBehaviour
{
	[Header("Ayarlar")]
	public VideoPlayer videoPlayer;

	public string LoadScene = "MainMenu";

	private bool gecisYapildi;

	private bool videoBasladi;

	private float gecenSure;

	private void Start()
	{
		Time.timeScale = 1f;
		if (videoPlayer == null)
		{
			videoPlayer = Object.FindObjectOfType<VideoPlayer>();
		}
		if (videoPlayer != null)
		{
			videoPlayer.isLooping = false;
			videoPlayer.loopPointReached += VideoBitti;
			videoPlayer.Play();
		}
		else
		{
			Debug.LogError("HATA: GameOver sahnesinde VideoPlayer bulunamadı!");
		}
	}

	private void Update()
	{
		gecenSure += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
		if (gecenSure > (videoBasladi ? 20f : 6f))
		{
			SahneyeGec();
			return;
		}
		if (!gecisYapildi && !(videoPlayer == null))
		{
			if (videoPlayer.isPlaying)
			{
				videoBasladi = true;
			}
			if (videoBasladi && !videoPlayer.isPlaying)
			{
				SahneyeGec();
			}
		}
	}

	private void VideoBitti(VideoPlayer vp)
	{
		SahneyeGec();
	}

	private void SahneyeGec()
	{
		if (!gecisYapildi)
		{
			gecisYapildi = true;
			if (videoPlayer != null)
			{
				videoPlayer.loopPointReached -= VideoBitti;
			}
			Time.timeScale = 1f;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			SceneManager.LoadScene(LoadScene);
		}
	}
}
