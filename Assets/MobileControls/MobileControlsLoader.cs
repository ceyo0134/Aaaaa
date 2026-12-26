using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyun sahnesi açılınca dokunmatik kontrolleri ekler. Sahne dosyalarına dokunmaz.
public static class MobileControlsLoader
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		TestHelper.ReadRequest();
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	// Envanteri (cubuk, resimler, secim, isim) sag ust kosesi sabit kalacak sekilde buyutur.
	private static void EnlargeInventory(GameControllerScript game, float scale)
	{
		GameObject hud = GameObject.Find("Hud");
		if (hud == null || game.itemSelect == null)
		{
			return;
		}
		RectTransform parent = game.itemSelect.parent as RectTransform;
		if (parent == null)
		{
			return;
		}
		RectTransform slots = parent.Find("ItemSlots") as RectTransform;
		if (slots == null)
		{
			return;
		}
		Canvas.ForceUpdateCanvases();
		Vector2 size = parent.rect.size;
		RectTransform box = new GameObject("BuyukEnvanter", typeof(RectTransform)).GetComponent<RectTransform>();
		box.SetParent(parent, false);
		box.SetSiblingIndex(slots.GetSiblingIndex());
		box.anchorMin = Vector2.zero;
		box.anchorMax = Vector2.one;
		box.pivot = new Vector2(1f + slots.anchoredPosition.x / size.x, 1f + slots.anchoredPosition.y / size.y);
		box.offsetMin = Vector2.zero;
		box.offsetMax = Vector2.zero;
		// Oyundaki cizim sirasi korunmali: secim karesi esya resimlerinin arkasinda kalir.
		string[] names = { "ItemBG", "ItemSlots", "ItemImages", "ItemSelect", "ItemText" };
		System.Collections.Generic.List<Transform> parts = new System.Collections.Generic.List<Transform>();
		foreach (Transform child in parent)
		{
			if (System.Array.IndexOf(names, child.name) >= 0)
			{
				parts.Add(child);
			}
		}
		foreach (Transform part in parts)
		{
			part.SetParent(box, false);
		}
		box.localScale = new Vector3(scale, scale, 1f);
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		// Genis telefon ekraninda menu ve yazilar tasmasin.
		foreach (CanvasScaler scaler in Resources.FindObjectsOfTypeAll<CanvasScaler>())
		{
			if (scaler.gameObject.scene.IsValid() && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
			{
				scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			}
		}

		if (scene.name == "MainMenu")
		{
			AddCreditsLine();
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
		EnlargeInventory(game, 1.25f);
		MoveDistanceText();
		GameObject rig = Object.Instantiate(prefab);
		rig.AddComponent<MobileControlsVisibility>();
		TestHelper.AttachIfRequested(rig, game);
		Debug.Log("Mobil kontroller eklendi");
		foreach (ItemImageScript image in rig.GetComponentsInChildren<ItemImageScript>(true))
		{
			image.gs = game;
			// Button, resmin ust nesnesinde.
			Button button = image.GetComponentInParent<Button>(true);
			if (button != null)
			{
				button.onClick.AddListener(delegate
				{
					Debug.Log("Esya dugmesi: yuva " + game.itemSelected + " esya " + game.item[game.itemSelected]);
					game.UseItem();
				});
			}
			else
			{
				Debug.LogError("Esya dugmesi bulunamadi");
			}
		}
	}

	// "BAY OTTO SENDEN ... METRE UZAK" kutusu sag altta dugmelerin altinda kaliyordu; ust ortaya tasi.
	private static void MoveDistanceText()
	{
		DistanceScript distance = Object.FindObjectOfType<DistanceScript>();
		if (distance == null || distance.distanceText == null)
		{
			return;
		}
		RectTransform box = distance.distanceText.transform.parent as RectTransform;
		if (box == null || box.GetComponent<Image>() == null)
		{
			box = distance.distanceText.rectTransform;
		}
		RectTransform label = distance.distanceText.rectTransform;
		if (box != label)
		{
			// Kutu defter sayacina binmesin: yazi kadar olsun.
			box.sizeDelta = new Vector2(350f, 30f);
			label.anchorMin = Vector2.zero;
			label.anchorMax = Vector2.one;
			label.offsetMin = Vector2.zero;
			label.offsetMax = Vector2.zero;
			distance.distanceText.alignment = TMPro.TextAlignmentOptions.Center;
		}
		Canvas.ForceUpdateCanvases();
		Vector3[] corners = new Vector3[4];
		box.GetWorldCorners(corners);
		box.position += new Vector3(Screen.width * 0.5f - (corners[0].x + corners[2].x) * 0.5f, Screen.height - corners[1].y, 0f);
	}

	// Yapimcilar resmindeki listenin altina bir satir ekler.
	private static void AddCreditsLine()
	{
		RawImage page = null;
		foreach (RawImage image in Resources.FindObjectsOfTypeAll<RawImage>())
		{
			if (image.gameObject.scene.IsValid() && image.name == "Credits")
			{
				page = image;
			}
		}
		TMPro.TMP_FontAsset font = null;
		foreach (TMPro.TMP_Text text in Resources.FindObjectsOfTypeAll<TMPro.TMP_Text>())
		{
			if (text.gameObject.scene.IsValid() && text.font != null && text.font.name.StartsWith("COMIC"))
			{
				font = text.font;
				break;
			}
		}
		if (page == null || font == null)
		{
			Debug.LogError("Credits satiri eklenemedi");
			return;
		}
		TMPro.TextMeshProUGUI line = new GameObject("MobilYapimci", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
		line.transform.SetParent(page.transform, false);
		line.font = font;
		line.text = "Mobil Yapimci: ceyo0134";
		line.fontSize = 20f;
		line.color = Color.white;
		line.alignment = TMPro.TextAlignmentOptions.Center;
		line.raycastTarget = false;
		RectTransform rect = line.rectTransform;
		rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = new Vector2(500f, 32f);
		rect.anchoredPosition = new Vector2(0f, 31f);
	}
}
