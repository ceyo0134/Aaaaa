using ControlFreak2;
using UnityEngine;

public class DoubleHyperSpeed : MonoBehaviour
{
	[Header("Gerekli Referanslar")]
	public PlayerScript player;

	public BaldiScript baldiScript;

	[Header("Aşırı Hız Ayarları")]
	public KeyCode toggleKey = KeyCode.F;

	public bool isHyperSpeedActive;

	[Header("Abartılı Hız Değerleri")]
	public float hyperWalkSpeed = 150f;

	public float hyperRunSpeed = 350f;

	public float hyperBaldiBaseTime = 0.05f;

	public float hyperBaldiSpeed = 150f;

	private float defaultWalkSpeed;

	private float defaultRunSpeed;

	private float defaultBaldiBaseTime;

	private float defaultBaldiSpeed;

	private void Start()
	{
		if (player != null)
		{
			defaultWalkSpeed = player.walkSpeed;
			defaultRunSpeed = player.runSpeed;
		}
		if (baldiScript != null)
		{
			defaultBaldiBaseTime = baldiScript.baseTime;
			defaultBaldiSpeed = baldiScript.speed;
		}
	}

	private void Update()
	{
		if (CF2Input.GetKeyDown(toggleKey))
		{
			isHyperSpeedActive = !isHyperSpeedActive;
			if (isHyperSpeedActive)
			{
				ActivateHyperSpeed();
			}
			else
			{
				DeactivateHyperSpeed();
			}
		}
	}

	public void ActivateHyperSpeed()
	{
		if (player != null)
		{
			player.walkSpeed = hyperWalkSpeed;
			player.runSpeed = hyperRunSpeed;
			player.stamina = 100f;
		}
		if (baldiScript != null)
		{
			baldiScript.baseTime = hyperBaldiBaseTime;
			baldiScript.speed = hyperBaldiSpeed;
		}
	}

	public void DeactivateHyperSpeed()
	{
		if (player != null)
		{
			player.walkSpeed = defaultWalkSpeed;
			player.runSpeed = defaultRunSpeed;
		}
		if (baldiScript != null)
		{
			baldiScript.baseTime = defaultBaldiBaseTime;
			baldiScript.speed = defaultBaldiSpeed;
		}
	}
}
