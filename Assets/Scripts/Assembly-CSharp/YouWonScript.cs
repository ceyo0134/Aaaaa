using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class YouWonScript : MonoBehaviour
{
	private float delay;

	public string mode;

	public GameObject baldi2;

	public GameObject baldi3;

	public GameObject baldi2_aud;

	public GameObject baldi3_aud;

	public Image CubedSprite;

	public Sprite CubedWIN;

	public Sprite symbolWIN;

	public Sprite ROUND2WIN;

	public TMP_Text textWin;

	public AudioSource baldi_aud;

	private void Start()
	{
		mode = PlayerPrefs.GetString("CurrentMode");
		delay = 10f;
		if (mode == "triple")
		{
			baldi2.SetActive(true);
			baldi3.SetActive(true);
			baldi2_aud.SetActive(true);
			baldi3_aud.SetActive(true);
		}
		if (mode == "cubed")
		{
			CubedSprite.sprite = CubedWIN;
			baldi_aud.pitch = 1.3f;
		}
		if (mode == "easy")
		{
			textWin.text = "CONGRATS NOW BEAT THE ACTUAL GAME";
		}
		if (mode == "33")
		{
			CubedSprite.sprite = symbolWIN;
		}
		if (mode == "round2")
		{
			CubedSprite.sprite = ROUND2WIN;
			textWin.text = "HOW!??!?!";
			baldi_aud.pitch = 0.8f;
		}
		if (mode == "story")
		{
			PlayerPrefs.SetString("StoryModeBeaten", "yes");
		}
		if (mode == "baby")
		{
			textWin.text = "no why would you leave him alone D: poor two :(";
		}
	}

	private void Update()
	{
		delay -= Time.deltaTime;
		if (delay <= 0f)
		{
			SceneManager.LoadScene("MainMenu");
		}
	}
}
