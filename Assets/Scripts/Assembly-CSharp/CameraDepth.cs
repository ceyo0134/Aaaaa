using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraDepth : MonoBehaviour
{
	private void OnEnable()
	{
		GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
	}
}
