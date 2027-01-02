using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
	public enum Mode
	{
		Story = 0,
		Easy = 1,
		Triple = 2,
		Cubed = 3,
		Symbol = 4,
		RoundTwo = 5,
		Baby = 6,
		Endless = 7
	}

	public Mode currentMode;

	public string LoadScene;

	public void StartGame()
	{
		if (currentMode == Mode.Story)
		{
			PlayerPrefs.SetString("CurrentMode", "story");
		}
		if (currentMode == Mode.Easy)
		{
			PlayerPrefs.SetString("CurrentMode", "easy");
		}
		if (currentMode == Mode.Triple)
		{
			PlayerPrefs.SetString("CurrentMode", "triple");
		}
		if (currentMode == Mode.Cubed)
		{
			PlayerPrefs.SetString("CurrentMode", "cubed");
		}
		if (currentMode == Mode.Symbol)
		{
			PlayerPrefs.SetString("CurrentMode", "33");
		}
		if (currentMode == Mode.RoundTwo)
		{
			PlayerPrefs.SetString("CurrentMode", "round2");
		}
		if (currentMode == Mode.Baby)
		{
			PlayerPrefs.SetString("CurrentMode", "baby");
		}
		if (currentMode == Mode.Endless)
		{
			PlayerPrefs.SetString("CurrentMode", "endless");
		}
		SceneManager.LoadSceneAsync(LoadScene);
	}
}
