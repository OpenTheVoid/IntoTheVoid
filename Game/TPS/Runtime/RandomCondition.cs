// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RandomCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RandomCondition : ISkillControlCondition
{
  public float random;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    return (double) Random.Range(0.0f, 1f) <= (double) this.random;
  }
}
