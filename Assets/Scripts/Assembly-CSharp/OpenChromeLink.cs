using UnityEngine;

public class OpenChromeLink : MonoBehaviour
{
	[Header("Açılacak Link")]
	public string link = "https://www.youtube.com/@ST_265-Samet";

	public void OpenLink()
	{
		if (!string.IsNullOrEmpty(link))
		{
			Application.OpenURL(link);
		}
	}
}
