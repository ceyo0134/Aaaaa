using UnityEngine;

public class UpdatePanelController : MonoBehaviour
{
	[Header("Ana Objeler")]
	[Tooltip("2. UI yani Update Ui objesi (aktiflik tiki hep açık kalacak).")]
	public GameObject updateUi;

	[Header("Görünürlük Ayarı")]
	[Tooltip("Açıkken CanvasGroup alpha/interactable ile gizler; kapalıysa ekrandan uzağa taşır.")]
	public bool canvasGroupIleGizle = true;

	[Tooltip("CanvasGroup kullanılmıyorsa gizlenince taşınacağı güvenli konum.")]
	public Vector2 gizliKonum = new Vector2(0f, -4000f);

	private RectTransform updateRect;

	private CanvasGroup canvasGroup;

	private Vector2 acikKonum;

	private bool konumKaydedildi;

	private void Awake()
	{
		if (updateUi == null)
		{
			updateUi = base.gameObject;
		}
		updateRect = updateUi.GetComponent<RectTransform>();
		canvasGroup = updateUi.GetComponent<CanvasGroup>();
		if (canvasGroupIleGizle && canvasGroup == null)
		{
			canvasGroup = updateUi.AddComponent<CanvasGroup>();
		}
		if (updateRect != null)
		{
			acikKonum = updateRect.anchoredPosition;
			konumKaydedildi = true;
		}
		updateUi.SetActive(value: true);
		KapatAmaTikiKoru();
	}

	public void UpdateUiAc()
	{
		if (!(updateUi == null))
		{
			updateUi.SetActive(value: true);
			updateRect?.SetAsLastSibling();
			if (canvasGroupIleGizle && canvasGroup != null)
			{
				canvasGroup.alpha = 1f;
				canvasGroup.interactable = true;
				canvasGroup.blocksRaycasts = true;
			}
			if (updateRect != null && konumKaydedildi)
			{
				updateRect.anchoredPosition = acikKonum;
			}
		}
	}

	public void KapatAmaTikiKoru()
	{
		if (!(updateUi == null))
		{
			updateUi.SetActive(value: true);
			if (canvasGroupIleGizle && canvasGroup != null)
			{
				canvasGroup.alpha = 0f;
				canvasGroup.interactable = false;
				canvasGroup.blocksRaycasts = false;
			}
			else if (updateRect != null)
			{
				updateRect.anchoredPosition = gizliKonum;
			}
		}
	}
}
