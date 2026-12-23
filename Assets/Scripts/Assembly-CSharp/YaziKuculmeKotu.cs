using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class YaziKuculmeKotu : MonoBehaviour
{
	public RectTransform yaziTransform;

	public Button buton;

	public HastaneKontrolcusuKotuSon hastaneSahne;

	private void Start()
	{
		StartCoroutine(YaziTransformKuculme());
	}

	private IEnumerator YaziTransformKuculme()
	{
		float sure = 1f;
		float gecenSure = 0f;
		Vector3 baslangicBoyutu = yaziTransform.localScale;
		Vector3 hedefBoyut = Vector3.one;
		while (gecenSure < sure)
		{
			gecenSure += Time.deltaTime;
			yaziTransform.localScale = Vector3.Lerp(baslangicBoyutu, hedefBoyut, gecenSure / sure);
			yield return null;
		}
		yaziTransform.localScale = hedefBoyut;
		yield return new WaitForSeconds(1f);
		if (buton != null)
		{
			buton.gameObject.SetActive(value: true);
		}
		if (hastaneSahne != null && hastaneSahne.cursorController != null)
		{
			hastaneSahne.cursorController.UnlockCursor();
		}
	}
}
