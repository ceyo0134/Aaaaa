using UnityEngine;

public class NearExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	public EntranceScript es;

	private void Update()
	{
		if ((gc.exitsReached >= 3) & (gc.mode == "null"))
		{
			gameObject.transform.localScale = new Vector3(35f, 5f, 15f);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (gc.mode != "null")
		{
			if (((gc.exitsReached < gc.entrances.Length - 1) & gc.finaleMode) && other.tag == "Player")
			{
				GetComponent<BoxCollider>().enabled = false;
				gc.lastestExit = es.EntranceID;
				gc.ExitReached();
				es.Lower();
				if (gc.baldiScrpt.isActiveAndEnabled)
				{
					gc.baldiScrpt.Hear(transform.position, 8f);
				}
			}
		}
		else if (((gc.exitsReached < gc.entrances.Length) & gc.finaleMode) && other.tag == "Player")
		{
			GetComponent<BoxCollider>().enabled = false;
			gc.lastestExit = es.EntranceID;
			gc.ExitReached();
			if (gc.exitsReached < gc.entrances.Length)
			{
				es.Lower();
			}
			if (gc.baldiScrpt.isActiveAndEnabled)
			{
				gc.baldiScrpt.Hear(transform.position, 8f);
			}
		}
		if (gc.mode == "null" && gc.exitsReached == 4)
		{
			gc.baldi.SetActive(value: true);
			gc.baldiScrpt.agent.Warp(es.bossSpawn);
			gc.baldiScrpt.enabled = false;
			es.Lower();
			gc.bossController.BossIntro(gc.lastestExit);
		}
	}
}
