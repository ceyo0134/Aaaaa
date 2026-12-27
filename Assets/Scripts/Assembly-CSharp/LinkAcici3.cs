using UnityEngine;

public class LinkAcici3 : MonoBehaviour
{
	public string kanalLinki = "https://www.youtube.com/@Teori_187_ds";

	public void LinkiAc()
	{
		Application.OpenURL(kanalLinki);
	}
}
