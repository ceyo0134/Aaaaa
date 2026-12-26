using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyun sahnesi acilinca dokunmatik kontrolleri ekler.
public static class MobileControlsLoader
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		// Android varsayilan olarak 30 FPS'te calisir; PC'deki gibi 60 olsun.
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
		TestHelper.ReadRequest();
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		MobileInput.menuOpen = false;
		// Genis telefon ekraninda menu ve yazilar tasmasin.
		foreach (CanvasScaler scaler in Resources.FindObjectsOfTypeAll<CanvasScaler>())
		{
			if (scaler.gameObject.scene.IsValid() && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
			{
				scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
				if (scaler.isActiveAndEnabled)
				{
					// Yeni olcek hemen uygulansin.
					scaler.enabled = false;
					scaler.enabled = true;
				}
			}
		}

		GameControllerScript game = Object.FindObjectOfType<GameControllerScript>();
		if (game == null)
		{
			return;
		}
		GameObject prefab = Resources.Load<GameObject>("CF2-Rig");
		if (prefab == null)
		{
			Debug.LogError("CF2-Rig bulunamadi");
			return;
		}
		EnlargeHotbar(game);
		DarkenBehindTexts(game);
		GameObject rig = Object.Instantiate(prefab);
		rig.AddComponent<MobileControlsVisibility>();
		ArrangeButtons(rig, game);
		TestHelper.AttachIfRequested(rig, game);
		Debug.Log("Mobil kontroller eklendi");
	}

	// 9 yuvali cubugu, alt orta noktasi sabit kalacak sekilde parmakla basilabilecek boya getirir.
	private static void EnlargeHotbar(GameControllerScript game)
	{
		if (game.itemSelect == null)
		{
			return;
		}
		RectTransform holder = game.itemSelect.parent as RectTransform;
		RectTransform slots = holder != null ? holder.Find("ItemSlots") as RectTransform : null;
		if (slots == null)
		{
			Debug.LogError("Envanter cubugu bulunamadi");
			return;
		}
		Canvas.ForceUpdateCanvases();
		RectTransform canvas = holder.GetComponentInParent<Canvas>(true).rootCanvas.transform as RectTransform;
		// Solda dayaniklilik, sagda can cubuguna yer kalsin.
		float scale = Mathf.Clamp((canvas.rect.width - 260f) / slots.rect.width, 1f, 1.42f);
		Vector3[] corners = new Vector3[4];
		slots.GetWorldCorners(corners);
		Vector3 bottom = (corners[0] + corners[3]) * 0.5f;
		holder.localScale = new Vector3(holder.localScale.x * scale, holder.localScale.y * scale, 1f);
		slots.GetWorldCorners(corners);
		holder.position += bottom - (corners[0] + corners[3]) * 0.5f;
	}

	// Desenli duvarlarin ustunde yazilar okunsun.
	private static void DarkenBehindTexts(GameControllerScript game)
	{
		Transform pause = game.pauseMenu != null ? game.pauseMenu.transform : null;
		if (pause == null)
		{
			return;
		}
		RectTransform full = AddShade(pause);
		full.anchorMin = full.anchorMax = new Vector2(0.5f, 0.5f);
		full.sizeDelta = new Vector2(3000f, 3000f);
		Transform rope = pause.parent != null ? pause.parent.Find("JumpRope") : null;
		if (rope == null)
		{
			Debug.LogError("JumpRope bulunamadi");
			return;
		}
		foreach (string name in new string[] { "Instructions", "JumpCount" })
		{
			RectTransform text = rope.Find(name) as RectTransform;
			if (text == null)
			{
				continue;
			}
			RectTransform shade = AddShade(rope);
			shade.anchorMin = text.anchorMin;
			shade.anchorMax = text.anchorMax;
			shade.pivot = text.pivot;
			shade.anchoredPosition = text.anchoredPosition;
			shade.sizeDelta = text.sizeDelta;
			shade.localScale = text.localScale;
		}
	}

	private static RectTransform AddShade(Transform parent)
	{
		GameObject shade = new GameObject("Karartma", typeof(RectTransform), typeof(Image));
		shade.layer = parent.gameObject.layer;
		shade.transform.SetParent(parent, false);
		shade.transform.SetAsFirstSibling();
		Image image = shade.GetComponent<Image>();
		image.color = new Color(0f, 0f, 0f, 0.65f);
		image.raycastTarget = false;
		return shade.transform as RectTransform;
	}

	private static void ArrangeButtons(GameObject rig, GameControllerScript game)
	{
		Transform panel = rig.transform.Find("CF2-Canvas/CF2-Panel");
		if (panel == null)
		{
			Debug.LogError("CF2-Panel bulunamadi");
			return;
		}
		// Eski 5 yuvali envanterin dugmeleri bu oyunda yok.
		foreach (MobileInventoryButtonsSafeArea old in rig.GetComponentsInChildren<MobileInventoryButtonsSafeArea>(true))
		{
			old.enabled = false;
			Object.Destroy(old);
		}
		for (int i = 0; i < 5; i++)
		{
			Transform item = panel.Find("Item" + i);
			if (item != null)
			{
				item.gameObject.SetActive(false);
			}
		}
		// Bakma alani tum ekran olsun ama diger dugmelerin altinda kalsin.
		RectTransform look = panel.Find("TrackPad") as RectTransform;
		if (look != null)
		{
			look.anchorMin = Vector2.zero;
			look.SetAsFirstSibling();
		}
		RawImage icon = null;
		foreach (ItemImageScript image in rig.GetComponentsInChildren<ItemImageScript>(true))
		{
			icon = image.sprite;
			image.enabled = false;
			Object.Destroy(image);
			Button button = image.GetComponentInParent<Button>(true);
			if (button == null)
			{
				Debug.LogError("Esya dugmesi bulunamadi");
				continue;
			}
			RectTransform rect = button.transform as RectTransform;
			if (rect.parent == panel)
			{
				rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
				rect.pivot = new Vector2(0.5f, 0.5f);
				rect.anchoredPosition = new Vector2(-58f, 158f);
			}
			else
			{
				Debug.LogError("Esya dugmesi panelde degil: " + rect.parent.name);
			}
			button.onClick.AddListener(delegate
			{
				Debug.Log("Esya dugmesi: yuva " + game.itemSelected + " esya " + game.item[game.itemSelected]);
				game.UseItem();
			});
		}
		rig.AddComponent<MobileHotbar>().Setup(game, panel as RectTransform, icon);
	}
}
