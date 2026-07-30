// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SwitchBySkillIDNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public struct SwitchBySkillIDNode : ISkillNode
{
  private AnimationMixerPlayable _mixer;

  [SerializeField]
  public int SkillID { get; set; }

  public int FadeIn { get; set; }

  public int FadeOut { get; set; }

  public int DurationFrame { get; set; }

  public int Port { get; set; }

  public AvatarMask SkillMask { get; set; }

  public bool IsAdditive { get; set; }

  public AnimationClip clip { get; set; }

  public AnimationClipPlayable Animation { get; set; }

  private float duration { get; set; }

  public void Init(
    AnimationMixerPlayable mixer,
    SkillSwitchAnimPlayableData data,
    int skillId,
    AnimatorMonitor monitor,
    int totalFrames)
  {
    this.SkillID = data.playSkillID;
    this.FadeIn = data.fadeIn;
    this.FadeOut = data.fadeOut;
    this.DurationFrame = data.durationFrame;
    this.clip = monitor.GetClip(data.clipName);
    this.SkillMask = data.mask;
    this.IsAdditive = data.additive;
    this.Animation = AnimationClipPlayable.Create(PlayableExtensions.GetGraph<AnimationMixerPlayable>(mixer), this.clip);
    this.Animation.SetApplyFootIK(false);
    PlayableExtensions.SetDuration<AnimationClipPlayable>(this.Animation, (double) this.clip.length);
    this._mixer = mixer;
    this.Port = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationClipPlayable>(mixer, this.Animation, 0);
    this.duration = (float) PlayableExtensions.GetDuration<AnimationClipPlayable>(this.Animation);
  }

  public void Update(float curFrame, float clipTime)
  {
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixer, this.Port, this.BlendClip(curFrame));
    PlayableExtensions.SetTime<AnimationClipPlayable>(this.Animation, (double) clipTime);
  }

  private float BlendClip(float clipFrame)
  {
    float num1;
    if ((double) clipFrame < (double) this.FadeIn)
      num1 = clipFrame / (float) this.FadeIn;
    else if ((double) clipFrame >= (double) (this.DurationFrame - this.FadeOut))
    {
      int num2 = this.DurationFrame - this.FadeOut;
      num1 = this.FadeOut > 0 ? (float) (1.0 - (double) (clipFrame - (float) num2) / (double) this.FadeOut) : 0.0f;
    }
    else
      num1 = 1f;
    return num1;
  }

  public float GetAnimDuration() => this.duration;
}
