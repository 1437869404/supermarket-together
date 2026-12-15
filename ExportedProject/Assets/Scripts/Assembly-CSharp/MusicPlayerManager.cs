using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MyBox;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MusicPlayerManager : Singleton<MusicPlayerManager>
{
	[CompilerGenerated]
	private sealed class _003CFadeIn_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MusicPlayerManager _003C_003E4__this;

		public float fadeTime;

		private float _003CelapsedTime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CFadeIn_003Ed__35(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CFadeOut_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MusicPlayerManager _003C_003E4__this;

		public float fadeTime;

		private AudioSource[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private AudioSource _003CmusicPlayerAudioSource_003E5__4;

		private float _003CstartVolume_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CFadeOut_003Ed__34(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CSkipTrack_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MusicPlayerManager _003C_003E4__this;

		public int direction;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSkipTrack_003Ed__21(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CWaitFinish_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MusicPlayerManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CWaitFinish_003Ed__29(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[Header("List of Tracks")]
	[SerializeField]
	private TrackSO[] audioTracks;

	[SerializeField]
	private Image m_MusicArt;

	[SerializeField]
	private Image m_pauseImage;

	[SerializeField]
	private Image m_playImage;

	private int trackIndex;

	public bool isTrackPlay;

	private float audioVolume;

	private float playBackTime;

	public Slider volumeSlider;

	public Slider timerSlider;

	[Header("Text UI")]
	[SerializeField]
	private TextMeshProUGUI trackTextUI;

	private Coroutine m_cachedFinishNumerator;

	private AudioSource[] childAudioSources;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationQuit()
	{
	}

	public void OnVolumeChange(float value)
	{
	}

	public void OnTimerChange(float value)
	{
	}

	public void SkipForwardButton()
	{
	}

	public void SkipBackwardButton()
	{
	}

	public void SetPlayBackTime()
	{
	}

	[IteratorStateMachine(typeof(_003CSkipTrack_003Ed__21))]
	private IEnumerator SkipTrack(int direction)
	{
		return null;
	}

	private void UpdateTrack(int index)
	{
	}

	public void SyncSpeaker()
	{
	}

	public void AudioVolume(float volume)
	{
	}

	public void AudioTime(float time)
	{
	}

	public void GamepadAudioTime(bool isDec)
	{
	}

	public void GamepadAudioVolume(bool isDec)
	{
	}

	public void PlayAudio()
	{
	}

	[IteratorStateMachine(typeof(_003CWaitFinish_003Ed__29))]
	private IEnumerator WaitFinish()
	{
		return null;
	}

	private void CheckFinish()
	{
	}

	public void PauseAudio()
	{
	}

	public void GamepadSwitchPlay()
	{
	}

	public void StopAudio()
	{
	}

	[IteratorStateMachine(typeof(_003CFadeOut_003Ed__34))]
	public IEnumerator FadeOut(float fadeTime)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFadeIn_003Ed__35))]
	public IEnumerator FadeIn(float fadeTime)
	{
		return null;
	}
}
