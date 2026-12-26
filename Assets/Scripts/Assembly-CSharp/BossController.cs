using System.Collections;
using FluidMidi;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
	[SerializeField]
	private GameObject[] projectileprefabs;

	[SerializeField]
	private GameObject[] AIPoints;

	public GameObject currentProjectile;

	public int maxHealth = 50;

	private int health;

	[Header("Projectile Spawner")]
	public float maxObjects = 50f;

	public float objects;

	public float spawnCooldown;

	[Header("MISC")]
	public bool BossFight;

	private bool realBossStart;

	public bool AntiDisable_Debug;

	[SerializeField]
	private Slider healthSlider;

	[SerializeField]
	private string onBossEnd;

	[SerializeField]
	private AudioClip[] NULL_Lines;

	[SerializeField]
	private AudioClip[] NULL_Music;

	[SerializeField]
	private GameControllerScript gc;

	public NullScript ns;

	[SerializeField]
	private AudioSource audioDevice;

	public SongPlayer LoopMIDI;

	public Material BossSkybox;

	public GameObject HitNullSprite;

	public bool bossStarted;

	public Image sliderFill;

	private void Awake()
	{
		health = maxHealth;
		bossStarted = false;
	}

	private void Update()
	{
		if (health < maxHealth)
		{
			healthSlider.value = health;
		}
		if (bossStarted)
		{
			if (objects > maxObjects)
			{
				objects = maxObjects;
			}
			if (spawnCooldown > 0f)
			{
				spawnCooldown -= Time.deltaTime;
			}
			if (spawnCooldown <= 0f)
			{
				if (objects < maxObjects)
				{
					GameObject gameObject = AIPoints[Random.Range(0, AIPoints.Length)];
					Object.Instantiate(projectileprefabs[Random.Range(0, projectileprefabs.Length)], gameObject.transform.position, gameObject.transform.rotation).transform.position += Vector3.up * 4f;
					objects++;
				}
				spawnCooldown = Random.Range(2f, 5f);
			}
		}
		if (health <= 1)
		{
			LoopMIDI.Tempo = 0.001f;
		}
	}

	public void BossIntro(int ExitID)
	{
		StartCoroutine(BeforeBegin());
		gc.LoseItem(0);
		gc.LoseItem(1);
		gc.LoseItem(2);
		gc.LoseItem(3);
		gc.LoseItem(4);
		gc.LoseItem(5);
		gc.player.hud.enabled = false;
		audioDevice.PlayOneShot(gc.aud_Switch, 0.8f);
		BossFight = true;
		gc.baldi.GetComponent<BsodaEffectScript>().enabled = false;
		gc.debugMode = true;
		ns.agent.speed = 0f;
		PickupScript[] array = Resources.FindObjectsOfTypeAll<PickupScript>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
		gc.player.runSpeed = gc.player.walkSpeed;
		ns.gameObject.SetActive(value: true);
		ns.agent.isStopped = true;
		ns.audioMachine.PlayOneShot(NULL_Lines[0]);
		audioDevice.clip = NULL_Music[0];
		audioDevice.Play();
	}

	public IEnumerator WaitForPlayer()
	{
		float time = NULL_Lines[0].length;
		while ((time > 0f) & (health == maxHealth))
		{
			if (Time.timeScale != 0f)
			{
				time -= Time.deltaTime;
			}
			yield return null;
		}
		if (health == maxHealth)
		{
			ns.audioMachine.clip = NULL_Lines[1];
			ns.audioMachine.loop = true;
			ns.audioMachine.Play();
		}
	}

	private void BossBegin()
	{
		ns.enabled = true;
		bossStarted = true;
		ns.target = gc.player.gameObject.transform;
		ns.agent.isStopped = false;
		if (!AntiDisable_Debug)
		{
			gc.debugMode = false;
		}
		healthSlider.gameObject.SetActive(value: true);
		gc.player.walkSpeed = 24f;
		gc.player.runSpeed = gc.player.walkSpeed;
		ns.agent.speed = gc.player.walkSpeed + 2f;
		BossIncrease(7f, 0f);
		LoopMIDI.Play();
	}

	private IEnumerator SliderFlicker()
	{
		for (int i = 0; i < 2; i++)
		{
			sliderFill.color = Color.white;
			yield return new WaitForSeconds(0.1f);
			sliderFill.color = Color.red;
			yield return new WaitForSeconds(0.1f);
		}
	}

	public void BossIncrease(float playerSpeed, float musicPitch)
	{
		if (realBossStart)
		{
			gc.player.walkSpeed += playerSpeed;
			gc.player.runSpeed = gc.player.walkSpeed;
			if (health < maxHealth - 1)
			{
				LoopMIDI.Tempo += 0.05f;
			}
		}
	}

	public IEnumerator Hit()
	{
		int num = Random.Range(1, 4);
		StartCoroutine(SliderFlicker());
		health -= num;
		if (health <= 0)
		{
			LoopMIDI.Stop();
			gc.player.walkSpeed = 24f;
			gc.player.runSpeed = gc.player.walkSpeed;
			yield return new WaitForSeconds(3f);
			SceneManager.LoadScene(onBossEnd);
		}
		HitNullSprite.SetActive(value: true);
		gc.baldiScrpt.nullSprite.SetActive(value: false);
		yield return new WaitForSeconds(ns.Aud_Hit[0].length);
		AfterHit();
		yield return null;
	}

	public void AfterHit()
	{
		if (BossFight)
		{
			StartCoroutine(ns.AfterHit());
			if ((health <= maxHealth - 1) & !realBossStart)
			{
				realBossStart = true;
				ns.agent.isStopped = true;
				spawnCooldown = NULL_Music[1].length;
				ns.audioMachine.PlayOneShot(NULL_Lines[2]);
				audioDevice.clip = NULL_Music[1];
				audioDevice.loop = false;
				audioDevice.Play();
				DeleteProjectiles();
				StartCoroutine(BeforeBegin());
			}
			else if (health < maxHealth - 1)
			{
				BossIncrease(4f, 0.01f);
			}
			else if (health == 1)
			{
				DeleteProjectiles();
				maxObjects = 1f;
				spawnCooldown = 3f;
			}
			else
			{
				HitNullSprite.SetActive(value: false);
				gc.baldiScrpt.nullSprite.SetActive(value: true);
			}
		}
	}

	private IEnumerator BeforeBegin()
	{
		yield return new WaitForSeconds(NULL_Music[0].length);
		BossBegin();
	}

	private void DeleteProjectiles()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Projectile");
		foreach (GameObject gameObject in array)
		{
			if (currentProjectile != gameObject && !gameObject.GetComponent<ProjectileScript>().Thrown)
			{
				Object.Destroy(gameObject);
				objects--;
			}
		}
	}
}
