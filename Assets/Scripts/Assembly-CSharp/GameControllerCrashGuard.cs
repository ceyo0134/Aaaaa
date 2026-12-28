using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(GameControllerScript))]
public class GameControllerCrashGuard : MonoBehaviour
{
	[Header("Çökme Önleme (Runtime)")]
	[Tooltip("Native çökme üreten Reticle referansını güvenli şekilde sıfırlar.")]
	public bool reticleReferansiniTemizle = true;

	[Tooltip("Oyun açılışında veya duraklamada Time.timeScale takılmalarını düzeltir.")]
	public bool timeScaleDuzelt = true;

	[Tooltip("Çalışma zamanında bozuk TMP_Text bileşenlerini güvenli biçimde devre dışı bırakır.")]
	public bool bozukTmpBilesenleriniTemizle = true;

	[Header("Otomatik Temizlik ve Tarama")]
	[Tooltip("Sahne açılışında temizlik yapıldığında bilgi yazar.")]
	public bool runtimeRaporYaz;

	[Tooltip("Build öncesinde Build Settings'teki tüm sahnelerde eksik scriptleri temizler.")]
	public bool buildOncesiEksikScriptTemizle = true;

	[Tooltip("Build öncesinde Build Settings'teki tüm sahnelerde bozuk TMP bileşenlerini temizler.")]
	public bool buildOncesiBozukTmpTemizle = true;

	[Tooltip("Build öncesinde yapılan işlemleri Console'a yazar.")]
	public bool buildOncesiRaporYaz = true;

	private GameControllerScript controller;

	private bool sahneKapaniyor;

	private float sonKontrolZamani;

	private void Awake()
	{
		sahneKapaniyor = false;
		controller = GetComponent<GameControllerScript>();
		TimeScaleKontrolEt(ilkAcilis: true);
		ReticleGuvenliginiSagla();
		BozukTmpGuvenliHaleGetirRuntime();
	}

	private void OnEnable()
	{
		sahneKapaniyor = false;
		if (controller == null)
		{
			controller = GetComponent<GameControllerScript>();
		}
		TimeScaleKontrolEt(ilkAcilis: true);
		ReticleGuvenliginiSagla();
	}

	private void Start()
	{
		if (!sahneKapaniyor)
		{
			TimeScaleKontrolEt(ilkAcilis: true);
			ReticleGuvenliginiSagla();
			BozukTmpGuvenliHaleGetirRuntime();
		}
	}

	private void Update()
	{
		if (!sahneKapaniyor)
		{
			TimeScaleKontrolEt(ilkAcilis: false);
			ReticleGuvenliginiSagla();
			if (bozukTmpBilesenleriniTemizle && Time.unscaledTime - sonKontrolZamani >= 2f)
			{
				sonKontrolZamani = Time.unscaledTime;
				BozukTmpGuvenliHaleGetirRuntime();
			}
		}
	}

	private void LateUpdate()
	{
		if (!sahneKapaniyor)
		{
			ReticleGuvenliginiSagla();
		}
	}

	private void OnDisable()
	{
		sahneKapaniyor = true;
	}

	private void OnDestroy()
	{
		sahneKapaniyor = true;
	}

	public void TimeScaleKontrolEt(bool ilkAcilis)
	{
		if (timeScaleDuzelt && (Time.timeScale < 0f || (ilkAcilis && Time.timeScale <= 0f)))
		{
			Time.timeScale = 1f;
		}
	}

	public void ReticleGuvenliginiSagla()
	{
		if (!sahneKapaniyor && reticleReferansiniTemizle)
		{
			if (controller == null)
			{
				controller = GetComponent<GameControllerScript>();
			}
			if (!(controller == null))
			{
				controller.reticle = null;
			}
		}
	}

	private static bool MateryalGecerliMi(Material mat)
	{
		if (mat == null)
		{
			return false;
		}
		try
		{
			if (mat.GetInstanceID() == 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(mat.name))
			{
				return false;
			}
			Shader shader = mat.shader;
			if (shader == null || shader.GetInstanceID() == 0)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool TmpBileseniBozukMu(TMP_Text tmp)
	{
		if (tmp == null)
		{
			return false;
		}
		try
		{
			if (tmp.font == null || tmp.font.GetInstanceID() == 0)
			{
				return true;
			}
			if (!MateryalGecerliMi(tmp.fontSharedMaterial))
			{
				return true;
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	public void BozukTmpGuvenliHaleGetirRuntime()
	{
		if (!bozukTmpBilesenleriniTemizle || sahneKapaniyor)
		{
			return;
		}
		TMP_Text[] array = Object.FindObjectsOfType<TMP_Text>(includeInactive: true);
		if (array == null || array.Length == 0)
		{
			return;
		}
		int num = 0;
		foreach (TMP_Text tMP_Text in array)
		{
			if (tMP_Text == null || !TmpBileseniBozukMu(tMP_Text))
			{
				continue;
			}
			try
			{
				if (tMP_Text.font != null && MateryalGecerliMi(tMP_Text.font.material))
				{
					tMP_Text.fontSharedMaterial = tMP_Text.font.material;
				}
				else
				{
					tMP_Text.enabled = false;
				}
				num++;
			}
			catch
			{
				try
				{
					tMP_Text.enabled = false;
				}
				catch
				{
				}
			}
		}
		if (runtimeRaporYaz && num > 0)
		{
			Debug.Log($"[GameControllerCrashGuard] {num} bozuk TMP_Text bileşeni güvenli hale getirildi.");
		}
	}
}
