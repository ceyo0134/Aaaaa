using UnityEngine;

public class NearExitTriggerScript : MonoBehaviour
{
	public GameControllerScript gc;

	public EntranceScript es;

	private void OnTriggerEnter(Collider other)
	{
		if (gc.exitsReached < gc.ExitsAmount - 1 && gc.finaleMode && other.tag == "Player")
		{
			gc.ExitReached();
			es.Lower();
			if (gc.baldiScrpt != null && gc.baldiScrpt.isActiveAndEnabled)
			{
				gc.baldiScrpt.Hear(transform.position, 8f);
			}
		}
	}
}
