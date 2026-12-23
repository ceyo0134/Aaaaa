using UnityEngine;

[ExecuteAlways]
public class SeizureBillboard : MonoBehaviour
{
	private Camera m_Camera;

	public float seizureIntensity;

	private void Update()
	{
		if (Application.isPlaying)
		{
			UpdateCamera();
			ApplyEffect();
		}
	}

	private void UpdateCamera()
	{
		if (Application.isPlaying)
		{
			m_Camera = Camera.main;
		}
	}

	private void ApplyEffect()
	{
		if (!(m_Camera == null))
		{
			base.transform.LookAt(base.transform.position + m_Camera.transform.rotation * Vector3.forward, m_Camera.transform.rotation * Vector3.up);
			base.transform.rotation *= Quaternion.Euler(Random.Range(0f, seizureIntensity), Random.Range(0f, seizureIntensity), 0f);
		}
	}
}
