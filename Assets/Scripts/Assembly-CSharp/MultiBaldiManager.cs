using System.Collections.Generic;
using UnityEngine;

public class MultiBaldiManager : MonoBehaviour
{
	[Header("Sahnedeki 9 Gerçek Baldi")]
	public List<BaldiScript> baldiListesi = new List<BaldiScript>();

	public Transform oyuncuTransformu;

	private void Start()
	{
		foreach (BaldiScript item in baldiListesi)
		{
			if (item != null && oyuncuTransformu != null)
			{
				item.player = oyuncuTransformu;
			}
		}
	}

	public void TumBaldileriSerbestBirak()
	{
		foreach (BaldiScript item in baldiListesi)
		{
			if (item != null)
			{
				item.gameObject.SetActive(true);
				item.GetAngry(1.5f);
			}
		}
	}
}
