using UnityEngine;

public class EntranceScript : MonoBehaviour
{
	public GameControllerScript gc;

	public Material map;

	public MeshRenderer wall;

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
