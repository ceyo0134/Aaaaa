using UnityEngine;

public class PlaceMusicManager : MonoBehaviour
{
	public GameControllerScript gc;

	public AudioSource placeMusic;

	private bool hasStopped;

	private void Start()
	{
		if (gc.mode == "null")
		{
			placeMusic.Stop();
		}
		else
		{
			placeMusic.Play();
		}
	}

	private void Update()
	{
		if (gc.spoopMode && !hasStopped)
		{
			placeMusic.Stop();
			hasStopped = true;
		}
	}
}
