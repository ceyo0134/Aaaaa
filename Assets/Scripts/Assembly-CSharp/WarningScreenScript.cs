using UnityEngine;
using UnityEngine.SceneManagement;

public class WarningScreenScript : MonoBehaviour
{
	public string LoadScene;

	private void Update()
	{
		if (Input.anyKeyDown || ControlFreak2.CF2Input.anyKeyDown)
		{
			SceneManager.LoadScene(LoadScene);
		}
	}
}
