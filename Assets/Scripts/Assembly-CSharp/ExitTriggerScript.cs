using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && gc.spoopMode)
		{
			SceneManager.LoadScene("Schoo3");
		}
	}
}
