using UnityEngine;

public class İddleUİAnimation : MonoBehaviour
{
	[Header("Hareket Ayarları")]
	[Tooltip("Aşağı-yukarı gidip gelme hızı.")]
	public float hiz = 2.2f;

	[Tooltip("Merkez noktadan yukarı/aşağı ne kadar açılacağı (UI için piksel, 3D için birim).")]
	public float genislik = 14f;

	[Tooltip("Başlangıç faz kayması (birden fazla objede farklı zamanlamalar için).")]
	public float fazKaymasi;

	[Header("Zaman ve Menü Ayarı")]
	[Tooltip("Time.timeScale = 0 iken de (Pause/MainMenu) oynamaya devam etsin.")]
	public bool unscaledZamanKullan = true;

	[Header("İsteğe Bağlı Hafif Canlılık")]
	public bool hafifEğimEkle;

	public float egimAcisi = 2f;

	private RectTransform _rectTransform;

	private Vector2 _ilkAnchoredPos;

	private Vector3 _ilkLocalPos;

	private Quaternion _ilkRot;

	private bool _uiModu;

	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		_ilkRot = base.transform.localRotation;
		if (_rectTransform != null && GetComponent<CanvasRenderer>() != null)
		{
			_uiModu = true;
			_ilkAnchoredPos = _rectTransform.anchoredPosition;
		}
		else
		{
			_uiModu = false;
			_ilkLocalPos = base.transform.localPosition;
		}
	}

	private void OnEnable()
	{
		_ilkRot = base.transform.localRotation;
		if (_uiModu && _rectTransform != null)
		{
			_ilkAnchoredPos = _rectTransform.anchoredPosition;
		}
		else
		{
			_ilkLocalPos = base.transform.localPosition;
		}
	}

	private void Update()
	{
		float num = (unscaledZamanKullan ? Time.unscaledTime : Time.time);
		float y = Mathf.Sin(num * hiz + fazKaymasi) * genislik;
		if (_uiModu && _rectTransform != null)
		{
			_rectTransform.anchoredPosition = _ilkAnchoredPos + new Vector2(0f, y);
		}
		else
		{
			base.transform.localPosition = _ilkLocalPos + new Vector3(0f, y, 0f);
		}
		if (hafifEğimEkle)
		{
			float z = Mathf.Cos(num * hiz + fazKaymasi) * egimAcisi;
			base.transform.localRotation = _ilkRot * Quaternion.Euler(0f, 0f, z);
		}
	}

	private void OnDisable()
	{
		if (_uiModu && _rectTransform != null)
		{
			_rectTransform.anchoredPosition = _ilkAnchoredPos;
		}
		else
		{
			base.transform.localPosition = _ilkLocalPos;
		}
		base.transform.localRotation = _ilkRot;
	}
}
