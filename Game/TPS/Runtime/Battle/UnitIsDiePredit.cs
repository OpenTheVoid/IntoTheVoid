// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.UnitIsDiePredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class UnitIsDiePredit : IBeUnitPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IBeUnitPredict Copy()
  {
    UnitIsDiePredit unitIsDiePredit = ReferencePool.Acquire<UnitIsDiePredit>();
    unitIsDiePredit.m_Reverse = this.m_Reverse;
    return (IBeUnitPredict) unitIsDiePredit;
  }

  protected override bool _invoke(BeUnit unit) => !unit.Invalid();

  public override void Clear()
  {
  }
}
