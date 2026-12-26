using UnityEngine;

[ExecuteAlways]
public class ProjectileFloatAnimation : MonoBehaviour
{
	private Vector3 baseLocalPosition;

	private void Update()
	{
		if (Application.isPlaying)
		{
			Animate(Time.time);
		}
	}

	private void Animate(float time)
	{
		float y = Mathf.Sin(time * 2f) * 0.25f + 0.25f;
		transform.localPosition = baseLocalPosition + new Vector3(0f, y, 0f);
	}
}
