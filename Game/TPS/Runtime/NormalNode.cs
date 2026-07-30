// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NormalNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
namespace TPS.RunTime;

public struct NormalNode : ISkillNode
{
  public int Port { get; set; }

  public AvatarMask SkillMask { get; set; }

  public bool IsAdditive { get; set; }

  public AnimationClip clip { get; set; }

  public void Init(
    AnimationMixerPlayable mixer,
    AnimPlayableData data,
    int skillId,
    AnimatorMonitor monitor,
    int totalFrames)
  {
    this.clip = monitor.GetClip(data.clipName);
    this.SkillMask = data.mask;
    this.IsAdditive = data.additive;
  }

  public void Update(float curFrame, float clipTime)
  {
  }

  public float GetAnimDuration() => 1f;
}
