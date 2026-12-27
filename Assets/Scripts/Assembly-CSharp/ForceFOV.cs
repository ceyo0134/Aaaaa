using UnityEngine;

public class ForceFOV : MonoBehaviour
{
	[Header("Ayar")]
	public float targetFOV = 120f;

	private void Update()
	{
		Camera component = GetComponent<Camera>();
		if (component != null)
		{
			component.fieldOfView = targetFOV;
		}
	}
}
