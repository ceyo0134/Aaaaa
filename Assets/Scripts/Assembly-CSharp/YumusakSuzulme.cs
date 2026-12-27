using UnityEngine;

public class YumusakSuzulme : MonoBehaviour
{
	[Header("Hareket Ayarları")]
	[Tooltip("Düşük değerler daha yavaş ve sakin bir hareket sağlar.")]
	public float hiz = 1.2f;

	[Tooltip("Nesnenin yukarı ve aşağı kaç piksel gideceği.")]
	public float mesafe = 8f;

	[Tooltip("Birden fazla nesne varsa hepsinin aynı anda hareket etmemesi için fark oluşturur.")]
	public float baslangicGecikmesi;

	private RectTransform rectTransform;

	private Vector2 baslangicPozisyonu;

	private void Start()
	{
		rectTransform = GetComponent<RectTransform>();
		baslangicPozisyonu = rectTransform.anchoredPosition;
	}

	private void Update()
	{
		float num = Mathf.Sin((Time.time + baslangicGecikmesi) * hiz);
		float y = baslangicPozisyonu.y + num * mesafe;
		rectTransform.anchoredPosition = new Vector2(baslangicPozisyonu.x, y);
	}
}
