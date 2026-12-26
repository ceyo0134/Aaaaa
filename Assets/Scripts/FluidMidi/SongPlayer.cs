using UnityEngine;

namespace FluidMidi
{
	// PC'deki MIDI eklentisi yalnizca Windows'ta calisiyor. Ayni muzik her hiz icin onceden kaydedildi
	// (Resources/BossLoop); hiz degisince parcanin ayni yerinden o hizdaki kayda gecilir.
	public class SongPlayer : MonoBehaviour
	{
		private const float Step = 0.05f;

		private const int Count = 20;

		private readonly AudioClip[] clips = new AudioClip[Count];

		private AudioSource source;

		private int index = -1;

		private bool playing;

		private bool frozen;

		private float tempo = 1f;

		public bool IsPaused { get; private set; }

		public bool IsPlaying => playing && !IsPaused;

		public float Tempo
		{
			get
			{
				return tempo;
			}
			set
			{
				if (Mathf.Approximately(tempo, value))
				{
					return;
				}
				tempo = value;
				Apply();
			}
		}

		private void Awake()
		{
			source = gameObject.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.loop = true;
			source.spatialBlend = 0f;
		}

		private void Apply()
		{
			if (!playing)
			{
				return;
			}
			frozen = tempo < 0.5f;
			if (!frozen)
			{
				int next = Mathf.Clamp(Mathf.RoundToInt((tempo - 1f) / Step), 0, Count - 1);
				if (next != index)
				{
					float place = source.clip != null ? source.time / source.clip.length : 0f;
					if (clips[next] == null)
					{
						clips[next] = Resources.Load<AudioClip>("BossLoop/BossLoop_" + next.ToString("00"));
					}
					if (clips[next] == null)
					{
						Debug.LogError("Patron muzigi bulunamadi: " + next);
						return;
					}
					index = next;
					source.clip = clips[next];
					source.Play();
					source.time = place * source.clip.length;
					Debug.Log("Patron muzigi hiz " + tempo.ToString("F2"));
				}
			}
			UpdatePause();
		}

		private void UpdatePause()
		{
			if (IsPaused || frozen)
			{
				source.Pause();
			}
			else
			{
				source.UnPause();
			}
		}

		public void Play()
		{
			playing = true;
			IsPaused = false;
			if (index >= 0)
			{
				source.time = 0f;
				source.Play();
			}
			Apply();
		}

		public void Stop()
		{
			playing = false;
			index = -1;
			source.Stop();
			source.clip = null;
		}

		public void Pause()
		{
			IsPaused = true;
			UpdatePause();
		}

		public void Resume()
		{
			IsPaused = false;
			if (playing)
			{
				UpdatePause();
			}
		}
	}
}
