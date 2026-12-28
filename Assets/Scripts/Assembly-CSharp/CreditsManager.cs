using TMPro;
using UnityEngine;

public class CreditsManager : MonoBehaviour
{
	public void ShowTextObject(GameObject textObject)
	{
		textObject.SetActive(value: true);
		TextMeshProUGUI component = textObject.GetComponent<TextMeshProUGUI>();
		if (component != null)
		{
			component.ForceMeshUpdate();
		}
	}

	public void HideTextObject(GameObject textObject)
	{
		textObject.SetActive(value: false);
	}

	public void OpenChannelURL(string url)
	{
		Application.OpenURL(url);
	}
}
