using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public enum Mode
	{
		Story = 0,
		Endless = 1
	}

	public Mode currentMode;

	public string LoadScene;

	[Header("UI References")]
	public GameObject storyText;

	public void StartGame()
	{
		if (currentMode == Mode.Story)
		{
			PlayerPrefs.SetString("CurrentMode", "story");
		}
		else
		{
			PlayerPrefs.SetString("CurrentMode", "endless");
		}
		SceneManager.LoadSceneAsync(LoadScene);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (storyText != null)
		{
			storyText.SetActive(value: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (storyText != null)
		{
			storyText.SetActive(value: false);
		}
	}
}
