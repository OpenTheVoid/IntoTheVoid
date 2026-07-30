// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HaveBeUnitInListFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class HaveBeUnitInListFilter : IBeUnitPredict
{
  public SharedPBeUnitList beUnitList;

  protected override bool _invoke(BeUnit unit)
  {
    if (this.beUnitList == null || this.beUnitList.Value == null)
      return false;
    foreach (BeUnit beUnit in this.beUnitList.Value)
    {
      if (beUnit == unit)
        return true;
    }
    return false;
  }

  public override void SafeSetReferenceID(int uid) => this.beUnitList?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    HaveBeUnitInListFilter unitInListFilter = ReferencePool.Acquire<HaveBeUnitInListFilter>();
    unitInListFilter.m_Reverse = this.m_Reverse;
    unitInListFilter.beUnitList = this.beUnitList?.Copy();
    return (IBeUnitPredict) unitInListFilter;
  }

  public override void Clear()
  {
    SharedPBeUnitList beUnitList = this.beUnitList;
    if (beUnitList == null)
      return;
    ((IReference) beUnitList).Release();
  }
}
