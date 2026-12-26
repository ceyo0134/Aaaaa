using UnityEngine;
using UnityEngine.UI;

public class MenuScreenRandomizer : MonoBehaviour
{
	public RawImage screenImage;

	public Texture[] screenshots;

	private void Start()
	{
		int num = Random.Range(0, 3);
		screenImage.texture = screenshots[num];
	}
}
