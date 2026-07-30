// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetSelfPosBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetSelfPosBase : EntityGetStartPosBase
{
  public global::MountPointType mountPointType = global::MountPointType.ByPointType;
  public SharedPString PointName;
  public TPSData.PointType PointType;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.PointName?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartPos Copy()
  {
    EntityGetSelfPosBase entityGetSelfPosBase = ReferencePool.Acquire<EntityGetSelfPosBase>();
    entityGetSelfPosBase.PointType = this.PointType;
    entityGetSelfPosBase.mountPointType = this.mountPointType;
    entityGetSelfPosBase.PointName = this.PointName?.Copy();
    return (IEntityGetStartPos) entityGetSelfPosBase;
  }

  public override Vector3 GetPos()
  {
    BeObject beObject1 = this._owner?.beObject;
    if ((Object) beObject1 != (Object) null && (Object) beObject1.gameObject != (Object) null)
      return beObject1.GetPointPos(this.PointType);
    BeObject beObject2 = this._caster?.beObject;
    if ((Object) beObject2 != (Object) null && (Object) beObject2.gameObject != (Object) null)
      return beObject2.GetPointPos(this.PointType);
    LogManager.LogError($"@Id: {this._excelID} [创建实体组]->[获取起点位置]->[当前实体位置] => m_CasterObj = Null && selfObject = Null");
    return new Vector3(0.0f, 9999f, 0.0f);
  }

  public override void Clear()
  {
    SharedPString pointName = this.PointName;
    if (pointName == null)
      return;
    ((IReference) pointName).Release();
  }
}
