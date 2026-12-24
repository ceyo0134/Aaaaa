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
		// Android varsayilani 30 FPS; PC'deki gibi akici olsun.
		Application.targetFrameRate = 60;
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		TestHelper.ReadRequest();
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
			AddCreditsCard();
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
				if (rect.name == "Credits" && rect.sizeDelta.x > 850f)
				{
					// Credits arka plani ekranin tamamini kaplasin.
					rect.anchorMin = Vector2.zero;
					rect.anchorMax = Vector2.one;
					rect.offsetMin = Vector2.zero;
					rect.offsetMax = Vector2.zero;
					continue;
				}
				float shift = 0f;
				float center = rect.anchoredPosition.x + (0.5f - rect.pivot.x) * rect.sizeDelta.x;
				if (rect.anchorMin.x == 0f && center >= 100f)
				{
					shift = -426.67f;
				}
				else if (rect.anchorMin.x == 1f && center <= -100f)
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

	// Credits'in ikinci sayfasina diger kanallarin yanina mobil yapimcinin karti.
	private static void AddCreditsCard()
	{
		RectTransform left = null;
		RectTransform right = null;
		foreach (OpenChromeLink link in Resources.FindObjectsOfTypeAll<OpenChromeLink>())
		{
			if (!link.gameObject.scene.IsValid() || link.transform.parent == null || link.transform.parent.name != "Credits2")
			{
				continue;
			}
			RectTransform rect = (RectTransform)link.transform;
			if (rect.anchoredPosition.x < 0f)
			{
				left = rect;
			}
			else
			{
				right = rect;
			}
		}
		Texture2D normal = Resources.Load<Texture2D>("CeyoProfil");
		Texture2D selected = Resources.Load<Texture2D>("CeyoProfilSecili");
		if (left == null || right == null || normal == null || selected == null)
		{
			Debug.LogError("Credits karti eklenemedi");
			return;
		}
		Transform page = left.parent;
		RectTransform card = Object.Instantiate(left, page);
		card.name = "CeyoKart";
		left.anchoredPosition = new Vector2(-253f, left.anchoredPosition.y);
		right.anchoredPosition = new Vector2(253f, right.anchoredPosition.y);
		card.anchoredPosition = new Vector2(0f, left.anchoredPosition.y);
		card.sizeDelta = new Vector2(200f, 192f);
		card.GetComponent<OpenChromeLink>().link = "https://youtube.com/@ceyo0134_yt";
		ImageHoverSprite hover = card.GetComponent<ImageHoverSprite>();
		hover.normalSprite = ToSprite(normal);
		hover.hoverSprite = ToSprite(selected);
		hover.image.sprite = hover.normalSprite;

		foreach (TMPro.TMP_Text title in page.GetComponentsInChildren<TMPro.TMP_Text>(true))
		{
			if (title.text != null && title.text.StartsWith("Fareni"))
			{
				TMPro.TMP_Text line = Object.Instantiate(title, page);
				line.name = "CeyoKartYazi";
				line.text = "Mobil Yapimci: ceyo0134";
				line.fontSize = 24f;
				line.raycastTarget = false;
				line.rectTransform.anchorMin = line.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
				line.rectTransform.pivot = new Vector2(0.5f, 0.5f);
				line.rectTransform.sizeDelta = new Vector2(400f, 36f);
				line.rectTransform.anchoredPosition = new Vector2(0f, -101f);
				break;
			}
		}
		Debug.Log("Credits karti eklendi");
	}

	private static Sprite ToSprite(Texture2D texture)
	{
		return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
	}
}
