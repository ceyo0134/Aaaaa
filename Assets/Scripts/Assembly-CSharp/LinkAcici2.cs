using UnityEngine;

public class LinkAcici2 : MonoBehaviour
{
	public string kanalLinki = "https://youtube.com/@hiyarbasics?si=NcgkSfYaNBL4CpjG";

	public void LinkiAc()
	{
		Application.OpenURL(kanalLinki);
	}
}
