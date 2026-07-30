// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultSoundAgentHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Sound;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultSoundAgentHelper : SoundAgentHelperBase
{
  private Transform m_CachedTransform;
  private AudioSource m_AudioSource;
  private EntityLogic m_BindingEntityLogic;
  private float m_VolumeWhenPause;
  private bool m_ApplicationPauseFlag;
  private EventHandler<ResetSoundAgentEventArgs> m_ResetSoundAgentEventHandler;

  public override bool IsPlaying => this.m_AudioSource.isPlaying;

  public override float Length
  {
    get
    {
      return !((UnityEngine.Object) this.m_AudioSource.clip != (UnityEngine.Object) null) ? 0.0f : this.m_AudioSource.clip.length;
    }
  }

  public override float Time
  {
    get => this.m_AudioSource.time;
    set => this.m_AudioSource.time = value;
  }

  public override bool Mute
  {
    get => this.m_AudioSource.mute;
    set => this.m_AudioSource.mute = value;
  }

  public override bool Loop
  {
    get => this.m_AudioSource.loop;
    set => this.m_AudioSource.loop = value;
  }

  public override int Priority
  {
    get => 128 /*0x80*/ - this.m_AudioSource.priority;
    set => this.m_AudioSource.priority = 128 /*0x80*/ - value;
  }

  public override float Volume
  {
    get => this.m_AudioSource.volume;
    set => this.m_AudioSource.volume = value;
  }

  public override float Pitch
  {
    get => this.m_AudioSource.pitch;
    set => this.m_AudioSource.pitch = value;
  }

  public override float PanStereo
  {
    get => this.m_AudioSource.panStereo;
    set => this.m_AudioSource.panStereo = value;
  }

  public override float SpatialBlend
  {
    get => this.m_AudioSource.spatialBlend;
    set => this.m_AudioSource.spatialBlend = value;
  }

  public override float MaxDistance
  {
    get => this.m_AudioSource.maxDistance;
    set => this.m_AudioSource.maxDistance = value;
  }

  public override float DopplerLevel
  {
    get => this.m_AudioSource.dopplerLevel;
    set => this.m_AudioSource.dopplerLevel = value;
  }

  public override AudioMixerGroup AudioMixerGroup
  {
    get => this.m_AudioSource.outputAudioMixerGroup;
    set => this.m_AudioSource.outputAudioMixerGroup = value;
  }

  public override event EventHandler<ResetSoundAgentEventArgs> ResetSoundAgent
  {
    add => this.m_ResetSoundAgentEventHandler += value;
    remove => this.m_ResetSoundAgentEventHandler -= value;
  }

  public override void Play(float fadeInSeconds)
  {
    this.StopAllCoroutines();
    this.m_AudioSource.Play();
    if ((double) fadeInSeconds <= 0.0)
      return;
    float volume = this.m_AudioSource.volume;
    this.m_AudioSource.volume = 0.0f;
    this.StartCoroutine(this.FadeToVolume(this.m_AudioSource, volume, fadeInSeconds));
  }

  public override void Stop(float fadeOutSeconds)
  {
    this.StopAllCoroutines();
    if ((double) fadeOutSeconds > 0.0 && this.gameObject.activeInHierarchy)
      this.StartCoroutine(this.StopCo(fadeOutSeconds));
    else
      this.m_AudioSource.Stop();
  }

  public override void Pause(float fadeOutSeconds)
  {
    this.StopAllCoroutines();
    this.m_VolumeWhenPause = this.m_AudioSource.volume;
    if ((double) fadeOutSeconds > 0.0 && this.gameObject.activeInHierarchy)
      this.StartCoroutine(this.PauseCo(fadeOutSeconds));
    else
      this.m_AudioSource.Pause();
  }

  public override void Resume(float fadeInSeconds)
  {
    this.StopAllCoroutines();
    this.m_AudioSource.UnPause();
    if ((double) fadeInSeconds > 0.0)
      this.StartCoroutine(this.FadeToVolume(this.m_AudioSource, this.m_VolumeWhenPause, fadeInSeconds));
    else
      this.m_AudioSource.volume = this.m_VolumeWhenPause;
  }

  public override void Reset()
  {
    this.m_CachedTransform.localPosition = Vector3.zero;
    this.m_AudioSource.clip = (AudioClip) null;
    this.m_BindingEntityLogic = (EntityLogic) null;
    this.m_VolumeWhenPause = 0.0f;
  }

  public override bool SetSoundAsset(object soundAsset)
  {
    AudioClip audioClip = soundAsset as AudioClip;
    if ((UnityEngine.Object) audioClip == (UnityEngine.Object) null)
      return false;
    this.m_AudioSource.clip = audioClip;
    return true;
  }

  public override void SetBindingEntity(Entity bindingEntity)
  {
    this.m_BindingEntityLogic = bindingEntity.Logic;
    if ((UnityEngine.Object) this.m_BindingEntityLogic != (UnityEngine.Object) null)
    {
      this.UpdateAgentPosition();
    }
    else
    {
      if (this.m_ResetSoundAgentEventHandler == null)
        return;
      ResetSoundAgentEventArgs e = ResetSoundAgentEventArgs.Create();
      this.m_ResetSoundAgentEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  public override void SetWorldPosition(Vector3 worldPosition)
  {
    this.m_CachedTransform.position = worldPosition;
  }

  private void Awake()
  {
    this.m_CachedTransform = this.transform;
    this.m_AudioSource = this.gameObject.SafeAddComponent<AudioSource>();
    this.m_AudioSource.playOnAwake = false;
    this.m_AudioSource.rolloffMode = AudioRolloffMode.Custom;
  }

  private void Update()
  {
    if (!this.m_ApplicationPauseFlag && !this.IsPlaying && (UnityEngine.Object) this.m_AudioSource.clip != (UnityEngine.Object) null && this.m_ResetSoundAgentEventHandler != null)
    {
      ResetSoundAgentEventArgs e = ResetSoundAgentEventArgs.Create();
      this.m_ResetSoundAgentEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
    else
    {
      if (!((UnityEngine.Object) this.m_BindingEntityLogic != (UnityEngine.Object) null))
        return;
      this.UpdateAgentPosition();
    }
  }

  private void OnApplicationPause(bool pause) => this.m_ApplicationPauseFlag = pause;

  private void UpdateAgentPosition()
  {
    if (this.m_BindingEntityLogic.Available)
    {
      this.m_CachedTransform.position = this.m_BindingEntityLogic.CachedTransform.position;
    }
    else
    {
      if (this.m_ResetSoundAgentEventHandler == null)
        return;
      ResetSoundAgentEventArgs e = ResetSoundAgentEventArgs.Create();
      this.m_ResetSoundAgentEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  private IEnumerator StopCo(float fadeOutSeconds)
  {
    yield return (object) this.FadeToVolume(this.m_AudioSource, 0.0f, fadeOutSeconds);
    this.m_AudioSource.Stop();
  }

  private IEnumerator PauseCo(float fadeOutSeconds)
  {
    yield return (object) this.FadeToVolume(this.m_AudioSource, 0.0f, fadeOutSeconds);
    this.m_AudioSource.Pause();
  }

  private IEnumerator FadeToVolume(AudioSource audioSource, float volume, float duration)
  {
    float time = 0.0f;
    float originalVolume = audioSource.volume;
    while ((double) time < (double) duration)
    {
      time += UnityEngine.Time.deltaTime;
      audioSource.volume = Mathf.Lerp(originalVolume, volume, time / duration);
      yield return (object) new WaitForEndOfFrame();
    }
    audioSource.volume = volume;
  }
}
