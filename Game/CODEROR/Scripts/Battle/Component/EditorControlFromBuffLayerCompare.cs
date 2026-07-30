// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromBuffLayerCompare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromBuffLayerCompare : EditorControlFromCharacterBoolCondBase
{
  public int BuffID;
  public Operator TheOperator;
  public EditorControlFrom<float> CheckValue;

  public override void Init()
  {
    if (!(this.CheckValue is EditorControlFromCharacter<float> checkValue))
      return;
    checkValue.SetCharacter(this._characterUnit);
  }

  public override bool TryGetValue(out bool value)
  {
    value = false;
    float checkValue;
    if (this._characterUnit == null || this.BuffID == 0 || !this.CheckValue.TryGetValue(out checkValue))
      return false;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID);
    int buffLayer = buff != null ? buff.buffLayer : 0;
    value = this.OnCondition((float) buffLayer, checkValue);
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
