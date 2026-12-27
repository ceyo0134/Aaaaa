using UnityEngine;
using UnityEngine.UI;

public class MouseSliderScript : MonoBehaviour
{
	public Slider slider;

	private void Start()
	{
		// 200 yazip ayari her seferinde en yuksege cekiyordu.
		float saved = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
		if (saved < slider.minValue || saved > slider.maxValue)
		{
			PlayerPrefs.SetFloat("MouseSensitivity", 2f);
		}
		slider.value = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
	}

	private void Update()
	{
		PlayerPrefs.SetFloat("MouseSensitivity", slider.value);
	}
}
