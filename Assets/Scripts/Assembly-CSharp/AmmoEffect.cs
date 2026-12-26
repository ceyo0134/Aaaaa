using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AmmoEffect : MonoBehaviour
{
	public GameObject baldi;

	public bool isDead;

	public SpriteRenderer baldiSprite;

	public Sprite deadSprite;

	public Sprite normalSprite;

	public AudioSource gcAudio;

	public AudioClip sfx_CriticalHit;

	public CriticalHit criticalHit;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Ammo"))
		{
			criticalHit.TriggerPopup();
			baldi.GetComponent<BaldiScript>().enabled = false;
			baldiSprite.GetComponent<Animator>().enabled = false;
			baldi.GetComponent<NavMeshAgent>().enabled = false;
			gcAudio.PlayOneShot(sfx_CriticalHit);
			StartCoroutine(DeathTimer());
		}
	}

	private IEnumerator DeathTimer()
	{
		isDead = true;
		if (PlayerPrefs.GetInt("Objectasks") == 1 && PlayerPrefs.GetInt("VacantGuy") == 0)
		{
			PlayerPrefs.SetInt("VacantGuy", 1);
			TaskPointScript.Instance.AddPoint();
		}
		baldiSprite.sprite = deadSprite;
		yield return new WaitForSeconds(10f);
		baldiSprite.sprite = normalSprite;
		baldi.GetComponent<BaldiScript>().enabled = true;
		baldiSprite.GetComponent<Animator>().enabled = true;
		baldi.GetComponent<NavMeshAgent>().enabled = true;
		isDead = false;
	}
}
