// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeUnitCampCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeUnitCampCond : IBeUnitPredict
{
  public BeUnitCampRelation Camp;
  public SharedPBeUnit Unit;

  public override void SafeSetReferenceID(int uid) => this.Unit?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    BeUnitCampCond beUnitCampCond = ReferencePool.Acquire<BeUnitCampCond>();
    beUnitCampCond.m_Reverse = this.m_Reverse;
    beUnitCampCond.Camp = this.Camp;
    beUnitCampCond.Unit = this.Unit?.Copy();
    return (IBeUnitPredict) beUnitCampCond;
  }

  protected override bool _invoke(BeUnit unit)
  {
    if (unit == null)
    {
      LogManager.LogError("筛选器 判断单位所属阵营，筛选器单位为空");
      return false;
    }
    if (this.Unit != null && this.Unit?.Value != null)
      return BeUnitCampUtility.CheckCampRelation(this.Unit.Value, unit, this.Camp);
    LogManager.LogError("筛选器 判断单位所属阵营，用于对比的单位为空");
    return false;
  }

  public override void Clear()
  {
    SharedPBeUnit unit = this.Unit;
    if (unit == null)
      return;
    ((IReference) unit).Release();
  }
}
