using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
	public enum Mode
	{
		Story = 0,
		Endless = 1,
		Null = 2
	}

	public Mode currentMode;

	public string LoadScene;

	public void StartGame()
	{
		if (currentMode == Mode.Story)
		{
			PlayerPrefs.SetString("CurrentMode", "story");
		}
		else if (currentMode == Mode.Endless)
		{
			PlayerPrefs.SetString("CurrentMode", "endless");
		}
		else
		{
			PlayerPrefs.SetString("CurrentMode", "null");
		}
		SceneManager.LoadSceneAsync(LoadScene);
	}
}
