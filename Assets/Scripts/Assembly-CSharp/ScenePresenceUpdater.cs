using UnityEngine;

// Discord durumu Android'de yok; sahnedeki bilesen bozulmasin diye bos duruyor.
public class ScenePresenceUpdater : MonoBehaviour
{
	[SerializeField]
	private string newDetails = "";

	[SerializeField]
	private string newState = "";
}
