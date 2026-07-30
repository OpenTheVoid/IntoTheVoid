// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InputDirectionCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InputDirectionCondition : ISkillControlCondition
{
  public InputDirectionCondition.Operator xOp;
  public float xThreshold;
  public InputDirectionCondition.Operator yOp;
  public float yThreshold;
  public InputDirectionCondition.LogicOperator logicOperator;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    if (!(skillUnit.OriginalCreator is CharacterUnit originalCreator))
      return false;
    bool flag1 = this.xOp != 0;
    bool flag2 = this.yOp != 0;
    bool flag3 = true;
    bool flag4 = true;
    if (flag1)
      flag3 = this.Compare(originalCreator.beObject.CharacterLocomotionHandler.HorizontalMovement, this.xThreshold, this.xOp);
    if (flag2)
      flag4 = this.Compare(originalCreator.beObject.CharacterLocomotionHandler.ForwardMovement, this.yThreshold, this.yOp);
    if (!flag1 && !flag2)
      return true;
    if (flag1 && !flag2)
      return flag3;
    if (!flag1 & flag2)
      return flag4;
    return this.logicOperator != InputDirectionCondition.LogicOperator.AND ? flag3 | flag4 : flag3 & flag4;
  }

  private bool Compare(float value, float targetValue, InputDirectionCondition.Operator op)
  {
    switch (op)
    {
      case InputDirectionCondition.Operator.关闭:
        return true;
      case InputDirectionCondition.Operator.等于:
        return (double) Mathf.Abs(value - targetValue) <= 0.0;
      case InputDirectionCondition.Operator.大于:
        return (double) value > (double) targetValue;
      case InputDirectionCondition.Operator.大于等于:
        return (double) value >= (double) targetValue;
      case InputDirectionCondition.Operator.小于:
        return (double) value < (double) targetValue;
      case InputDirectionCondition.Operator.小于等于:
        return (double) value <= (double) targetValue;
      case InputDirectionCondition.Operator.不等于:
        return (double) Mathf.Abs(value - targetValue) > 0.0;
      default:
        return false;
    }
  }

  public enum Operator
  {
    关闭,
    等于,
    大于,
    大于等于,
    小于,
    小于等于,
    不等于,
  }

  public enum LogicOperator
  {
    AND,
    OR,
  }
}
