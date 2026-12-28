using TMPro;
using UnityEngine;

public class BaldiDistanceMeter : MonoBehaviour
{
	[Header("Hedefler ve Arayüz")]
	public Transform player;

	public Transform baldi;

	public TMP_Text distanceText;

	[Header("Renk Ayarları")]
	public Color farColor = Color.green;

	public Color mediumColor = Color.yellow;

	public Color nearColor = Color.red;

	[Header("Ondalık Hassasiyeti")]
	public bool roundToWholeNumber = true;

	private void Update()
	{
		if (!(player == null) && !(baldi == null) && !(distanceText == null))
		{
			float num = Vector3.Distance(player.position, baldi.position);
			if (num <= 50f)
			{
				distanceText.color = nearColor;
			}
			else if (num <= 100f)
			{
				distanceText.color = mediumColor;
			}
			else
			{
				distanceText.color = farColor;
			}
			string text = (roundToWholeNumber ? Mathf.RoundToInt(num).ToString() : num.ToString("0.0"));
			distanceText.text = "EYEMEG SENDEN " + text + " KADAR UZAKTA";
		}
	}
}
