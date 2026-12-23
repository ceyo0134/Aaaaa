using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class slideryüzdeliği : MonoBehaviour
{
	[Header("Bileşenler")]
	[Tooltip("Değeri okunacak olan Slider")]
	public Slider targetSlider;

	[Tooltip("Yüzde değerinin yazılacağı Text (TextMeshPro)")]
	public TextMeshProUGUI percentageText;

	private void Update()
	{
		if (targetSlider != null && percentageText != null)
		{
			float value = targetSlider.value;
			float minValue = targetSlider.minValue;
			float maxValue = targetSlider.maxValue;
			float f = (value - minValue) / (maxValue - minValue) * 100f;
			percentageText.text = "%" + Mathf.RoundToInt(f);
		}
	}
}
