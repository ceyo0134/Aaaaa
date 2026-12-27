using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyun sahnesi açılınca dokunmatik kontrolleri ekler. Sahne dosyalarına dokunmaz.
public static class MobileControlsLoader
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		// Android varsayilan olarak 30 FPS'te calisir; PC'deki gibi 60 olsun.
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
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

		WideScreenFix.Apply(scene);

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
		WideScreenFix.FixHud(game, rig);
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
