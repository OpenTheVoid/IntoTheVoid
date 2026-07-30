// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillClipLogicNodeExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class SkillClipLogicNodeExtensions
{
  public static void Configure(
    this SkillClipLogicNode node,
    float weight,
    bool isAdditive,
    AvatarMask mask,
    int fadeIn,
    int fadeOut)
  {
    node.SetClipAdditive(isAdditive);
    node.AddAvatarMask(mask);
    node.AddClipWeight(weight);
    node.SetClipFadeIn((float) fadeIn);
    node.SetClipFadeOut((float) fadeOut);
  }
}
