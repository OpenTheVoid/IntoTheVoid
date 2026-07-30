// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ObjectCampCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ObjectCampCond : IGameObjectPredict
{
  public BeUnitCampRelation Camp;
  public SharedPBeUnit Unit;

  public override void SafeSetReferenceID(int uid) => this.Unit?.SafeSetReferenceID(uid);

  public override IGameObjectPredict Copy()
  {
    ObjectCampCond objectCampCond = ReferencePool.Acquire<ObjectCampCond>();
    objectCampCond.m_Reverse = this.m_Reverse;
    objectCampCond.Camp = this.Camp;
    objectCampCond.Unit = this.Unit?.Copy();
    return (IGameObjectPredict) objectCampCond;
  }

  protected override bool _invoke(GameObject obj)
  {
    return !((Object) obj == (Object) null) && this.Unit != null && this.Unit?.Value != null && BeUnitCampUtility.CheckCampRelation(this.Unit.Value, obj.TryGetBeUnit(), this.Camp);
  }

  public override void Clear()
  {
    SharedPBeUnit unit = this.Unit;
    if (unit == null)
      return;
    ((IReference) unit).Release();
  }
}
