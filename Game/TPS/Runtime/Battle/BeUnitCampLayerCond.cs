// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeUnitCampLayerCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeUnitCampLayerCond : IBeUnitPredict
{
  public BeUnitCamp Camp;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IBeUnitPredict Copy()
  {
    BeUnitCampLayerCond unitCampLayerCond = ReferencePool.Acquire<BeUnitCampLayerCond>();
    unitCampLayerCond.m_Reverse = this.m_Reverse;
    unitCampLayerCond.Camp = this.Camp;
    return (IBeUnitPredict) unitCampLayerCond;
  }

  protected override bool _invoke(BeUnit unit)
  {
    if (unit != null)
      return unit.BeUnitCamp == this.Camp;
    LogManager.LogError("筛选器 判断单位所属阵营层级，筛选器单位为空");
    return false;
  }

  public override void Clear()
  {
  }
}
