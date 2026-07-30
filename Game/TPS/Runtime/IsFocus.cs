// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IsFocus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class IsFocus : ISkillControlCondition
{
  public bool Revert;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    AnimatorMonitor animatorMonitor = skillUnit?.OriginCreate?.beObject?.AnimatorMonitor;
    if ((Object) animatorMonitor == (Object) null)
      return false;
    bool flag = animatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus);
    return !this.Revert ? flag : !flag;
  }
}
