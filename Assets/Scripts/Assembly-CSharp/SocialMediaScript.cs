using UnityEngine;

public class SocialMediaScript : MonoBehaviour
{
	public string Link;

	public void OpenLink()
	{
		Application.OpenURL(Link);
	}
}
