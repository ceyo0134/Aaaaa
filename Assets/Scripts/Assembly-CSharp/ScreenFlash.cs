using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFlash : MonoBehaviour
{
	public Image flashPanel;

	private void Start()
	{
		if (flashPanel != null)
		{
			Color color = flashPanel.color;
			color.a = 0f;
			flashPanel.color = color;
		}
	}

	public void TriggerFlash(float duration = 0.5f)
	{
		StartCoroutine(FlashRoutine(duration));
	}

	private IEnumerator FlashRoutine(float duration)
	{
		if (!(flashPanel == null))
		{
			Color c = flashPanel.color;
			c.a = 1f;
			flashPanel.color = c;
			float elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += Time.deltaTime;
				c.a = Mathf.Lerp(1f, 0f, elapsed / duration);
				flashPanel.color = c;
				yield return null;
			}
			c.a = 0f;
			flashPanel.color = c;
		}
	}
}
