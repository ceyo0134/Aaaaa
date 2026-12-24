using UnityEngine;

public class PanelSwitcher : MonoBehaviour
{
	[Header("Panel Slotlari")]
	public GameObject gizlenecekPanel;

	public GameObject acilacakPanel;

	public void PanelleriDegistir()
	{
		if (gizlenecekPanel != null)
		{
			gizlenecekPanel.SetActive(value: false);
		}
		if (acilacakPanel != null)
		{
			acilacakPanel.SetActive(value: true);
		}
	}
}
