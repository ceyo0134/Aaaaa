using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class MinecraftSplashText : MonoBehaviour
{
	[Header("Animasyon (Minecraft Tarzı)")]
	public float nabizHizi = 5.5f;

	public float nabizGenisligi = 0.08f;

	public bool unscaledZamanKullan = true;

	[Header("Mobil Port Görünürlüğü")]
	public bool sadeceMobilPorttaGoster;

	public GameObject mobilKontrolObjesi;

	private TMP_Text tmpText;

	private Text legacyText;

	private Vector3 temelOlcek;

	private void Awake()
	{
		tmpText = GetComponent<TMP_Text>();
		legacyText = GetComponent<Text>();
		temelOlcek = ((base.transform.localScale == Vector3.zero) ? Vector3.one : base.transform.localScale);
	}

	private void OnEnable()
	{
		MobilDurumunuGuncelle();
	}

	private void Update()
	{
		if (MobilDurumunuGuncelle())
		{
			float num = (unscaledZamanKullan ? Time.unscaledTime : Time.time);
			float num2 = 1f + Mathf.Abs(Mathf.Sin(num * nabizHizi)) * nabizGenisligi;
			base.transform.localScale = temelOlcek * num2;
		}
	}

	private bool MobilDurumunuGuncelle()
	{
		bool flag = true;
		if (sadeceMobilPorttaGoster)
		{
			flag = mobilKontrolObjesi != null && mobilKontrolObjesi.activeInHierarchy;
		}
		if (tmpText != null && tmpText.enabled != flag)
		{
			tmpText.enabled = flag;
		}
		if (legacyText != null && legacyText.enabled != flag)
		{
			legacyText.enabled = flag;
		}
		return flag;
	}
}
