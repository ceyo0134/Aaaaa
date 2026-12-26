using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Minecraft gibi 9 yuvali cubuk: yuvaya dokununca secilir. Bos ekrana kisa dokunus sol tik sayilir.
public class MobileHotbar : MonoBehaviour
{
	private const float TapTime = 0.3f;

	private GameControllerScript game;

	private RectTransform panel;

	private RectTransform[] buttons;

	private RawImage useIcon;

	private Texture emptyTexture;

	private readonly Vector3[] corners = new Vector3[4];

	private readonly Dictionary<int, Vector3> touches = new Dictionary<int, Vector3>();

	private readonly List<RaycastResult> hits = new List<RaycastResult>();

	private PointerEventData pointer;

	public void Setup(GameControllerScript controller, RectTransform parent, RawImage icon)
	{
		game = controller;
		panel = parent;
		useIcon = icon;
		emptyTexture = game.itemTextures[0];
		buttons = new RectTransform[game.itemSlot.Length];
		for (int i = 0; i < buttons.Length; i++)
		{
			int slot = i;
			GameObject item = new GameObject("Yuva" + i, typeof(RectTransform));
			item.transform.SetParent(panel, false);
			Image image = item.AddComponent<Image>();
			image.color = new Color(0f, 0f, 0f, 0f);
			Button button = item.AddComponent<Button>();
			button.transition = Selectable.Transition.None;
			Navigation none = button.navigation;
			none.mode = Navigation.Mode.None;
			button.navigation = none;
			button.onClick.AddListener(delegate
			{
				game.itemSelected = slot;
				game.UpdateItemSelection();
				Debug.Log("Yuva secildi: " + slot + " esya " + game.item[slot]);
			});
			buttons[i] = item.GetComponent<RectTransform>();
			buttons[i].anchorMin = buttons[i].anchorMax = buttons[i].pivot = new Vector2(0.5f, 0.5f);
		}
	}

	private void LateUpdate()
	{
		if (game == null || !panel.gameObject.activeInHierarchy)
		{
			touches.Clear();
			return;
		}
		for (int i = 0; i < buttons.Length; i++)
		{
			// Iki tuval de ekran ustu oldugu icin dunya konumu piksel demek.
			game.itemSlot[i].rectTransform.GetWorldCorners(corners);
			Vector3 size = corners[2] - corners[0];
			buttons[i].position = (corners[0] + corners[2]) * 0.5f;
			float scale = panel.lossyScale.x;
			buttons[i].sizeDelta = new Vector2(size.x * 1.3f / scale, size.y * 1.6f / scale);
		}
		if (useIcon != null)
		{
			Texture texture = game.itemSlot[game.itemSelected].texture;
			bool any = game.item[game.itemSelected] != 0 && texture != null && texture != emptyTexture;
			useIcon.enabled = any;
			if (any)
			{
				useIcon.texture = texture;
			}
		}
	}

	private void Update()
	{
		if (game == null || Time.timeScale == 0f || EventSystem.current == null)
		{
			touches.Clear();
			return;
		}
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began)
			{
				if (OnEmptyScreen(touch.position))
				{
					touches[touch.fingerId] = new Vector3(touch.position.x, touch.position.y, Time.unscaledTime);
				}
			}
			else if (touches.TryGetValue(touch.fingerId, out Vector3 start))
			{
				bool moved = Vector2.Distance(touch.position, start) > Screen.height * 0.03f;
				if (moved || touch.phase == TouchPhase.Canceled)
				{
					touches.Remove(touch.fingerId);
				}
				else if (touch.phase == TouchPhase.Ended)
				{
					touches.Remove(touch.fingerId);
					// Yavas karelerde de calissin diye sinir en az iki kare.
					if (Time.unscaledTime - start.z <= Mathf.Max(TapTime, Time.unscaledDeltaTime * 2f))
					{
						MobileInput.Tap(touch.position);
						Debug.Log("Ekrana dokunuldu " + touch.position);
					}
				}
			}
		}
	}

	private bool OnEmptyScreen(Vector2 position)
	{
		if (pointer == null)
		{
			pointer = new PointerEventData(EventSystem.current);
		}
		pointer.position = position;
		hits.Clear();
		EventSystem.current.RaycastAll(pointer, hits);
		return hits.Count == 0 || hits[0].gameObject.name == "TrackPad";
	}
}
