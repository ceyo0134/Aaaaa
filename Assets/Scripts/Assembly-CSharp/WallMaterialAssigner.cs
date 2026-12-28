using UnityEngine;

public class WallMaterialAssigner : MonoBehaviour
{
	public Material wallMaterial;

	private void Start()
	{
		if (wallMaterial == null)
		{
			return;
		}
		GameObject[] array = Object.FindObjectsOfType<GameObject>();
		foreach (GameObject gameObject in array)
		{
			if (gameObject.name == "Wall")
			{
				Renderer component = gameObject.GetComponent<Renderer>();
				if (component != null && component.sharedMaterial != null && component.sharedMaterial.name == "WhiteBrickWall")
				{
					component.material = wallMaterial;
				}
			}
		}
	}
}
