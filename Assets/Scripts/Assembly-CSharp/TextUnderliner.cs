using TMPro;
using UnityEngine;

public class TextUnderliner : MonoBehaviour
{
	public TMP_Text text;

	private void Start()
	{
		if (text != null)
		{
			text.enabled = false;
		}
	}

	public void ShowText()
	{
		if (text != null)
		{
			text.enabled = true;
		}
	}

	public void HideText()
	{
		if (text != null)
		{
			text.enabled = false;
		}
	}
}
