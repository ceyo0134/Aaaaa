using UnityEngine;

public class NotebookSpriteRandomizer : MonoBehaviour
{
	private SpriteRenderer notebookRenderer;

	public Sprite[] nbSprites;

	private void Start()
	{
		notebookRenderer = GetComponent<SpriteRenderer>();
		int num = Random.Range(0, 9);
		notebookRenderer.sprite = nbSprites[num];
	}
}
