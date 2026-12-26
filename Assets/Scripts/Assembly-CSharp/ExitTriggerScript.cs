using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	public string ResultsScene;

	public string SecretScene;

	private void OnTriggerEnter(Collider other)
	{
		if ((gc.notebooks >= 17) & (other.tag == "Player"))
		{
			SceneManager.LoadScene(ResultsScene);
		}
	}
}
