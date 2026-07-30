// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.BuffLayerPerOperatorCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class BuffLayerPerOperatorCond : EditorControlFromCharacterBoolCondBase
{
  public int buffID;
  public Operator TheOperator;
  public float checkValue;

  public override void Init()
  {
  }

  public override bool TryGetValue(out bool value)
  {
    value = false;
    if (this._characterUnit == null)
      return false;
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) this._characterUnit, this.buffID);
    bool flag = this.OnCondition((float) ((double) (buff?.buffLayer ?? 0.0)) / (float) ((double) (buff?.MaxStack ?? 1.0)), this.checkValue);
    value = this.Reverse ? !flag : flag;
    return true;
  }

  private bool OnCondition(float value, float checkValue)
  {
    switch (this.TheOperator)
    {
      case Operator.等于:
        return (double) value == (double) checkValue;
      case Operator.大于:
        return (double) value > (double) checkValue;
      case Operator.大于等于:
        return (double) value >= (double) checkValue;
      case Operator.小于:
        return (double) value < (double) checkValue;
      case Operator.小于等于:
        return (double) value <= (double) checkValue;
      case Operator.不等于:
        return (double) value != (double) checkValue;
      default:
        return false;
    }
  }
}
