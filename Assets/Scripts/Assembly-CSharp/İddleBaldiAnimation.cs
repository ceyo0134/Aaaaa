using UnityEngine;
using UnityEngine.AI;

public class İddleBaldiAnimation : MonoBehaviour
{
	[Header("Hedef Görsel (Baldi'de Sprite/Model Alt Objesi)")]
	[Tooltip("Boş bırakılırsa otomatik SpriteRenderer/MeshRenderer alt objesi aranır; bulunamazsa bu obje oynar.")]
	public Transform hedefGorsel;

	[Header("Aşağı - Yukarı Hareket Ayarları")]
	[Tooltip("Zıplama / sekme hızı.")]
	public float hiz = 8f;

	[Tooltip("Yukarı-aşağı sekme yüksekliği (3D dünya birimi).")]
	public float yukseklik = 0.35f;

	[Tooltip("Başlangıç faz kayması.")]
	public float fazKaymasi;

	[Header("Baldi / Hareket Kontrolü")]
	[Tooltip("Açıkken Baldi dururken sekmez, sadece hareket ederken / NavMeshAgent hızı varken oynar.")]
	public bool sadeceHareketEderken = true;

	[Tooltip("Hareket algılama eşiği.")]
	public float hareketEsigi = 0.05f;

	[Tooltip("Time.timeScale = 0 iken de çalışsın mı?")]
	public bool unscaledZamanKullan;

	[Header("İsteğe Bağlı Hafif Eğim / Ezilme")]
	public bool hafifEğimEkle = true;

	public float egimAcisi = 4f;

	public bool hafifEzilmeEkle;

	[Range(0f, 0.4f)]
	public float ezilmeMiktari = 0.08f;

	private Transform _oynayanTransform;

	private Vector3 _ilkLocalPos;

	private Quaternion _ilkLocalRot;

	private Vector3 _ilkLocalScale;

	private Vector3 _oncekiDunyaPos;

	private NavMeshAgent _navAgent;

	private BaldiScript _baldiScript;

	private bool _kendiObjeOynuyor;

	private void Awake()
	{
		_navAgent = GetComponentInParent<NavMeshAgent>();
		if (_navAgent == null)
		{
			_navAgent = GetComponent<NavMeshAgent>();
		}
		_baldiScript = GetComponentInParent<BaldiScript>();
		if (_baldiScript == null)
		{
			_baldiScript = GetComponent<BaldiScript>();
		}
		HedefiBelirle();
		IlkDegerleriKaydet();
	}

	private void OnEnable()
	{
		HedefiBelirle();
		IlkDegerleriKaydet();
	}

	private void HedefiBelirle()
	{
		if (hedefGorsel != null && hedefGorsel != base.transform)
		{
			_oynayanTransform = hedefGorsel;
			_kendiObjeOynuyor = false;
			return;
		}
		if (_navAgent != null)
		{
			SpriteRenderer componentInChildren = GetComponentInChildren<SpriteRenderer>();
			if (componentInChildren != null && componentInChildren.transform != base.transform)
			{
				_oynayanTransform = componentInChildren.transform;
				_kendiObjeOynuyor = false;
				return;
			}
			MeshRenderer componentInChildren2 = GetComponentInChildren<MeshRenderer>();
			if (componentInChildren2 != null && componentInChildren2.transform != base.transform)
			{
				_oynayanTransform = componentInChildren2.transform;
				_kendiObjeOynuyor = false;
				return;
			}
		}
		_oynayanTransform = base.transform;
		_kendiObjeOynuyor = true;
	}

	private void IlkDegerleriKaydet()
	{
		if (!(_oynayanTransform == null))
		{
			_ilkLocalPos = _oynayanTransform.localPosition;
			_ilkLocalRot = _oynayanTransform.localRotation;
			_ilkLocalScale = _oynayanTransform.localScale;
			_oncekiDunyaPos = base.transform.position;
		}
	}

	private bool HareketEdiyorMu()
	{
		if (!sadeceHareketEderken)
		{
			return true;
		}
		if (_navAgent != null && _navAgent.isActiveAndEnabled && _navAgent.velocity.sqrMagnitude > hareketEsigi * hareketEsigi)
		{
			return true;
		}
		float num = (unscaledZamanKullan ? Time.unscaledDeltaTime : Time.deltaTime);
		if (num > 0.0001f && (base.transform.position - _oncekiDunyaPos).magnitude / num > hareketEsigi)
		{
			return true;
		}
		if (_baldiScript != null && _baldiScript.canChase)
		{
			return true;
		}
		return false;
	}

	private void LateUpdate()
	{
		if (_oynayanTransform == null)
		{
			return;
		}
		bool num = HareketEdiyorMu();
		_oncekiDunyaPos = base.transform.position;
		if (!num)
		{
			_oynayanTransform.localPosition = _ilkLocalPos;
			_oynayanTransform.localRotation = _ilkLocalRot;
			_oynayanTransform.localScale = _ilkLocalScale;
			return;
		}
		float num2 = (unscaledZamanKullan ? Time.unscaledTime : Time.time);
		float y = Mathf.Abs(Mathf.Sin(num2 * hiz + fazKaymasi)) * yukseklik;
		_oynayanTransform.localPosition = _ilkLocalPos + new Vector3(0f, y, 0f);
		if (hafifEğimEkle)
		{
			float z = Mathf.Sin(num2 * hiz * 0.5f + fazKaymasi) * egimAcisi;
			_oynayanTransform.localRotation = _ilkLocalRot * Quaternion.Euler(0f, 0f, z);
		}
		if (hafifEzilmeEkle)
		{
			float num3 = Mathf.Sin(num2 * hiz * 2f + fazKaymasi) * ezilmeMiktari;
			_oynayanTransform.localScale = new Vector3(_ilkLocalScale.x * (1f + num3), _ilkLocalScale.y * (1f - num3 * 0.7f), _ilkLocalScale.z);
		}
	}

	private void OnDisable()
	{
		if (!(_oynayanTransform == null))
		{
			_oynayanTransform.localPosition = _ilkLocalPos;
			_oynayanTransform.localRotation = _ilkLocalRot;
			_oynayanTransform.localScale = _ilkLocalScale;
		}
	}
}
