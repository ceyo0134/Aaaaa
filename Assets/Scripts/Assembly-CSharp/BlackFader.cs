using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BlackFader : MonoBehaviour
{
	public Image blackScreen;

	public IEnumerator FadeIn()
	{
		float alpha1 = 1f;
		for (int i = 0; i < 10; i++)
		{
			alpha1 += 0.1f;
			blackScreen.color = new Color(0f, 0f, 0f, alpha1);
			yield return new WaitForSecondsRealtime(0.05f);
		}
	}

	public IEnumerator FadeOut()
	{
		float alpha2 = 1f;
		for (int i = 0; i < 10; i++)
		{
			alpha2 -= 0.1f;
			blackScreen.color = new Color(0f, 0f, 0f, alpha2);
			yield return new WaitForSecondsRealtime(0.05f);
		}
	}
}
