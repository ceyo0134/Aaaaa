using UnityEngine;

public class URLManager : MonoBehaviour
{
	[SerializeField]
	private string targetURL = "https://www.google.com";

	public void OpenURL()
	{
		Application.OpenURL(targetURL);
	}
}
