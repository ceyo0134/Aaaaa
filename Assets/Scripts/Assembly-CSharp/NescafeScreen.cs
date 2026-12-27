using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bilgisayarda acilan pencereler (uyari kutusu, UNKNOWN.txt, yeniden baslatma) telefonda oyunun icinde gosterilir.
public class NescafeScreen : MonoBehaviour
{
	private float timeLeft;

	public static void Show(string message, float size, Color textColor, Color background, float seconds, bool small, AudioClip clip)
	{
		GameObject root = new GameObject("NescafeScreen");
		DontDestroyOnLoad(root);
		Canvas canvas = root.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 500;
		CanvasScaler scaler = root.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(640f, 360f);
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

		RectTransform box = new GameObject("Box", typeof(RectTransform)).GetComponent<RectTransform>();
		box.SetParent(root.transform, false);
		if (small)
		{
			box.anchoredPosition = new Vector2(Random.Range(-60f, 60f), Random.Range(-20f, 50f));
			box.sizeDelta = new Vector2(340f, 110f);
		}
		else
		{
			box.anchorMin = Vector2.zero;
			box.anchorMax = Vector2.one;
			box.offsetMin = Vector2.zero;
			box.offsetMax = Vector2.zero;
		}
		Image image = box.gameObject.AddComponent<Image>();
		image.color = background;
		image.raycastTarget = false;

		RectTransform label = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
		label.SetParent(box, false);
		label.anchorMin = Vector2.zero;
		label.anchorMax = Vector2.one;
		label.offsetMin = new Vector2(10f, 6f);
		label.offsetMax = new Vector2(-10f, -6f);
		TextMeshProUGUI text = label.gameObject.AddComponent<TextMeshProUGUI>();
		text.text = message;
		text.fontSize = size;
		text.color = textColor;
		text.alignment = TextAlignmentOptions.Center;
		text.overflowMode = TextOverflowModes.Truncate;
		text.raycastTarget = false;

		if (clip != null)
		{
			AudioSource source = root.AddComponent<AudioSource>();
			source.spatialBlend = 0f;
			source.clip = clip;
			source.Play();
		}
		root.AddComponent<NescafeScreen>().timeLeft = seconds;
	}

	private void Update()
	{
		// Oyun durmusken de saysin.
		timeLeft -= Time.unscaledDeltaTime;
		if (timeLeft <= 0f)
		{
			Destroy(gameObject);
		}
	}
}
