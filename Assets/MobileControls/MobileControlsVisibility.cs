using UnityEngine;

// Duraklatma menusu ve matematik ekrani acikken (zaman durunca) kontrolleri gizler, dugmelerin ustunu kapatmasin.
public class MobileControlsVisibility : MonoBehaviour
{
	private GameObject panel;

	private void Awake()
	{
		Transform found = transform.Find("CF2-Panel");
		if (found == null)
		{
			found = transform.Find("CF2-Canvas/CF2-Panel");
		}
		if (found != null)
		{
			panel = found.gameObject;
		}
		else
		{
			Debug.LogError("CF2-Panel bulunamadi");
		}
	}

	private void Update()
	{
		bool show = Time.timeScale != 0f && !MobileInput.menuOpen;
		if (panel != null && panel.activeSelf != show)
		{
			panel.SetActive(show);
		}
	}
}
