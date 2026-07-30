// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HaveDynamicBeUnitFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class HaveDynamicBeUnitFilter : IBeUnitPredict
{
  public SharedPBeUnit beUnit;

  protected override bool _invoke(BeUnit unit) => this.beUnit != null && this.beUnit.Value == unit;

  public override void SafeSetReferenceID(int uid) => this.beUnit?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    HaveDynamicBeUnitFilter dynamicBeUnitFilter = ReferencePool.Acquire<HaveDynamicBeUnitFilter>();
    dynamicBeUnitFilter.m_Reverse = this.m_Reverse;
    dynamicBeUnitFilter.beUnit = this.beUnit?.Copy();
    return (IBeUnitPredict) dynamicBeUnitFilter;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.beUnit;
    if (beUnit == null)
      return;
    ((IReference) beUnit).Release();
  }
}
