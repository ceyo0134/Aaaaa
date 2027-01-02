using TMPro;
using UnityEngine;

public class DistanceScript2 : MonoBehaviour
{
	public TMP_Text distanceText;

	public Transform playerTransform;

	public Transform baldiTransform;

	public Transform baldiTransform2;

	private GameControllerScript gc;

	private void Start()
	{
		gc = Object.FindObjectOfType<GameControllerScript>();
	}

	private void Update()
	{
		float num = Vector3.Distance(playerTransform.position, baldiTransform.position);
		float num2 = Vector3.Distance(playerTransform.position, baldiTransform2.position);
		if (distanceText != null && playerTransform != null && baldiTransform != null && baldiTransform2 != null)
		{
			distanceText.text = "Hyperdeath: " + num.ToString("F0") + "km PneumonoHippopoto: " + num2.ToString("F0") + "km";
		}
	}
}
