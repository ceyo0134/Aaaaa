using UnityEngine;

public class OzelAnimasyonOynatici : MonoBehaviour
{
	public GameObject animasyonluObje;

	private void Start()
	{
		if (animasyonluObje != null)
		{
			Animator component = animasyonluObje.GetComponent<Animator>();
			if (component != null)
			{
				component.enabled = true;
				component.Play("MenuHareketli", 0, 0f);
			}
		}
	}
}
