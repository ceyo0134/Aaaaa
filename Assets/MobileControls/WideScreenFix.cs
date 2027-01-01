using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyunun ekranlari 16:9 bilgisayara gore dizilmis; daha genis telefonda parcalar birbirinden kaymasin.
public static class WideScreenFix
{
	private const float Design = 16f / 9f;

	public static void Apply(Scene scene)
	{
		LetTouchesThroughTexts(scene);
		float aspect = (float)Mathf.Max(Screen.width, Screen.height) / Mathf.Min(Screen.width, Screen.height);
		if (aspect <= Design + 0.01f)
		{
			return;
		}
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			Canvas canvas = root.GetComponent<Canvas>();
			CanvasScaler scaler = root.GetComponent<CanvasScaler>();
			if (canvas == null || scaler == null || scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
			{
				continue;
			}
			// Kapali ekranlarin olculeri henuz hesaplanmadigi icin yukseklik ayardan bulunur (Expand).
			Vector2 reference = scaler.referenceResolution;
			float height = Mathf.Max(reference.y, reference.x / aspect);
			if (scene.name != "MainMenu")
			{
				continue;
			}
			// Ana menude parcalar ortaya ve kenara bagli, zaten duzgun duruyor.
			if (root.name != "MainMenu")
			{
				Frame(root.transform, height * Design);
			}
			else
			{
				Widen(root.transform);
			}
		}
	}

	// Duz yazilarin gorunmez kutusu altindaki dugmeyi (orn. START) kapatiyordu; dokunus alttakine gecsin.
	private static void LetTouchesThroughTexts(Scene scene)
	{
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			foreach (Graphic graphic in root.GetComponentsInChildren<Graphic>(true))
			{
				bool isText = graphic is Text || graphic is TMPro.TMP_Text;
				// Oyun ici resimler kontrollerin onunu kapatmasin.
				Canvas owner = graphic.GetComponentInParent<Canvas>(true);
				Button above = graphic.GetComponentInParent<Button>(true);
				bool picture = owner != null && owner.name == "Hud" && above == null;
				// Mod dugmesinin altinda acilan isim kutusu yandaki dugmenin ustune tasiyor; basisi yutmasin.
				if (scene.name == "MainMenu" && above != null && graphic.GetComponent<Selectable>() == null && above.targetGraphic != graphic)
				{
					picture = true;
				}
				// Menudeki karakter resimleri bos birer dugme; yandaki mod dugmesinin ustune tasip basisi yutuyordu.
				Button button = scene.name == "MainMenu" ? graphic.GetComponent<Button>() : null;
				bool empty = button != null && button.onClick.GetPersistentEventCount() == 0;
				if (isText || picture || empty)
				{
					graphic.raycastTarget = false;
				}
			}
		}
	}

	// Oyun ekrani: PC'de 16:9'da gorunen boyut korunur, parcalar telefonun kenarlarina yaslanir.
	public static void FixHud(GameControllerScript game)
	{
		if (game.player == null || game.player.hud == null || game.notebookCount == null)
		{
			return;
		}
		const float height = 392.7f;
		CanvasScaler scaler = game.player.hud.GetComponent<CanvasScaler>();
		if (scaler == null)
		{
			return;
		}
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		scaler.referenceResolution = new Vector2(height * Design, height);
		float aspect = (float)Mathf.Max(Screen.width, Screen.height) / Mathf.Min(Screen.width, Screen.height);
		float half = height * Mathf.Max(aspect, Design) * 0.5f;
		float extra = half - height * Design * 0.5f;
		// Mobil dugmeler 480 birim yukseklige gore, bu ekran 392.7.
		const float k = height / 480f;
		Transform box = game.notebookCount.transform.parent;
		Move(box, "NotebookCount", 30f - extra);
		foreach (string name in new[] { "ItemBG", "ItemImages", "ItemSlots", "ItemText" })
		{
			Move(box, name, extra - 8f);
		}
		if (game.itemSelect != null)
		{
			RectTransform frame = game.itemSelect.parent as RectTransform;
			frame.anchoredPosition += new Vector2(extra - 8f, 0f);
		}
		// Kosu cubugu joystigin sagina: gorunen sol kenari -351.
		float staminaLeft = 183f * k;
		Move(box, "StaminometerPrefab", 351f - half + staminaLeft);
		// Uzaklik kutusu kos/ayna dugmelerinin altinda kalmasin.
		RectTransform meter = box.Find("metre") as RectTransform;
		if (meter != null)
		{
			float left = -half + staminaLeft + 213f;
			float right = half - 300f * k;
			meter.localScale = Vector3.one;
			meter.anchoredPosition = right - left > 190f ? new Vector2((left + right) * 0.5f, -162f) : new Vector2(half - 105f, 15f);
		}
		Canvas.ForceUpdateCanvases();
	}

	private static void Move(Transform box, string name, float x)
	{
		RectTransform part = box.Find(name) as RectTransform;
		if (part != null)
		{
			part.anchoredPosition += new Vector2(x, 0f);
		}
	}

	// Arka plan tum ekranda kalir, geri kalan her sey ortada 16:9 bir cerceveye alinir.
	private static void Frame(Transform canvas, float width)
	{
		List<Transform> parts = new List<Transform>();
		foreach (Transform child in canvas)
		{
			if (child is RectTransform && child.name != "Background")
			{
				parts.Add(child);
			}
		}
		RectTransform frame = new GameObject("Cerceve", typeof(RectTransform)).GetComponent<RectTransform>();
		frame.gameObject.layer = canvas.gameObject.layer;
		frame.SetParent(canvas, false);
		frame.anchorMin = new Vector2(0.5f, 0f);
		frame.anchorMax = new Vector2(0.5f, 1f);
		frame.pivot = new Vector2(0.5f, 0.5f);
		frame.anchoredPosition = Vector2.zero;
		frame.sizeDelta = new Vector2(width, 0f);
		foreach (Transform part in parts)
		{
			part.SetParent(frame, false);
		}
		Widen(frame);
	}

	private static void Widen(Transform parent)
	{
		foreach (Transform child in parent)
		{
			if (child.name == "Image" && child is RectTransform rect && rect.childCount == 0 && rect.sizeDelta.x > 800f)
			{
				rect.sizeDelta = new Vector2(rect.sizeDelta.x * 1.7f, rect.sizeDelta.y);
			}
		}
	}
}
