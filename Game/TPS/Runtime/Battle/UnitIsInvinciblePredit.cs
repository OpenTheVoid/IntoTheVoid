// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.UnitIsInvinciblePredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class UnitIsInvinciblePredit : IBeUnitPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IBeUnitPredict Copy()
  {
    UnitIsInvinciblePredit invinciblePredit = ReferencePool.Acquire<UnitIsInvinciblePredit>();
    invinciblePredit.m_Reverse = this.m_Reverse;
    return (IBeUnitPredict) invinciblePredit;
  }

  protected override bool _invoke(BeUnit unit) => unit.HasState(StateFlag.Invincible);

  public override void Clear()
  {
  }
}
