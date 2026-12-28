using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyunun ekranlari 16:9 bilgisayara gore dizilmis; daha genis telefonda parcalar kaymasin, tasmasin.
public static class WideScreenFix
{
	private const float Design = 16f / 9f;

	private static float Aspect
	{
		get { return (float)Mathf.Max(Screen.width, Screen.height) / Mathf.Min(Screen.width, Screen.height); }
	}

	public static void Apply(Scene scene)
	{
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			foreach (CanvasScaler scaler in root.GetComponentsInChildren<CanvasScaler>(true))
			{
				FixScaler(scaler);
			}
			LetTouchesThrough(root);
			if (scene.name == "MainMenu")
			{
				FixMenu(root);
			}
		}
		if (Aspect > Design + 0.01f)
		{
			// Sabit genislikteki arka planlar ekranin kenarlarini da kaplasin.
			float wide = Aspect / Design;
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				Widen(root.transform, "BG Blocker", wide);
				Widen(root.transform, "Rope", wide);
				Widen(root.transform, "FallingMainMenu", wide);
				if (scene.name == "Results")
				{
					Widen(root.transform, "BackGround", wide);
				}
			}
		}
	}

	private static void FixScaler(CanvasScaler scaler)
	{
		if (scaler.uiScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize && scaler.gameObject.scene.name == "GameOver")
		{
			// Piksel boyutlu ekran telefonda minicik kaliyor.
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(960f, 540f);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			return;
		}
		if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
		{
			return;
		}
		if (scaler.screenMatchMode == CanvasScaler.ScreenMatchMode.Shrink)
		{
			// "Shrink" 16:9 ekranda genisligi doldurup ust ve alttan kirpiyor; gorunen o alan (640x360) her telefonda sigsin.
			Vector2 size = scaler.referenceResolution;
			scaler.referenceResolution = new Vector2(size.x, size.x / Design);
		}
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
	}

	private static void FixMenu(GameObject root)
	{
		if (root.name == "MainMenu")
		{
			Show(root.transform, "Mobile Port Text", true);
		}
		else if (root.name == "OptionsMenu")
		{
			// Klavye tuslari yerine dokunmatik kontrollerin anlatimi.
			Show(root.transform, "ControlsButtonPC", false);
			Show(root.transform, "ControlsButtonMobile", true);
		}
		CanvasScaler scaler = root.GetComponent<CanvasScaler>();
		if (scaler == null || Aspect <= Design + 0.01f)
		{
			return;
		}
		// Kapali ekranlarin olculeri henuz hesaplanmadigi icin yukseklik ayardan bulunur (Expand).
		Vector2 reference = scaler.referenceResolution;
		float height = Mathf.Max(reference.y, reference.x / Aspect);
		Frame(root.transform, height * Design);
	}

	private static void Show(Transform root, string name, bool show)
	{
		Transform found = root.Find(name);
		if (found != null)
		{
			found.gameObject.SetActive(show);
		}
	}

	private static void Widen(Transform root, string name, float wide)
	{
		foreach (RectTransform child in root.GetComponentsInChildren<RectTransform>(true))
		{
			if (child.name == name)
			{
				Vector3 scale = child.localScale;
				child.localScale = new Vector3(scale.x * wide, scale.y, scale.z);
			}
		}
	}

	// Duz yazilarin gorunmez kutusu altindaki dugmeyi, oyun ici resimler de kontrolleri kapatmasin.
	private static void LetTouchesThrough(GameObject root)
	{
		foreach (Graphic graphic in root.GetComponentsInChildren<Graphic>(true))
		{
			// Geri dugmelerinin bir kismi yazinin kendisi; onlara dokunma.
			if (graphic.GetComponentInParent<Selectable>(true) != null)
			{
				continue;
			}
			bool isText = graphic is Text || graphic is TMPro.TMP_Text;
			Canvas canvas = graphic.canvas;
			bool picture = canvas != null && canvas.name == "Hud";
			if (isText || picture)
			{
				graphic.raycastTarget = false;
			}
		}
	}

	// Centik/kamera deligi payi: x sol, y sag; verilen ekran yuksekligi biriminde.
	public static Vector2 SafeInset(float height)
	{
		Rect safe = Screen.safeArea;
		float unit = Screen.height / height;
		return new Vector2(Mathf.Max(0f, safe.xMin), Mathf.Max(0f, Screen.width - safe.xMax)) / unit;
	}

	// Oyun ekrani: sayac ve mesafe sol ustte, envanter sag ustte, enerji cubugu dugmelerin arasinda.
	public static void FixHud(RectTransform inventory)
	{
		GameObject hud = GameObject.Find("Hud");
		Transform box = hud != null ? hud.transform.Find("HUD_ROTATOR") : null;
		if (box == null)
		{
			Debug.LogError("HUD_ROTATOR bulunamadi");
			return;
		}
		// Hud 640x360'lik alana gore dizili; fazla genislik iki kenara paylastirilir.
		float width = Mathf.Max(640f, 360f * Aspect);
		float edge = (width - 640f) * 0.5f;
		Vector2 safe = SafeInset(360f);
		float left = safe.x - edge;

		Move(box, "NotebookCount", left, 0f);
		Move(box, "Image", left - 334f, 268f);
		Move(box, "Text (TMP)", left - 334f, 268f);
		Move(box, "Text (TMP) (1)", left - 334f, 268f);
		foreach (FpsSayaci fps in box.GetComponentsInChildren<FpsSayaci>(true))
		{
			RectTransform text = fps.transform as RectTransform;
			// Olcekli 200'luk kutunun sol kenari sayacla ayni hizada.
			text.anchoredPosition = new Vector2(-263f + left, 62f);
		}
		RectTransform stamina = box.Find("StamInometer") as RectTransform;
		if (stamina != null)
		{
			// Joystick'in sagi.
			stamina.anchoredPosition = new Vector2(left - 96f, stamina.anchoredPosition.y);
		}
		if (inventory != null)
		{
			inventory.anchoredPosition += new Vector2(edge - safe.y, 0f);
		}
	}

	private static void Move(Transform box, string name, float x, float y)
	{
		RectTransform found = box.Find(name) as RectTransform;
		if (found != null)
		{
			found.anchoredPosition += new Vector2(x, y);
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
