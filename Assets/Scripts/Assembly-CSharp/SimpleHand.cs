using UnityEngine;
using UnityEngine.UI;

public class SimpleHand : MonoBehaviour
{
	public Transform player;

	[Header("Hareket Hizina Gore El Ayarlari")]
	public float walkSpeed = 10f;

	public float walkAmount = 35f;

	public float runMultiplier = 1.6f;

	public float tiredMultiplier = 0.5f;

	[Header("Hiz Esikleri (Baldi Varsayilan)")]
	public float normalPlayerSpeed = 16f;

	public float runPlayerSpeed = 20f;

	[Header("Nefes Alma (Dururken)")]
	public float idleSpeed = 2f;

	public float idleAmount = 6f;

	[Header("Eldeki Esya Ayarlari")]
	public GameControllerScript gameController;

	public GameObject heldItemObj;

	private Texture2D heldTexture;

	private Vector3 startPos;

	private Vector3 lastPlayerPos;

	private float timer;

	private void Start()
	{
		startPos = transform.localPosition;
		if (player != null)
		{
			lastPlayerPos = player.position;
		}
	}

	private void Update()
	{
		if (gameController != null && heldItemObj != null)
		{
			int itemSelected = gameController.itemSelected;
			if (gameController.item[itemSelected] == 0)
			{
				heldItemObj.SetActive(value: false);
			}
			else
			{
				heldItemObj.SetActive(value: true);
				// RawImage'in "sprite" ozelligi yok; PC'de her karede hata veriyordu. Resim dokudan yapiliyor.
				Texture2D texture = gameController.itemSlot[itemSelected].texture as Texture2D;
				Image image = heldItemObj.GetComponent<Image>();
				if (image != null && texture != null && texture != heldTexture)
				{
					heldTexture = texture;
					image.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
				}
			}
		}
		float num = 0f;
		float num2 = 0f;
		if (player != null && Time.deltaTime > 0f)
		{
			num = Vector3.Distance(player.position, lastPlayerPos);
			num2 = num / Time.deltaTime;
			lastPlayerPos = player.position;
		}
		if (num > 0.001f)
		{
			float num3 = walkSpeed;
			float num4 = walkAmount;
			if (num2 > runPlayerSpeed)
			{
				num3 = walkSpeed * runMultiplier;
				num4 = walkAmount * 1.2f;
			}
			else if (num2 < normalPlayerSpeed - 2f)
			{
				num3 = walkSpeed * tiredMultiplier;
				num4 = walkAmount * 0.7f;
			}
			timer += Time.deltaTime * num3;
			float x = Mathf.Cos(timer) * num4;
			float y = Mathf.Abs(Mathf.Sin(timer)) * num4;
			Vector3 b = startPos + new Vector3(x, y, 0f);
			transform.localPosition = Vector3.Lerp(transform.localPosition, b, Time.deltaTime * 15f);
		}
		else
		{
			timer += Time.deltaTime * idleSpeed;
			float y2 = Mathf.Sin(timer) * idleAmount;
			Vector3 b2 = startPos + new Vector3(0f, y2, 0f);
			transform.localPosition = Vector3.Lerp(transform.localPosition, b2, Time.deltaTime * 5f);
		}
	}
}
