// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class BuffCondition : ISkillControlCondition
{
  public int buffID;
  public BuffCondition.Operator TheOperator;
  public int buffLayer;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) skillUnit.OriginalCreator, this.buffID);
    return buff == null ? this.OnCondition(0, this.buffLayer) : this.OnCondition(buff.buffLayer, this.buffLayer);
  }

  private bool OnCondition(int value, int checkerValue)
  {
    switch (this.TheOperator)
    {
      case BuffCondition.Operator.等于:
        return value == checkerValue;
      case BuffCondition.Operator.大于:
        return value > checkerValue;
      case BuffCondition.Operator.大于等于:
        return value >= checkerValue;
      case BuffCondition.Operator.小于:
        return value < checkerValue;
      case BuffCondition.Operator.小于等于:
        return value <= checkerValue;
      case BuffCondition.Operator.不等于:
        return value != checkerValue;
      default:
        return false;
    }
  }

  public enum Operator
  {
    等于,
    大于,
    大于等于,
    小于,
    小于等于,
    不等于,
  }
}
