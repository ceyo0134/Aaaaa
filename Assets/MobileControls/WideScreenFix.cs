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
				bool picture = root.name == "Hud" && graphic.GetComponentInParent<Button>(true) == null;
				if (isText || picture)
				{
					graphic.raycastTarget = false;
				}
			}
		}
	}

	// Oyun ekrani: metre olcer ve kosu cubugu dokunmatik dugmelerin altinda kalmasin.
	public static void FixHud(GameControllerScript game)
	{
		Canvas.ForceUpdateCanvases();
		float unit = Screen.height / 480f;
		Vector3[] corners = new Vector3[4];
		BaldiDistanceMeter meter = Object.FindObjectOfType<BaldiDistanceMeter>();
		RectTransform box = meter != null && meter.distanceText != null ? meter.distanceText.transform.parent as RectTransform : null;
		if (box != null && box.GetComponent<Image>() != null)
		{
			// Defter sayacinin altina.
			box.GetWorldCorners(corners);
			box.position += new Vector3(6f * unit - corners[0].x, Screen.height - 75f * unit - corners[1].y, 0f);
		}
		RectTransform stamina = game.player != null && game.player.staminaBar != null ? game.player.staminaBar.transform as RectTransform : null;
		if (stamina != null)
		{
			stamina.GetWorldCorners(corners);
			if (corners[0].x < 200f * unit)
			{
				stamina.position += new Vector3(200f * unit - corners[0].x, 0f, 0f);
			}
		}
		// Beyaz parlama ekranin kenarlarini da kaplasin.
		if (game.beyazEkran != null)
		{
			RectTransform flash = game.beyazEkran.rectTransform;
			flash.anchorMin = Vector2.zero;
			flash.anchorMax = Vector2.one;
			flash.offsetMin = Vector2.zero;
			flash.offsetMax = Vector2.zero;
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
	}
}
