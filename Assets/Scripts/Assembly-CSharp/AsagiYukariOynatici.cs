using UnityEngine;

public class AsagiYukariOynatici : MonoBehaviour
{
	[Header("Objeler")]
	public GameObject hareketEdecekObje;

	[Header("Hareket Ayarları")]
	public float hiz = 3f;

	public float genlik = 20f;

	private Vector3 baslangicPozisyonu;

	private RectTransform rectTransform;

	private bool uiObjesiMi;

	private void Start()
	{
		if (hareketEdecekObje != null)
		{
			rectTransform = hareketEdecekObje.GetComponent<RectTransform>();
			if (rectTransform != null)
			{
				uiObjesiMi = true;
				baslangicPozisyonu = rectTransform.anchoredPosition;
			}
			else
			{
				uiObjesiMi = false;
				baslangicPozisyonu = hareketEdecekObje.transform.localPosition;
			}
		}
	}

	private void Update()
	{
		if (!(hareketEdecekObje == null))
		{
			float num = Mathf.Sin(Time.time * hiz) * genlik;
			if (uiObjesiMi)
			{
				rectTransform.anchoredPosition = new Vector3(baslangicPozisyonu.x, baslangicPozisyonu.y + num, baslangicPozisyonu.z);
			}
			else
			{
				hareketEdecekObje.transform.localPosition = new Vector3(baslangicPozisyonu.x, baslangicPozisyonu.y + num, baslangicPozisyonu.z);
			}
		}
	}
}
