using TMPro;
using UnityEngine;

public class Zamanlayici : MonoBehaviour
{
	public TMP_Text zamanlayici;

	public float zaman;

	public GameControllerScript gc;

	public PulsingScript pulse;

	private void Update()
	{
		if (gc.spoopMode && !pulse.isPulsing)
		{
			zaman -= 1f * Time.deltaTime;
			zamanlayici.text = $"BAY KAHRETSİN VE KARDEŞLERİ SANA SALDIRACAK!\nHER 5 SANİYEDE BİR GÖRÜNMEZ KALKANIN AÇILIP KAPANIYOR.\n{Mathf.CeilToInt(zaman)} SANİYEN KALDI!";
		}
		else
		{
			zamanlayici.text = string.Empty;
		}
	}
}
