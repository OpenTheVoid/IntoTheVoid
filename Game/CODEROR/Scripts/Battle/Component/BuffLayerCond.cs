// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.BuffLayerCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class BuffLayerCond : EditorShowCond
{
  public int buffID;
  public Operator TheOperator;
  public int buffLayer;

  protected override bool _invoke()
  {
    if (this.m_BeUnit == null)
      return this.OnCondition(0, this.buffLayer);
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) this.m_BeUnit, this.buffID);
    return buff == null ? this.OnCondition(0, this.buffLayer) : this.OnCondition(buff.buffLayer, this.buffLayer);
  }

  private bool OnCondition(int value, int checkValue)
  {
    switch (this.TheOperator)
    {
      case Operator.等于:
        return value == checkValue;
      case Operator.大于:
        return value > checkValue;
      case Operator.大于等于:
        return value >= checkValue;
      case Operator.小于:
        return value < checkValue;
      case Operator.小于等于:
        return value <= checkValue;
      case Operator.不等于:
        return value != checkValue;
      default:
        return false;
    }
  }
}
