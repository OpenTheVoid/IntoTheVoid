// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.UnitBuffImmuneFlagPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class UnitBuffImmuneFlagPredit : IBeUnitPredict
{
  public BuffFlag ImmuneFlagFlag;

  protected override bool _invoke(BeUnit unit)
  {
    return unit != null && (unit.ImmuneFlag & (InfinityFlags<BuffFlag>) this.ImmuneFlagFlag) != 0;
  }

  public override IBeUnitPredict Copy()
  {
    UnitBuffImmuneFlagPredit immuneFlagPredit = ReferencePool.Acquire<UnitBuffImmuneFlagPredit>();
    immuneFlagPredit.m_Reverse = this.m_Reverse;
    immuneFlagPredit.ImmuneFlagFlag = this.ImmuneFlagFlag;
    return (IBeUnitPredict) immuneFlagPredit;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }
}
