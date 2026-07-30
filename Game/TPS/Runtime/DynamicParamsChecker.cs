// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicParamsChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public abstract class DynamicParamsChecker : ISkillControlCondition
{
  public DynamicParamsChecker.Operator CheckerOperator;

  public abstract bool CanTrigger(SkillUnitBase skillUnit);

  public enum Operator
  {
    大于,
    大于等于,
    等于,
    小于,
    小于等于,
    不等于,
  }
}
