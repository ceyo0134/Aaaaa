using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoScript : MonoBehaviour
{
	private VideoPlayer videoPlayer;

	private bool videoFinished;

	[Tooltip("List of keys that can skip the video")]
	public List<KeyCode> skipKeys = new List<KeyCode>
	{
		KeyCode.Return,
		KeyCode.KeypadEnter
	};

	private void Start()
	{
		videoPlayer = GetComponent<VideoPlayer>();
		if (videoPlayer != null)
		{
			videoPlayer.loopPointReached += OnVideoFinished;
			videoPlayer.Play();
		}
		else
		{
			Debug.LogWarning("No VideoPlayer component found! Falling back to timer.");
			Invoke("LoadMainMenu", 4f);
		}
	}

	private void Update()
	{
		// Telefonda ekrana dokununca video gecilir.
		if (Time.timeSinceLevelLoad > 1f && Input.GetMouseButtonDown(0))
		{
			SkipVideo();
			return;
		}
		foreach (KeyCode skipKey in skipKeys)
		{
			if (Input.GetKeyDown(skipKey))
			{
				SkipVideo();
				break;
			}
		}
	}

	private void OnVideoFinished(VideoPlayer vp)
	{
		videoFinished = true;
		LoadMainMenu();
	}

	private void SkipVideo()
	{
		if (!videoFinished)
		{
			if (videoPlayer != null)
			{
				videoPlayer.Stop();
			}
			LoadMainMenu();
		}
	}

	private void LoadMainMenu()
	{
		SceneManager.LoadScene("MainMenu");
	}

	private void OnDestroy()
	{
		if (videoPlayer != null)
		{
			videoPlayer.loopPointReached -= OnVideoFinished;
		}
	}
}
