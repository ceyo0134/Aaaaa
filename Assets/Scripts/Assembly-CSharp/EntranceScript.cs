using UnityEngine;

public class EntranceScript : MonoBehaviour
{
	public GameControllerScript gc;

	public Vector3 bossSpawn;

	public BoxCollider barrier;

	public int EntranceID;

	public Material map;

	public MeshRenderer wall;

	private void Update()
	{
		if ((gc.mode == "null") & (gc.exitsReached >= gc.entrances.Length - 1) & gc.finaleMode)
		{
			barrier.enabled = true;
		}
	}

	public void Lower()
	{
		transform.position -= new Vector3(0f, 10f, 0f);
		if (gc.finaleMode)
		{
			wall.material = map;
		}
	}

	public void Raise()
	{
		transform.position += new Vector3(0f, 10f, 0f);
	}
}
