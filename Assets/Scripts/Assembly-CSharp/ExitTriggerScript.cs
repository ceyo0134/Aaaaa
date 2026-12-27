using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	public string ResultsScene;

	public string SecretScene;

	private void OnTriggerEnter(Collider other)
	{
		if (gc.notebooks >= gc.NotebooksAmount && other.tag == "Player")
		{
			if (gc.exitsReached >= gc.ExitsAmount - 1)
			{
				if (gc.VideoResults)
				{
					SceneManager.LoadScene(gc.VideoResultsSceneName);
				}
				else
				{
					SceneManager.LoadScene(gc.ResultsSceneName);
				}
			}
			else
			{
				Debug.Log("Need to reach " + (gc.ExitsAmount - 1) + " exits. Currently at: " + gc.exitsReached);
			}
		}
		else if (other.tag == "Player")
		{
			Debug.Log("Need " + gc.NotebooksAmount + " notebooks. Currently have: " + gc.notebooks);
		}
	}
}
