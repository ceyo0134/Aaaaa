using UnityEngine;
using UnityEngine.UI;

public class ObjectaskSlotScript : MonoBehaviour
{
	public RawImage taskSlot;

	public string task;

	private void Start()
	{
		if (PlayerPrefs.GetInt(task) == 1)
		{
			taskSlot.color = new Color(0f, 0f, 0f, 1f);
		}
		else
		{
			taskSlot.color = new Color(0f, 0f, 0f, 0f);
		}
	}
}
