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
			if (root.name == "MainMenu")
			{
				FixTitle(root.transform, height * aspect);
			}
			else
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
				// Karakter resmi START ve MENU'nun, oyun ici resimler kontrollerin onunu kapatmasin.
				bool picture = graphic.name == "MENU DESE" || (root.name == "Hud" && graphic.color.a < 1f) || (root.name == "Hud" && graphic.name == "Image");
				if ((isText || picture) && graphic.GetComponentInParent<Selectable>(true) == null)
				{
					graphic.raycastTarget = false;
				}
			}
		}
	}

	// Acilis perdesi genis ekranin kenarlarini da kapatsin.
	private static void FixTitle(Transform menu, float width)
	{
		foreach (Transform child in menu)
		{
			if (child.name.StartsWith("Giri"))
			{
				RectTransform curtain = (RectTransform)child;
				curtain.sizeDelta = new Vector2(Mathf.Max(curtain.sizeDelta.x, width + 60f), curtain.sizeDelta.y);
			}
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
