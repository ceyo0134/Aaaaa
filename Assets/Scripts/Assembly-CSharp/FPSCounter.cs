using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
	public TMP_Text fpsText;

	public float deltaTime;

	public void Update()
	{
		if (Time.deltaTime != 0f)
		{
			deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
			float f = 1f / deltaTime;
			fpsText.text = "FPS: " + Mathf.Ceil(f);
		}
	}
}
