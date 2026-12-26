using UnityEngine;
using UnityEngine.UI;

public class ItemImageScript : MonoBehaviour
{
	public RawImage sprite;

	[SerializeField]
	private Texture noItemSprite;

	public Texture blankSprite;

	public GameControllerScript gs;

	public Texture nerfSprite;

	public Texture nerfPickedUp;

	private RectTransform rectTransform;

	private void Start()
	{
		rectTransform = GetComponent<RectTransform>();
	}

	public void Update()
	{
		if (gs != null)
		{
			Texture texture = gs.itemSlot[gs.itemSelected].texture;
			if (texture == blankSprite)
			{
				sprite.texture = noItemSprite;
			}
			else if (texture == nerfSprite)
			{
				sprite.texture = nerfPickedUp;
			}
			else
			{
				sprite.texture = texture;
			}
			if (texture == nerfSprite)
			{
				rectTransform.localPosition = new Vector2(4f, 23f);
				rectTransform.localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				rectTransform.localPosition = new Vector2(-8f, 20f);
				rectTransform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			}
		}
		else
		{
			sprite.texture = noItemSprite;
		}
	}
}
