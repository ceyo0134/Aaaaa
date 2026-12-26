using UnityEngine;

// Sadece emulator testi icin: oyun "ceyotest" parametresiyle baslatilirsa calisir, normal acilista hic eklenmez.
// F5 defter, F6 esya, F7 durum, F8 atari, F9 patron, F10 Balderson, F11 patrona vur, F12 ip atlama.
public class TestHelper : MonoBehaviour
{
	private static bool requested;

	private static int level;

	private GameControllerScript game;

	public static void ReadRequest()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		if (requested)
		{
			return;
		}
		using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
		using (AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent"))
		{
			requested = intent.Call<bool>("getBooleanExtra", "ceyotest", false);
		}
#endif
	}

	public static void AttachIfRequested(GameObject host, GameControllerScript game)
	{
		if (requested)
		{
			host.AddComponent<TestHelper>().game = game;
			Debug.Log("Test yardimcisi acik");
		}
	}

	private int doorStep;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F2))
		{
			Collider door = doorStep++ == 0 ? (Collider)Object.FindObjectOfType<StartingSwingDoor>().trigger : Object.FindObjectOfType<SwingingDoorScript>().trigger;
			CharacterController cc = game.player.cc;
			cc.enabled = false;
			Vector3 at = door.bounds.center;
			at.y = game.player.transform.position.y;
			game.player.transform.position = at;
			cc.enabled = true;
			Debug.Log("Test: kapiya isinlandi " + door.bounds);
		}
		if (Input.GetKeyDown(KeyCode.F7))
		{
			foreach (UnityEngine.AI.NavMeshAgent agent in Object.FindObjectsOfType<UnityEngine.AI.NavMeshAgent>())
			{
				Debug.Log("Test: " + agent.name + " konum " + agent.transform.position + " navmesh " + agent.isOnNavMesh + " yol " + agent.hasPath + " hiz " + agent.velocity.magnitude.ToString("F1") + " uzaklik " + Vector3.Distance(agent.transform.position, game.player.transform.position).ToString("F0"));
			}
			Debug.Log("Test: OYUNCU konum " + game.player.transform.position + " yon " + game.player.transform.eulerAngles.y.ToString("F0") + " bakis " + Object.FindObjectOfType<CameraScript>().FreecamLookX.ToString("F0") + " imlec " + Cursor.lockState + " fps " + (1f / Time.smoothDeltaTime).ToString("F0") + "/" + Application.targetFrameRate + " hassasiyet " + game.player.mouseSensitivity);
			Debug.Log("Test: yuva " + game.itemSelected + " defter " + game.notebooks + " spoop " + game.spoopMode + " esyalar " + string.Join(",", game.item) + " sersem " + Object.FindObjectOfType<BaldersonScript>(true)?.isStunning);
		}
		if (Input.GetKeyDown(KeyCode.F6))
		{
			int[] items = { 4, 1, 14, 12, 5, 10, 16, 7, 2 };
			game.CollectItem(items[level++ % items.Length]);
			Debug.Log("Test: esya verildi");
		}
		if (Input.GetKeyDown(KeyCode.F3))
		{
			PlayerPrefs.SetString("CurrentMode", "null");
			UnityEngine.SceneManagement.SceneManager.LoadScene("School");
		}
		if (Input.GetKeyDown(KeyCode.F4))
		{
			ProjectileScript shot = Object.FindObjectOfType<ProjectileScript>();
			Debug.Log("Test: mermi " + (shot != null) + " elde " + (game.bossController.currentProjectile != null));
			if (shot != null)
			{
				CharacterController cc = game.player.cc;
				cc.enabled = false;
				game.player.transform.position = new Vector3(shot.transform.position.x, game.player.transform.position.y, shot.transform.position.z);
				cc.enabled = true;
			}
		}
		if (Input.GetKeyDown(KeyCode.F8))
		{
			Debug.Log("Test: atari menusu");
			ArcadeActivator arcade = Object.FindObjectOfType<ArcadeActivator>();
			arcade.StartCoroutine(arcade.FadeIn());
		}
		if (Input.GetKeyDown(KeyCode.F9))
		{
			Debug.Log("Test: patron");
			game.bossController.BossIntro(0);
		}
		if (Input.GetKeyDown(KeyCode.F10))
		{
			Debug.Log("Test: Balderson");
			Object.FindObjectOfType<BaldersonScript>().StartScreaming();
		}
		if (Input.GetKeyDown(KeyCode.F11))
		{
			Debug.Log("Test: patrona vur");
			game.bossController.StartCoroutine(game.bossController.Hit());
		}
		if (Input.GetKeyDown(KeyCode.F12))
		{
			game.player.ActivateJumpRope();
			Debug.Log("Test: ip atlama");
		}
		if (Input.GetKeyDown(KeyCode.F5))
		{
			PlayerScript player = Object.FindObjectOfType<PlayerScript>();
			NotebookScript best = null;
			foreach (NotebookScript book in Object.FindObjectsOfType<NotebookScript>())
			{
				if (book.up && (best == null || (book.transform.position - player.transform.position).sqrMagnitude < (best.transform.position - player.transform.position).sqrMagnitude))
				{
					best = book;
				}
			}
			if (best == null)
			{
				return;
			}
			Vector3 target = best.transform.position;
			target.y = player.transform.position.y;
			Vector3 direction = Vector3.forward;
			for (int i = 0; i < 8; i++)
			{
				Vector3 candidate = Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward;
				if (!Physics.Raycast(target + candidate * 1.5f, candidate, 5f, -1, QueryTriggerInteraction.Ignore))
				{
					direction = candidate;
					break;
				}
			}
			CharacterController body = player.GetComponent<CharacterController>();
			body.enabled = false;
			player.transform.position = target + direction * 5f;
			player.playerRotation = Quaternion.LookRotation(-direction);
			player.transform.rotation = player.playerRotation;
			body.enabled = true;
			Debug.Log("Test: deftere isinlandi, defter " + game.notebooks);
		}
	}
}
