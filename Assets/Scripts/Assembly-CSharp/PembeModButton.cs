using UnityEngine;
using UnityEngine.SceneManagement;

public class PembeModButton : MonoBehaviour
{
	public void StartPembeMod()
	{
		PlayerPrefs.SetString("CurrentMode", "story");
		SceneManager.LoadScene("pembemod");
	}
}
