using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroController : MonoBehaviour
{
	public Image chaser;

	public IEnumerator Start()
	{
		Color quarter = new Color(1f, 1f, 1f, 0.25f);
		Color half = new Color(1f, 1f, 1f, 0.5f);
		Color almost = new Color(1f, 1f, 1f, 0.75f);
		chaser.color = quarter;
		yield return new WaitForSeconds(0.1f);
		chaser.color = half;
		yield return new WaitForSeconds(0.1f);
		chaser.color = almost;
		yield return new WaitForSeconds(0.1f);
		chaser.color = Color.white;
		yield return new WaitForSeconds(1.5f);
		chaser.color = almost;
		yield return new WaitForSeconds(0.1f);
		chaser.color = half;
		yield return new WaitForSeconds(0.1f);
		chaser.color = quarter;
		yield return new WaitForSeconds(0.1f);
		chaser.color = new Color(1f, 1f, 1f, 0f);
	}
}
