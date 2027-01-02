using UnityEngine;

public class SpriteSelector : MonoBehaviour
{
	public Sprite[] sprites;

	public bool avoidRepeats = true;

	private SpriteRenderer spriteRenderer;

	private int lastIndex = -1;

	private void Awake()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();
	}

	private void Start()
	{
		PickRandomSprite();
	}

	public void PickRandomSprite()
	{
		if (!(spriteRenderer == null) && sprites != null && sprites.Length != 0)
		{
			int num = Random.Range(0, sprites.Length);
			if (avoidRepeats && sprites.Length > 1 && num == lastIndex)
			{
				num = (num + 1) % sprites.Length;
			}
			lastIndex = num;
			spriteRenderer.sprite = sprites[num];
		}
	}
}
