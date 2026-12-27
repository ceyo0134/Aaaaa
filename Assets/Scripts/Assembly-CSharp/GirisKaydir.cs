using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GirisKaydir : MonoBehaviour
{
	public Text yazi;

	public string[] yazilar;

	public float bekleme = 2f;

	public float hiz = 0.8f;

	private void Start()
	{
		if (yazi == null)
		{
			yazi = GetComponentInChildren<Text>();
		}
		if (yazi != null && yazilar.Length != 0)
		{
			yazi.text = yazilar[Random.Range(0, yazilar.Length)];
		}
		StartCoroutine(Kaydir());
	}

	private IEnumerator Kaydir()
	{
		yield return new WaitForSecondsRealtime(bekleme);
		RectTransform rt = GetComponent<RectTransform>();
		Vector2 baslangic = rt.anchoredPosition;
		Vector2 bitis = new Vector2(0f - rt.rect.width - 100f, baslangic.y);
		float sure = 0f;
		while (sure < hiz)
		{
			sure += Time.unscaledDeltaTime;
			rt.anchoredPosition = Vector2.Lerp(baslangic, bitis, sure / hiz);
			yield return null;
		}
		gameObject.SetActive(value: false);
	}
}
