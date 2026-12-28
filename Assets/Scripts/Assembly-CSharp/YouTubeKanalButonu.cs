using UnityEngine;

public class YouTubeKanalButonu : MonoBehaviour
{
	[Header("YouTube Kanal Bağlantısı")]
	public string kanalUrl = "https://www.youtube.com/";

	public void KanalAc()
	{
		if (string.IsNullOrWhiteSpace(kanalUrl))
		{
			Debug.LogWarning("YouTube kanal URL'si girilmemiş.");
			return;
		}
		string text = kanalUrl.Trim();
		if (!text.StartsWith("http://") && !text.StartsWith("https://"))
		{
			text = "https://" + text;
		}
		Application.OpenURL(text);
	}
}
