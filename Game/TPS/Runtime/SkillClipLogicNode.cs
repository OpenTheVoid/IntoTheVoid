// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillClipLogicNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SkillClipLogicNode
{
  public float ClipWeight;
  public float FadeInTime;
  public float FadeOutTime;
  public bool IsAdditive;
  public AvatarMask SkillMask;

  public SkillClipLogicNode() => this.SkillMask = (AvatarMask) null;

  public void Reset()
  {
    this.SkillMask = (AvatarMask) null;
    this.IsAdditive = false;
    this.ClipWeight = 0.0f;
    this.FadeOutTime = 0.0f;
    this.FadeInTime = 0.0f;
  }

  public void SetClipFadeOut(float fadeOutTime) => this.FadeOutTime = fadeOutTime;

  public void SetClipFadeIn(float fadeInTime) => this.FadeInTime = fadeInTime;

  public void SetClipAdditive(bool isAdditive) => this.IsAdditive |= isAdditive;

  public void AddClipWeight(float clipWeight) => this.ClipWeight += clipWeight;

  public void AddAvatarMask(AvatarMask skillMask) => this.SkillMask = skillMask;
}
