using System;
using UnityEngine;

public class HandAnimationScript : MonoBehaviour
{
	[Header("Yürüme Sallanması")]
	public float bobSpeed = 10f;

	public float bobAmountX = 12f;

	public float bobAmountY = 12f;

	[Header("Etkileşim (Uzanma) Animasyonu")]
	public Vector2 interactOffset = new Vector2(-50f, 50f);

	public float interactSpeed = 8f;

	private RectTransform handRect;

	private Vector2 defaultPos;

	private float interactTimer;

	private float bobTimer;

	private void Start()
	{
		handRect = GetComponent<RectTransform>();
		if (handRect != null)
		{
			defaultPos = handRect.anchoredPosition;
		}
	}

	private void Update()
	{
		if (!(handRect == null))
		{
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact))
			{
				TriggerInteract();
			}
			float axisRaw = MobileInput.Stick.x;
			float axisRaw2 = MobileInput.Stick.y;
			bool num = Mathf.Abs(axisRaw) > 0.1f || Mathf.Abs(axisRaw2) > 0.1f;
			Vector2 zero = Vector2.zero;
			if (num)
			{
				bobTimer += Time.deltaTime * bobSpeed;
				zero.x = Mathf.Cos(bobTimer) * bobAmountX;
				zero.y = Mathf.Abs(Mathf.Sin(bobTimer)) * bobAmountY;
			}
			else
			{
				bobTimer = 0f;
			}
			Vector2 vector = Vector2.zero;
			if (interactTimer > 0f)
			{
				interactTimer -= Time.deltaTime * interactSpeed;
				float num2 = Mathf.Sin(Mathf.Clamp01(interactTimer) * MathF.PI);
				vector = interactOffset * num2;
			}
			Vector2 b = defaultPos + zero + vector;
			handRect.anchoredPosition = Vector2.Lerp(handRect.anchoredPosition, b, Time.deltaTime * 15f);
		}
	}

	public void TriggerInteract()
	{
		interactTimer = 1f;
	}
}
