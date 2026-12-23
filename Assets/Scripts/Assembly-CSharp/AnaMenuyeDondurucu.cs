using UnityEngine;
using UnityEngine.SceneManagement;

public class AnaMenuyeDondurucu : MonoBehaviour
{
	public void Tiklama()
	{
		SceneManager.LoadScene("MainMenu");
	}
}
