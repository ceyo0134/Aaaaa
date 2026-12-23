using TMPro;
using UnityEngine;

public class MetinSecici : MonoBehaviour
{
	public string[] yazi;

	public TMP_Text text;

	private void Start()
	{
		int num = Random.Range(0, yazi.Length);
		text.text = yazi[num];
	}
}
