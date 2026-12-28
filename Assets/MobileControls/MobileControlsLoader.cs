using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyun sahnesi açılınca dokunmatik kontrolleri ekler. Sahne dosyalarına dokunmaz.
public static class MobileControlsLoader
{
	private const float InventoryScale = 1.15f;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		// Android varsayilan olarak 30 FPS'te calisir; PC'deki gibi 60 olsun.
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	// Envanteri (cubuk, resimler, secim, isim) sag ust kosesi sabit kalacak sekilde buyutur.
	private static RectTransform EnlargeInventory(GameControllerScript game, float scale)
	{
		GameObject hud = GameObject.Find("Hud");
		if (hud == null || game.itemSelect == null)
		{
			return null;
		}
		RectTransform parent = game.itemSelect.parent as RectTransform;
		if (parent == null)
		{
			return null;
		}
		RectTransform slots = parent.Find("ItemSlots") as RectTransform;
		if (slots == null)
		{
			return null;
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
		return box;
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		WideScreenFix.Apply(scene);

		GameControllerScript game = Object.FindObjectOfType<GameControllerScript>();
		if (game == null)
		{
			return;
		}
		// Bu tuslar telefonda tanimli degil: "Interact" ekranin her yerine dokununca calisir, "Item" her karede hata verir.
		game.mobileItemButtonName = "";
		game.mobileInteractButtonName = "";
		GameObject prefab = Resources.Load<GameObject>("CF2-Rig");
		if (prefab == null)
		{
			Debug.LogError("CF2-Rig bulunamadi");
			return;
		}
		RectTransform inventory = EnlargeInventory(game, InventoryScale);
		WideScreenFix.FixHud(inventory);
		GameObject rig = Object.Instantiate(prefab);
		rig.AddComponent<MobileControlsVisibility>();
		RectTransform pause = rig.transform.Find("CF2-Canvas/CF2-Panel/Pause") as RectTransform;
		if (pause != null)
		{
			// Buyutulmus envanterin solunda dursun.
			pause.anchoredPosition = new Vector2(-352f - WideScreenFix.SafeInset(480f).y, pause.anchoredPosition.y);
		}
		Debug.Log("Mobil kontroller eklendi");
		foreach (ItemImageScript image in rig.GetComponentsInChildren<ItemImageScript>(true))
		{
			image.gs = game;
			// Button, resmin ust nesnesinde.
			Button button = image.GetComponentInParent<Button>(true);
			if (button != null)
			{
				button.onClick.AddListener(game.MobilItemKullan);
			}
			else
			{
				Debug.LogError("Esya dugmesi bulunamadi");
			}
		}
	}
}
