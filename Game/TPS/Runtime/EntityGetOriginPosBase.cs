// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetOriginPosBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetOriginPosBase : EntityGetStartPosBase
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
    EntityGetOriginPosBase getOriginPosBase = ReferencePool.Acquire<EntityGetOriginPosBase>();
    getOriginPosBase.PointType = this.PointType;
    getOriginPosBase.mountPointType = this.mountPointType;
    getOriginPosBase.PointName = this.PointName?.Copy();
    return (IEntityGetStartPos) getOriginPosBase;
  }

  public override Vector3 GetPos()
  {
    BeObject beObject = this._caster?.beObject;
    if ((Object) beObject == (Object) null || (Object) beObject.gameObject == (Object) null)
      beObject = this._owner?.beObject;
    if ((bool) (Object) beObject)
      return this.mountPointType == global::MountPointType.ByPointName ? beObject.GetPointPosByName(this.PointName.Value) : beObject.GetPointPos(this.PointType);
    LogManager.LogError($"@Id: {this._excelID} [创建实体组]->[获取起点位置]->[获取创造者坐标] => m_CasterObj = Null && selfObject = Null");
    return Vector3.zero;
  }

  public override void Clear()
  {
    SharedPString pointName = this.PointName;
    if (pointName == null)
      return;
    ((IReference) pointName).Release();
  }
}
