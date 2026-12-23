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

		// 854 birim genisligindeki arka planlar telefonda kenarlari bos birakiyor; ekrana yay.
		foreach (RectTransform rect in Resources.FindObjectsOfTypeAll<RectTransform>())
		{
			if (rect.gameObject.scene.IsValid() && rect.name.StartsWith("Background") && Mathf.Abs(rect.sizeDelta.x - 854f) < 1f && rect.parent != null && rect.parent.GetComponent<CanvasScaler>() != null)
			{
				rect.anchorMin = Vector2.zero;
				rect.anchorMax = Vector2.one;
				rect.offsetMin = Vector2.zero;
				rect.offsetMax = Vector2.zero;
			}
		}

		// Sag taraftaki menu yazilari sol kenara bagli; genis ekranda karakterin ustune kaymasin diye sag kenara bagla.
		if (scene.name == "MainMenu")
		{
			foreach (RectTransform rect in Resources.FindObjectsOfTypeAll<RectTransform>())
			{
				if (rect.gameObject.scene.IsValid() && rect.parent != null && rect.parent.name == "MainMenu" && rect.anchorMin.x == 0f && rect.anchorMax.x == 0f && rect.anchoredPosition.x > 600f)
				{
					Vector2 position = rect.anchoredPosition;
					rect.anchorMin = new Vector2(1f, rect.anchorMin.y);
					rect.anchorMax = new Vector2(1f, rect.anchorMax.y);
					rect.anchoredPosition = new Vector2(position.x - 853.33f, position.y);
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
