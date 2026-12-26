using UnityEngine;

public class PlatformSpecificMenu : MonoBehaviour
{
	public GameObject pC;

	public GameObject mobile;

	private void Start()
	{
		// Tus atama ekrani telefonda ise yaramaz.
		pC.SetActive(value: false);
	}
}
