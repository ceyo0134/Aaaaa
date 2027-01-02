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
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			foreach (RectTransform part in root.GetComponentsInChildren<RectTransform>(true))
			{
				// 16:9 arka plan resmi genis telefonda kenarlari bos birakmasin.
				if (aspect > Design && (part.name == "TitleImage" || part.name == "WOW"))
				{
					part.localScale *= aspect / Design;
				}
				// Oyunda karsiligi olmayan ayar.
				if (part.name == "UISizeButton")
				{
					part.gameObject.SetActive(false);
				}
				// Duraklatma perdesi butun ekrani kaplasin.
				if (part.name == "BG Blocker")
				{
					part.sizeDelta = new Vector2(3000f, 2000f);
				}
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

	// Oyun ekrani: PC'de 16:9'daki boya yakin (1.2 kat) ve dokunmatik dugmelerle cakismayacak yerlesim.
	public static void FixHud(GameControllerScript game)
	{
		if (game.player == null || game.player.hud == null)
		{
			return;
		}
		CanvasScaler scaler = game.player.hud.GetComponent<CanvasScaler>();
		if (scaler == null)
		{
			return;
		}
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		scaler.referenceResolution = new Vector2(400f * Design, 400f);
		Transform hud = game.player.hud.transform;
		Move(hud, "NotebookCount", 25f);
		// Kosu cubugu joystigin sagina.
		Move(hud, "StaminaSlider", 142f);
		// Uzaklik yazilari kos/ayna dugmelerinin altinda kaliyordu; esya adinin altina alinir.
		foreach (string name in new[] { "DistanceText", "DistanceText1", "DistanceText2", "DistanceText3", "DistanceText4" })
		{
			RectTransform text = hud.Find(name) as RectTransform;
			if (text != null)
			{
				text.anchorMin = Vector2.one;
				text.anchorMax = Vector2.one;
				text.pivot = Vector2.one;
				text.anchoredPosition = new Vector2(-10f, name == "DistanceText2" ? -170f : -110f);
			}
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
}
