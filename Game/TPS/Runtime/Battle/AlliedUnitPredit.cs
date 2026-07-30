// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.AlliedUnitPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class AlliedUnitPredit : IBeUnitPredict
{
  protected override bool _invoke(BeUnit unit) => unit is AlliedUnit;

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    AlliedUnitPredit alliedUnitPredit = ReferencePool.Acquire<AlliedUnitPredit>();
    alliedUnitPredit.m_Reverse = this.m_Reverse;
    return (IBeUnitPredict) alliedUnitPredit;
  }
}
