using System.Collections;
using UnityEngine;

public class HastaneSahneKontrolcusu : MonoBehaviour
{
	public AudioSource doktorSesi;

	public CursorControllerScript cursorController;

	public GameObject kahretsin;

	private void Start()
	{
		StartCoroutine(Konusma());
	}

	private IEnumerator Konusma()
	{
		yield return new WaitForSeconds(1.75f);
		doktorSesi.Play();
		yield return new WaitForSeconds(7f);
		kahretsin.SetActive(value: true);
	}
}
