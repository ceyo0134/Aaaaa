using UnityEngine;

public class CisimKaydir : MonoBehaviour
{
	[Header("Hız Ayarları")]
	public float yatayHiz = 250f;

	public float dikeyHiz = 140f;

	private RectTransform rectTransform;

	private RectTransform canvasRect;

	private Vector3[] cisimKoseleri = new Vector3[4];

	private Vector3[] canvasKoseleri = new Vector3[4];

	private void Start()
	{
		rectTransform = GetComponent<RectTransform>();
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			canvasRect = componentInParent.GetComponent<RectTransform>();
		}
		if (rectTransform != null && canvasRect != null)
		{
			SolUsteYerlestir();
		}
	}

	private void Update()
	{
		if (!(rectTransform == null) && !(canvasRect == null))
		{
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x += yatayHiz * Time.unscaledDeltaTime;
			anchoredPosition.y -= dikeyHiz * Time.unscaledDeltaTime;
			rectTransform.anchoredPosition = anchoredPosition;
			rectTransform.GetWorldCorners(cisimKoseleri);
			canvasRect.GetWorldCorners(canvasKoseleri);
			bool flag = cisimKoseleri[0].x > canvasKoseleri[2].x;
			bool flag2 = cisimKoseleri[2].y < canvasKoseleri[0].y;
			if (flag | flag2)
			{
				SolUsteYerlestir();
			}
		}
	}

	private void SolUsteYerlestir()
	{
		rectTransform.GetWorldCorners(cisimKoseleri);
		canvasRect.GetWorldCorners(canvasKoseleri);
		_ = ref cisimKoseleri[2];
		_ = ref cisimKoseleri[0];
		_ = ref cisimKoseleri[2];
		_ = ref cisimKoseleri[0];
		Vector3 vector = canvasKoseleri[1] - cisimKoseleri[3];
		rectTransform.position += vector;
	}
}
