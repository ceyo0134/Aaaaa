using TMPro;
using UnityEngine;

public class CriticalHit : MonoBehaviour
{
	public RectTransform textTransform;

	public TMP_Text text;

	public float moveSpeed = 50f;

	public float fadeSpeed = 1f;

	private float alpha;

	private Vector3 startingPosition;

	private void Start()
	{
		startingPosition = textTransform.localPosition;
		text.color = new Color(0f, 1f, 0f, 0f);
		alpha = 0f;
	}

	private void Update()
	{
		if (alpha > 0f)
		{
			alpha -= fadeSpeed * Time.deltaTime;
			text.color = new Color(0f, 1f, 0f, alpha);
			textTransform.localPosition += new Vector3(0f, moveSpeed * Time.deltaTime, 0f);
		}
	}

	public void TriggerPopup()
	{
		textTransform.localPosition = startingPosition;
		alpha = 1f;
		text.color = new Color(0f, 1f, 0f, alpha);
	}
}
