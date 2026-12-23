using System.Collections;
using UnityEngine;

public class HastaneKontrolcusuKotuSon : MonoBehaviour
{
	public AudioSource doktorSesi;

	public CursorControllerScript cursorController;

	public GameObject kahretsin;

	public SpriteRenderer doktorSprite;

	public Sprite arkasinaDonuk;

	private void Start()
	{
		doktorSprite.sprite = arkasinaDonuk;
		StartCoroutine(Konusma());
	}

	private IEnumerator Konusma()
	{
		yield return new WaitForSeconds(3f);
		doktorSesi.Play();
		yield return new WaitForSeconds(1f);
		kahretsin.SetActive(value: true);
	}
}
