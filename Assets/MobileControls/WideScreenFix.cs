using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyunun ekranlari 16:9 bilgisayara gore dizilmis; telefonda yazilar dokunmatik dugmelerin altinda kalmasin.
public static class WideScreenFix
{
	public static void Apply(Scene scene)
	{
		LetTouchesThroughTexts(scene);
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			CanvasScaler scaler = root.GetComponent<CanvasScaler>();
			if (scaler == null)
			{
				continue;
			}
			if (scene.name == "GameOver" && scaler.uiScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize)
			{
				scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
				scaler.referenceResolution = new Vector2(800f, 600f);
				scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			}
		}
	}

	// Oyun ici yazilar: bilgisayardaki gibi 640x360'lik alan ekran yuksekligini doldursun.
	public static void FixHud(GameControllerScript game, GameObject rig)
	{
		if (game.itemSelect == null || game.notebookCount == null)
		{
			return;
		}
		Transform hud = game.itemSelect.parent;
		CanvasScaler scaler = hud.GetComponentInParent<CanvasScaler>();
		if (scaler == null)
		{
			return;
		}
		scaler.referenceResolution = new Vector2(640f, 360f);
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		float aspect = (float)Mathf.Max(Screen.width, Screen.height) / Mathf.Min(Screen.width, Screen.height);
		float width = 360f * Mathf.Max(aspect, 16f / 9f);

		// Kosu cubugu joystigin altindaydi; joystigin sagina al.
		float right = -width * 0.5f + 140f + 311f;
		Move(hud.Find("StaminometerPrefab"), right, 4f);
		Move(hud.Find("Warning"), right, 4f);
		// Metre olcer kosma dugmelerinin altindaydi; defter sayacinin altina al.
		foreach (Transform child in hud)
		{
			RectTransform rect = child as RectTransform;
			if (rect == null)
			{
				continue;
			}
			bool distance = child.name == "Distance" || child.name == "Title";
			bool box = child.name == "Image" && rect.anchorMin == new Vector2(1f, 0f);
			if (distance || box)
			{
				Move(child, -348f, 253f);
			}
			// Tam ekran resimler genis ekranin kenarlarini da kaplasin.
			if ((child.name == "Flash" || child.name == "Image") && rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one && rect.sizeDelta.x > 400f)
			{
				rect.sizeDelta = new Vector2(Mathf.Max(rect.sizeDelta.x, width - 100f), rect.sizeDelta.y);
			}
		}
		// Duraklatma dugmesi esya cubugunun ustune biniyordu; esya adinin altina al.
		foreach (RectTransform part in rig.GetComponentsInChildren<RectTransform>(true))
		{
			if (part.name == "Pause")
			{
				part.anchoredPosition = new Vector2(-37f, -165f);
			}
		}
	}

	// Duz yazilarin gorunmez kutusu altindaki dugmeyi kapatmasin; dokunus alttakine gecsin.
	private static void LetTouchesThroughTexts(Scene scene)
	{
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			foreach (Graphic graphic in root.GetComponentsInChildren<Graphic>(true))
			{
				bool isText = graphic is Text || graphic is TMPro.TMP_Text;
				// Dugme yazisi da dugmenin disina tasiyor, yandaki modu kapatiyordu.
				if (isText)
				{
					graphic.raycastTarget = false;
				}
			}
		}
	}

	private static void Move(Transform child, float x, float y)
	{
		RectTransform rect = child as RectTransform;
		if (rect != null)
		{
			rect.anchoredPosition += new Vector2(x, y);
		}
	}
}
