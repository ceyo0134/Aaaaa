using System.Collections;
using UnityEngine;

public class StartingSwingDoor : MonoBehaviour
{
	public GameControllerScript gc;

	public BaldiScript baldi;

	public MeshCollider trigger;

	public MeshRenderer inside;

	public MeshRenderer outside;

	public Material closed;

	public Material open;

	public AudioClip doorOpen;

	public AudioClip baldiDoor;

	private float openTime;

	private float lockTime;

	private AudioSource myAudio;

	public AudioSource tutorBaldi;

	public bool played;

	public bool hasAnimator;

	[Tooltip("TutorBaldi's Animator (REQUIRES hasAnimator TO BE TOGGLED)")]
	public Animator baldiAnimator;

	private void Start()
	{
		(string, Object)[] array = new (string, Object)[11]
		{
			("GameControllerScript", gc),
			("BaldiScript", baldi),
			("MeshCollider (Trigger)", trigger),
			("MeshRenderer (Inside)", inside),
			("MeshRenderer (Outside)", outside),
			("Material (Closed)", closed),
			("Material (Open)", open),
			("AudioClip (DoorOpen)", doorOpen),
			("AudioClip (BaldiDoor)", baldiDoor),
			("AudioSource (TutorBaldi)", tutorBaldi),
			("Animator", baldiAnimator)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, Object) tuple = array[i];
			if ((object)tuple.Item2 == null)
			{
				Debug.LogError(tuple.Item1 + " is not assigned.");
			}
		}
		if (hasAnimator)
		{
			baldiAnimator.enabled = false;
		}
		myAudio = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (openTime > 0f)
		{
			openTime -= 1f * Time.deltaTime;
		}
		if (openTime <= 0f)
		{
			inside.material = closed;
			outside.material = closed;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		inside.material = open;
		outside.material = open;
		openTime = 2f;
	}

	private void OnTriggerEnter(Collider other)
	{
		myAudio.PlayOneShot(doorOpen, 1f);
		if (other.tag == "Player" && !played)
		{
			played = true;
			StartCoroutine(TutorBaldiHi());
		}
	}

	private IEnumerator TutorBaldiHi()
	{
		yield return new WaitForSeconds(0.5f);
		if (hasAnimator)
		{
			baldiAnimator.enabled = true;
		}
		tutorBaldi.Play();
		Debug.Log("Foxy selam verdi");
	}
}
