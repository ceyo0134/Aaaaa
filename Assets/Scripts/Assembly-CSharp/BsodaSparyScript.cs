using UnityEngine;

public class BsodaSparyScript : MonoBehaviour
{
	public float speed;

	private float lifeSpan;

	private Rigidbody rb;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		rb.velocity = transform.forward * speed;
		lifeSpan = 30f;
	}

	private void Update()
	{
		rb.velocity = transform.forward * speed;
		lifeSpan -= Time.deltaTime;
		if (lifeSpan < 0f)
		{
			Object.Destroy(gameObject, 0f);
		}
	}
}
