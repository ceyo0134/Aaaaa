using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyun sahnesi açılınca dokunmatik kontrolleri ekler. Sahne dosyalarına dokunmaz.
public static class MobileControlsLoader
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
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

		// Menu 853 birim genislige gore dizilmis; kenara bagli orta ogeler genis ekranda resimlerinden kaymasin.
		if (scene.name == "MainMenu")
		{
			foreach (RectTransform rect in Resources.FindObjectsOfTypeAll<RectTransform>())
			{
				if (!rect.gameObject.scene.IsValid() || rect.parent == null || rect.parent.GetComponent<CanvasScaler>() == null || rect.anchorMin.x != rect.anchorMax.x)
				{
					continue;
				}
				if (rect.name == "Background2")
				{
					// Soldaki koyu menu seridi ekranin kenarina kadar uzasin; icindeki dugme yerinde kalsin.
					const float extra = 200f;
					rect.offsetMin -= new Vector2(extra, 0f);
					foreach (RectTransform child in rect)
					{
						child.anchoredPosition += new Vector2(extra * 0.5f, 0f);
					}
					continue;
				}
				float shift = 0f;
				if (rect.anchorMin.x == 0f && rect.anchoredPosition.x >= 100f)
				{
					shift = -426.67f;
				}
				else if (rect.anchorMin.x == 1f && rect.anchoredPosition.x <= -100f)
				{
					shift = 426.67f;
				}
				if (shift != 0f)
				{
					Vector2 position = rect.anchoredPosition;
					rect.anchorMin = new Vector2(0.5f, rect.anchorMin.y);
					rect.anchorMax = new Vector2(0.5f, rect.anchorMax.y);
					rect.anchoredPosition = new Vector2(position.x + shift, position.y);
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
		EnlargeInventory(game, 1.25f);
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
}
