using UnityEngine;

public class LinkAcici : MonoBehaviour
{
	public string kanalLinki = "https://www.youtube.com/@DK_609";

	public void LinkiAc()
	{
		Application.OpenURL(kanalLinki);
	}
}
