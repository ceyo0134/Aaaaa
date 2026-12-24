using System;
using System.Collections;
using UnityEngine;

public class DoorExitJump : MonoBehaviour
{
	[Header("Hedef Pozisyon")]
	public Vector3 targetPosition = new Vector3(-2.01f, 4f, -18.44f);

	[Header("Son Rotation")]
	public float targetYRotation = -25f;

	[Header("Zıplama")]
	public float jumpHeight = 12f;

	public float jumpForward = 14f;

	[Header("Zıplama Hızı")]
	public float jumpDuration = 0.35f;

	[Header("Zıplama Sonrası Bekleme")]
	public float waitAfterJump = 0.5f;

	[Header("Hedefe Geçiş")]
	public float moveDuration = 0.5f;

	[Header("Başlangıç")]
	public bool playOnStart = true;

	private bool isMoving;

	private void Start()
	{
		if (playOnStart)
		{
			StartCoroutine(DoorExit());
		}
	}

	public void PlayExitJump()
	{
		if (!isMoving)
		{
			StartCoroutine(DoorExit());
		}
	}

	private IEnumerator DoorExit()
	{
		isMoving = true;
		Vector3 startPosition = base.transform.position;
		Vector3 startEuler = base.transform.eulerAngles;
		base.transform.rotation = Quaternion.Euler(-24f, startEuler.y, startEuler.z);
		Vector3 forward = base.transform.forward;
		Vector3 landingPosition = startPosition + forward * jumpForward;
		landingPosition.y = startPosition.y;
		base.transform.rotation = Quaternion.Euler(0f, startEuler.y, startEuler.z);
		float timer = 0f;
		while (timer < jumpDuration)
		{
			timer += Time.deltaTime;
			float num = Mathf.Clamp01(timer / jumpDuration);
			float num2 = Mathf.Sin(num * (float)Math.PI);
			Vector3 position = Vector3.Lerp(startPosition, landingPosition, num);
			position.y += num2 * jumpHeight;
			base.transform.position = position;
			base.transform.rotation = Quaternion.Euler(0f, startEuler.y, startEuler.z);
			yield return null;
		}
		base.transform.position = landingPosition;
		base.transform.rotation = Quaternion.Euler(0f, startEuler.y, startEuler.z);
		yield return new WaitForSeconds(waitAfterJump);
		timer = 0f;
		Vector3 secondStart = base.transform.position;
		Quaternion startRotation = base.transform.rotation;
		Quaternion targetRotation = Quaternion.Euler(0f, targetYRotation, startEuler.z);
		while (timer < moveDuration)
		{
			timer += Time.deltaTime;
			float t = Mathf.Clamp01(timer / moveDuration);
			float t2 = Mathf.SmoothStep(0f, 1f, t);
			base.transform.position = Vector3.Lerp(secondStart, targetPosition, t2);
			base.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t2);
			yield return null;
		}
		base.transform.position = targetPosition;
		base.transform.rotation = Quaternion.Euler(0f, -25f, startEuler.z);
		isMoving = false;
	}
}
