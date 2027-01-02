using UnityEngine;

public class MenuMusic : MonoBehaviour
{
	public float waitTime;

	public bool ActiveWait;

	public AudioSource menuMusic;

	private void Start()
	{
		ActiveWait = true;
	}

	private void Update()
	{
		if ((waitTime <= 6f) & ActiveWait)
		{
			waitTime += 1f * Time.deltaTime;
		}
		if ((waitTime >= 6f) & ActiveWait)
		{
			menuMusic.Play();
			ActiveWait = false;
		}
	}
}
