using UnityEngine;

public class MagentaKeyScript : MonoBehaviour
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("StoryMode") == 1)
		{
			gameObject.SetActive(value: true);
		}
		else
		{
			gameObject.SetActive(value: false);
		}
	}
}
