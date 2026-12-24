using System;
using TMPro;
using UnityEngine;

public class MouseObjectText : MonoBehaviour
{
	[Serializable]
	public class ObjectTextData
	{
		public GameObject targetObject;

		[TextArea(2, 5)]
		public string text;
	}

	[Header("TextMeshPro")]
	public TMP_Text targetText;

	[Header("Varsayılan Yazı")]
	[TextArea(2, 5)]
	public string defaultText = "Tiklarsan kanallari acilacak!";

	[Header("GameObjects")]
	public ObjectTextData[] Sizes;

	private void Start()
	{
		if (targetText != null)
		{
			targetText.text = defaultText;
		}
		for (int i = 0; i < Sizes.Length; i++)
		{
			if (!(Sizes[i].targetObject == null))
			{
				AddTrigger(Sizes[i].targetObject);
			}
		}
	}

	private void AddTrigger(GameObject obj)
	{
		MouseTrigger mouseTrigger = obj.GetComponent<MouseTrigger>();
		if (mouseTrigger == null)
		{
			mouseTrigger = obj.AddComponent<MouseTrigger>();
		}
		mouseTrigger.manager = this;
	}

	public void ShowText(GameObject hoveredObject)
	{
		if (targetText == null)
		{
			return;
		}
		for (int i = 0; i < Sizes.Length; i++)
		{
			if (Sizes[i].targetObject == hoveredObject)
			{
				targetText.text = Sizes[i].text;
				break;
			}
		}
	}

	public void HideText()
	{
		if (targetText != null)
		{
			targetText.text = defaultText;
		}
	}
}
