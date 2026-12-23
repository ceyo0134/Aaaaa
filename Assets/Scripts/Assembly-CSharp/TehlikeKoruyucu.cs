using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class TehlikeKoruyucu : MonoBehaviour
{
	public NavMeshObstacle kalkan;

	public TMP_Text dedektor;

	private void Start()
	{
		StartCoroutine(KalkanAcma());
	}

	private IEnumerator KalkanAcma()
	{
		while (true)
		{
			yield return new WaitForSeconds(5f);
			dedektor.text = "Kalkan: Açık";
			dedektor.color = Color.green;
			kalkan.enabled = true;
			yield return new WaitForSeconds(5f);
			kalkan.enabled = false;
			dedektor.text = "Kalkan: Kapalı";
			dedektor.color = Color.red;
		}
	}
}
