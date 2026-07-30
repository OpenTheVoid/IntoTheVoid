// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.AlliedTypePredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class AlliedTypePredit : IBeUnitPredict
{
  public CampType AlliedType;

  protected override bool _invoke(BeUnit unit)
  {
    return unit is AlliedUnit alliedUnit && alliedUnit.AlliedSht != null && alliedUnit.AlliedSht.AlliedType != CampType.Null && this.AlliedType == alliedUnit.AlliedSht.AlliedType;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    AlliedTypePredit alliedTypePredit = ReferencePool.Acquire<AlliedTypePredit>();
    alliedTypePredit.m_Reverse = this.m_Reverse;
    alliedTypePredit.AlliedType = this.AlliedType;
    return (IBeUnitPredict) alliedTypePredit;
  }
}
