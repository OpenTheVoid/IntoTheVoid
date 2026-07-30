// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Element7FormulaRadius
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime;

public class Element7FormulaRadius : IRadius
{
  public float baseRadius;

  public BeUnitSnapShot SnapShot { get; set; }

  public BuffUnit buffUnit { get; set; }

  public float GetValue()
  {
    FormulaUtilities.Element7DotRangFormula element7DotRangFormula = FormulaCalculate.Element7DotRangFormula;
    element7DotRangFormula.BaseRang = (double) this.baseRadius;
    BeUnitSnapShot snapShot = this.SnapShot;
    element7DotRangFormula.DotMaxRangFixElement7 = snapShot != null ? (double) snapShot.GetAttrValue(AttributeType.DotMaxRangFixElement7) : 0.0;
    BuffUnit buffUnit = this.buffUnit;
    element7DotRangFormula.BuffLayers = buffUnit != null ? (double) buffUnit.buffLayer : 0.0;
    return (float) element7DotRangFormula.GetValue();
  }
}
