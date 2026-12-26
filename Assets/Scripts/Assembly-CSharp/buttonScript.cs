using UnityEngine;

public class buttonScript : MonoBehaviour
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("Secret") == 1)
		{
			gameObject.SetActive(value: true);
		}
		else
		{
			gameObject.SetActive(value: false);
		}
	}
}
