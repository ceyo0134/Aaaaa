using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	public RectTransform background;

	public RectTransform handle;

	public PlayerScript player;

	[Header("Joystick Ayarları")]
	public float movementRange = 50f;

	private Vector2 inputVector = Vector2.zero;

	private Vector2 handleInitialPosition;

	private Vector2 startTouchPosition;

	private void Start()
	{
		if (background == null)
		{
			background = GetComponent<RectTransform>();
		}
		if (handle == null && transform.childCount > 0)
		{
			handle = transform.GetChild(0).GetComponent<RectTransform>();
		}
		if (handle != null)
		{
			handleInitialPosition = handle.anchoredPosition;
		}
		ResetJoystick();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		startTouchPosition = eventData.position;
		OnDrag(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		Vector2 vector = Vector2.ClampMagnitude(eventData.position - startTouchPosition, movementRange);
		if (handle != null)
		{
			handle.anchoredPosition = handleInitialPosition + vector;
		}
		inputVector = vector / movementRange;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		ResetJoystick();
	}

	private void ResetJoystick()
	{
		inputVector = Vector2.zero;
		if (handle != null)
		{
			handle.anchoredPosition = handleInitialPosition;
		}
		if (player != null)
		{
			player.SetJoystickInput(Vector2.zero);
		}
	}

	private void Update()
	{
		if (player != null)
		{
			player.SetJoystickInput(inputVector);
		}
	}
}
