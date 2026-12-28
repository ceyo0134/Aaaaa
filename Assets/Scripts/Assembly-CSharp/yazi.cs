using TMPro;
using UnityEngine;

public class yazi : MonoBehaviour
{
	public TMP_Text textComponent;

	public string[] textList;

	private void Start()
	{
		if (textComponent != null && textList.Length != 0)
		{
			int num = Random.Range(0, textList.Length);
			textComponent.text = textList[num];
		}
	}
}
