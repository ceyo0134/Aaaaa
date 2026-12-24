using UnityEngine;
using UnityEngine.EventSystems;

public class MouseTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public MouseObjectText manager;

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (manager != null)
		{
			manager.ShowText(base.gameObject);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (manager != null)
		{
			manager.HideText();
		}
	}
}
