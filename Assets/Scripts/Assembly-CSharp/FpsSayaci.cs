using TMPro;
using UnityEngine;

public class FpsSayaci : MonoBehaviour
{
	public TMP_Text fpsText;

	public float guncellemeAraligi = 0.5f;

	private int kareSayisi;

	private float gecenSure;

	private void Update()
	{
		kareSayisi++;
		gecenSure += Time.unscaledDeltaTime;
		if (gecenSure >= guncellemeAraligi)
		{
			int num = Mathf.RoundToInt((float)kareSayisi / gecenSure);
			if (fpsText != null)
			{
				fpsText.text = "FPS: " + num;
			}
			kareSayisi = 0;
			gecenSure = 0f;
		}
	}
}
