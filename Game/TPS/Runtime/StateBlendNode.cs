// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StateBlendNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public struct StateBlendNode : ISkillNode
{
  [SerializeField]
  public AnimatorMonitor.LayerState LayerState;
  private float duration;

  public SwitchState State { get; set; }

  public int Port { get; set; }

  public AvatarMask SkillMask { get; set; }

  public bool IsAdditive { get; set; }

  public AnimationClip clip { get; set; }

  public AnimationClipPlayable Animation { get; set; }

  public void Init(
    AnimationMixerPlayable mixer,
    SwitchAnimPlayableData data,
    int skillId,
    AnimatorMonitor monitor,
    int totalFrames)
  {
    this.LayerState = data.LayerCondition;
    this.State = data.StateCondition;
    this.clip = monitor.GetClip(data.clipName);
    this.SkillMask = data.mask;
    this.IsAdditive = data.additive;
    this.Animation = AnimationClipPlayable.Create(PlayableExtensions.GetGraph<AnimationMixerPlayable>(mixer), this.clip);
    this.Animation.SetApplyFootIK(false);
    PlayableExtensions.SetDuration<AnimationClipPlayable>(this.Animation, (double) this.clip.length);
    this.Port = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationClipPlayable>(mixer, this.Animation, 0);
    this.duration = (float) PlayableExtensions.GetDuration<AnimationClipPlayable>(this.Animation);
  }

  public void Update(float curFrame, float clipTime)
  {
    PlayableExtensions.SetTime<AnimationClipPlayable>(this.Animation, (double) clipTime);
  }

  public float GetAnimDuration() => this.duration;
}
