using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class MouseoverScript : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
{
	public UnityEvent mouseOver;

	public UnityEvent mouseLeave;

	public void OnSelect(BaseEventData eventData)
	{
		if (!AntigravityMod.OnMouseEnter(this))
		{
			mouseOver.Invoke();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!AntigravityMod.OnMouseEnter(this))
		{
			mouseOver.Invoke();
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if (!AntigravityMod.OnMouseLeave(this))
		{
			mouseLeave.Invoke();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!AntigravityMod.OnMouseLeave(this))
		{
			mouseLeave.Invoke();
		}
	}
}
