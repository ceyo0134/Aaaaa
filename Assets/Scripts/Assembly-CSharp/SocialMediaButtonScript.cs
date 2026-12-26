using UnityEngine;

public class SocialMediaButtonScript : MonoBehaviour
{
	public void OpenYouTubeChannel(string channel)
	{
		Application.OpenURL(channel);
	}

	public void OpenDiscordServer(string server)
	{
		Application.OpenURL(server);
	}
}
