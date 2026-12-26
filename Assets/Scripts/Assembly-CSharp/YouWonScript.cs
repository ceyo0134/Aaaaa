using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
	private float delay;

	private void Start()
	{
		delay = 19.3f;
		if (PlayerPrefs.GetInt("StoryMode") == 0)
		{
			PlayerPrefs.SetInt("StoryMode", 1);
		}
	}

	private void Update()
	{
		delay -= Time.deltaTime;
		if (delay <= 0f)
		{
			SceneManager.LoadScene("MainMenu");
		}
	}
}
