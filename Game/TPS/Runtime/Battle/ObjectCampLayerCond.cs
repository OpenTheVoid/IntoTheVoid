// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ObjectCampLayerCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ObjectCampLayerCond : IGameObjectPredict
{
  public BeUnitCamp Camp;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    ObjectCampLayerCond objectCampLayerCond = ReferencePool.Acquire<ObjectCampLayerCond>();
    objectCampLayerCond.m_Reverse = this.m_Reverse;
    objectCampLayerCond.Camp = this.Camp;
    return (IGameObjectPredict) objectCampLayerCond;
  }

  protected override bool _invoke(GameObject obj)
  {
    if ((Object) obj == (Object) null)
      return false;
    BeUnit beUnit = obj.TryGetBeUnit();
    return beUnit != null && beUnit.BeUnitCamp == this.Camp;
  }

  public override void Clear()
  {
  }
}
