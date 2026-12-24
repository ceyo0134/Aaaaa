using UnityEngine;

public class YukanAsagiSallan : MonoBehaviour
{
	[Header("Sallanma Ayarları")]
	[Tooltip("Ne kadar yukarı-aşağı gidecek?")]
	public float genlik = 0.5f;

	[Tooltip("Sallanma hızı ne olacak?")]
	public float hiz = 2f;

	private Vector3 baslangicPozisyonu;

	private void Start()
	{
		baslangicPozisyonu = base.transform.position;
	}

	private void Update()
	{
		float y = baslangicPozisyonu.y + Mathf.Sin(Time.time * hiz) * genlik;
		base.transform.position = new Vector3(baslangicPozisyonu.x, y, baslangicPozisyonu.z);
	}
}
