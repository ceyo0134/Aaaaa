using UnityEngine;

public class InputTypeManager : MonoBehaviour
{
	private static InputTypeManager itm;

	public static bool usingTouch;

	private void Awake()
	{
		Input.simulateMouseWithTouches = true;
		if (itm == null)
		{
			itm = this;
			Object.DontDestroyOnLoad(gameObject);
		}
		else if (itm != this)
		{
			Object.Destroy(gameObject);
		}
	}

	private void Update()
	{
		if (false)
		{
			usingTouch = true;
		}
		else if (Input.anyKeyDown)
		{
			usingTouch = false;
		}
	}
}
