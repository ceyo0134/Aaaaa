using TMPro;
using UnityEngine;

public class DistanceScript4 : MonoBehaviour
{
	public TMP_Text distanceText;

	public Transform playerTransform;

	public Transform baldiTransform;

	private GameControllerScript gc;

	private void Start()
	{
		gc = Object.FindObjectOfType<GameControllerScript>();
	}

	private void Update()
	{
		float num = Vector3.Distance(playerTransform.position, baldiTransform.position);
		if (distanceText != null && playerTransform != null && baldiTransform != null)
		{
			distanceText.text = "Distance between the Player and Johnaldi but PISSED: " + num.ToString("F0") + "km";
		}
	}
}
