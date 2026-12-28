using UnityEngine;

// Oyunun kendi yarim kalan mobil dugmeleri kapali; kontroller MobileControls klasorunden geliyor.
public class MobileModeManager : MonoBehaviour
{
	public bool IsMobile;

	public GameObject mobileUI;

	public static MobileModeManager Instance => null;

	private void Awake()
	{
		if (mobileUI != null)
		{
			mobileUI.SetActive(false);
		}
	}
}
