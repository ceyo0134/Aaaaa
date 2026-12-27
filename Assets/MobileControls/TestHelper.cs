using UnityEngine;

// Sadece emulator testi icin: oyun "ceyotest" parametresiyle baslatilirsa calisir, normal acilista hic eklenmez.
// F5: en yakin deftere isinla, F6: eline BSODA ver.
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

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F7))
		{
			foreach (UnityEngine.AI.NavMeshAgent agent in Object.FindObjectsOfType<UnityEngine.AI.NavMeshAgent>())
			{
				Debug.Log("Test: " + agent.name + " konum " + agent.transform.position + " navmesh " + agent.isOnNavMesh + " yol " + agent.hasPath + " hiz " + agent.velocity.magnitude.ToString("F1") + " uzaklik " + Vector3.Distance(agent.transform.position, game.player.transform.position).ToString("F0"));
			}
			Debug.Log("Test: OYUNCU konum " + game.player.transform.position + " yon " + game.player.transform.eulerAngles.y.ToString("F0") + " imlec " + Cursor.lockState + " fps " + (1f / Time.smoothDeltaTime).ToString("F0") + "/" + Application.targetFrameRate + " hassasiyet " + game.player.mouseSensitivity);
			Debug.Log("Test: yuva " + game.itemSelected + " defter " + game.notebooks + " spoop " + game.spoopMode);
		}
		if (Input.GetKeyDown(KeyCode.F8))
		{
			string[] levels = { "School Easy", "Jan School", "Kolay Jan School", "Oğlum Salın Lan", "BEN TEORİ187" };
			string next = levels[level++ % levels.Length];
			Debug.Log("Test: bolum " + next);
			Time.timeScale = 1f;
			UnityEngine.SceneManagement.SceneManager.LoadScene(next);
		}
		if (Input.GetKeyDown(KeyCode.F9))
		{
			while (game.notebooks < 14)
			{
				game.CollectNotebook();
			}
			Debug.Log("Test: 14 defter tamam");
		}
		if (Input.GetKeyDown(KeyCode.F6))
		{
			game.CollectItem(4);
			Debug.Log("Test: BSODA verildi");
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
