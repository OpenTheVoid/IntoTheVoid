// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Effects.PlayAudioClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Effects;

public class PlayAudioClip : Effect
{
  [Tooltip("A set of AudioClips that can be played when the effect is started.")]
  [HideInInspector]
  [SerializeField]
  protected AudioClipSet m_AudioClipSet = new AudioClipSet();

  public AudioClipSet AudioClipSet
  {
    get => this.m_AudioClipSet;
    set => this.m_AudioClipSet = value;
  }

  public override bool CanStartEffect() => this.m_AudioClipSet.AudioClips.Length != 0;

  protected override void EffectStarted()
  {
    base.EffectStarted();
    AudioSource audioSource = this.m_AudioClipSet.PlayAudioClip(this.m_GameObject);
    if (!((UnityEngine.Object) audioSource != (UnityEngine.Object) null))
      return;
    SchedulerBase.ScheduleFixed(audioSource.clip.length, new Action(((Effect) this).StopEffect));
  }
}
