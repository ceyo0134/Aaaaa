using TMPro;
using UnityEngine;

public class DetentionTextScript : MonoBehaviour
{
	public DoorScript[] door = new DoorScript[5];

	public TMP_Text text;

	private int id;

	private void Start()
	{
		text = GetComponent<TMP_Text>();
	}

	private void Update()
	{
		float num = 0f;
		DoorScript[] array = door;
		foreach (DoorScript doorScript in array)
		{
			if (doorScript != null && doorScript.lockTime > num)
			{
				num = doorScript.lockTime;
			}
		}
		if (num > 0f)
		{
			text.text = "You have detention!\n" + Mathf.CeilToInt(num) + " seconds remain!";
		}
		else
		{
			text.text = string.Empty;
		}
	}
}
