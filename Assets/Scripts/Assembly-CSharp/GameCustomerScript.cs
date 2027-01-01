using System.Collections.Generic;
using UnityEngine;

public class GameCustomerScript : MonoBehaviour
{
	public GameControllerScript gc;

	[Header("Math Game Settings")]
	public bool NoMathGame;

	public List<AnimText> AnimTexts = new List<AnimText>();

	[Header("Game Controller Setting")]
	public AudioSource baldiSong;

	public int MaxNoteBooks;

	public int SpoopModeActivatorNoteBookCount;

	public string NoteBookName;

	public string NoteBookCountName;

	[Header("Baldi Setting")]
	public float WaitStart;

	public List<Baldis> ExtraBaldis = new List<Baldis>();

	private void Start()
	{
		gc.MathGameOnOff = !NoMathGame;
		gc.AnimTexts = new List<AnimText>(AnimTexts);
		gc.ExtraBaldis = new List<Baldis>(ExtraBaldis);
	}
}
