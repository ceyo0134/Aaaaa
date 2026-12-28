using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlotButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public GameControllerScript gc;

	public int slotIndex;

	private void Start()
	{
		if (gc == null)
		{
			gc = Object.FindObjectOfType<GameControllerScript>();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (gc != null)
		{
			gc.itemSelected = Mathf.Clamp(slotIndex, 0, 4);
			gc.itemSelect.anchoredPosition = new Vector3(gc.itemSelectOffset[gc.itemSelected], gc.itemSelectPosition);
			gc.itemText.text = gc.itemNames[gc.item[gc.itemSelected]];
		}
	}
}
