using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// "Zom Zom" modunda bilgisayardaki E tusunun yerine basili tutulan ZOOM dugmesi.
public class MobileZoom : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
	public static bool Held;

	private Image image;

	public static void Create()
	{
		GameObject root = new GameObject("ZoomKontrol");
		Canvas canvas = root.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 2000;
		CanvasScaler scaler = root.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(640f, 480f);
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		root.AddComponent<GraphicRaycaster>();

		RectTransform button = new GameObject("Zoom", typeof(RectTransform)).GetComponent<RectTransform>();
		button.SetParent(root.transform, false);
		button.anchorMin = button.anchorMax = button.pivot = new Vector2(1f, 0f);
		// ITEM dugmesinin solu, kosma dugmesinin ustu.
		button.anchoredPosition = new Vector2(-125f, 125f);
		button.sizeDelta = new Vector2(75f, 75f);
		MobileZoom zoom = button.gameObject.AddComponent<MobileZoom>();
		zoom.image = button.gameObject.AddComponent<Image>();
		Texture2D texture = Resources.Load<Texture2D>("ZoomButton");
		zoom.image.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		Held = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		Held = false;
	}

	private void OnDisable()
	{
		Held = false;
	}

	private void Update()
	{
		bool show = Time.timeScale != 0f;
		if (image.enabled != show)
		{
			image.enabled = show;
			Held = false;
		}
	}
}
