using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DirektMenuButonu : MonoBehaviour
{
	public string anaMenuSahneAdi = "MainMenu";

	private void Start()
	{
		Time.timeScale = 1f;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		GetComponent<Button>().onClick.AddListener(() =>
		{
			Time.timeScale = 1f;
			SceneManager.LoadScene(anaMenuSahneAdi);
		});
	}
}
