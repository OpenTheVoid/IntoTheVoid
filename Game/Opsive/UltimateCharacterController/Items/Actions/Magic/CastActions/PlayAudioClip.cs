// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.PlayAudioClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class PlayAudioClip : CastAction
{
  [Tooltip("The AudioClip that should be played. A random AudioClip will be selected.")]
  [SerializeField]
  protected AudioClip[] m_AudioClips;
  [Tooltip("Plays the AudioClip at the origin. If the value is false the character position will be used.")]
  [SerializeField]
  protected bool m_PlayAtOrigin = true;
  [Tooltip("Should the AudioClip loop?")]
  [SerializeField]
  protected bool m_Loop;
  [Tooltip("The duration of the AudioSource fade. Set to 0 to disable fading out.")]
  [SerializeField]
  protected float m_FadeOutDuration = 0.1f;
  [Tooltip("The amount to fade out the AudioSource.")]
  [SerializeField]
  protected float m_FadeStep = 0.05f;
  private AudioSource m_AudioSource;
  private ScheduledEventBase m_FadeEvent;

  public AudioClip[] AudioClips
  {
    get => this.m_AudioClips;
    set => this.m_AudioClips = value;
  }

  public bool PlayAtOrigin
  {
    get => this.m_PlayAtOrigin;
    set => this.m_PlayAtOrigin = value;
  }

  public bool Loop
  {
    get => this.m_Loop;
    set => this.m_Loop = value;
  }

  public float FadeOutDuration
  {
    get => this.m_FadeOutDuration;
    set => this.m_FadeOutDuration = value;
  }

  public float FadeStep
  {
    get => this.m_FadeStep;
    set => this.m_FadeStep = value;
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    if ((UnityEngine.Object) this.m_AudioSource != (UnityEngine.Object) null && this.m_FadeEvent == null)
      return;
    if (this.m_AudioClips == null || this.m_AudioClips.Length == 0)
    {
      Debug.LogError((object) "Error: An Audio Clip must be specified.", (UnityEngine.Object) this.m_MagicItem);
    }
    else
    {
      AudioClip audioClip = this.m_AudioClips[UnityEngine.Random.Range(0, this.m_AudioClips.Length)];
      if ((UnityEngine.Object) audioClip == (UnityEngine.Object) null)
      {
        Debug.Log((object) "Error: The Audio Clip array has a null value.");
      }
      else
      {
        this.m_AudioSource = AudioManager.PlayAtPosition(audioClip, this.m_PlayAtOrigin ? origin.position : this.m_GameObject.transform.position);
        if ((UnityEngine.Object) this.m_AudioSource != (UnityEngine.Object) null)
        {
          this.m_AudioSource.volume = 1f;
          this.m_AudioSource.loop = this.m_Loop;
        }
        if (this.m_FadeEvent == null)
          return;
        SchedulerBase.Cancel(this.m_FadeEvent);
        this.m_FadeEvent = (ScheduledEventBase) null;
      }
    }
  }

  public override void Stop()
  {
    base.Stop();
    if (!((UnityEngine.Object) this.m_AudioSource != (UnityEngine.Object) null))
      return;
    if ((double) this.m_FadeOutDuration > 0.0)
    {
      this.FadeAudio(this.m_FadeOutDuration / (1f / this.m_FadeStep));
    }
    else
    {
      this.m_AudioSource.Stop();
      this.m_AudioSource = (AudioSource) null;
    }
  }

  private void FadeAudio(float interval)
  {
    this.m_AudioSource.volume -= this.m_FadeStep;
    if ((double) this.m_AudioSource.volume > 0.0)
    {
      this.m_FadeEvent = SchedulerBase.Schedule<float>(interval, new Action<float>(this.FadeAudio), interval);
    }
    else
    {
      this.m_AudioSource.Stop();
      this.m_AudioSource = (AudioSource) null;
      this.m_FadeEvent = (ScheduledEventBase) null;
    }
  }
}
