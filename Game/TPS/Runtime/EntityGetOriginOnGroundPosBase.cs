// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetOriginOnGroundPosBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetOriginOnGroundPosBase : EntityGetStartPosBase
{
  public global::MountPointType mountPointType = global::MountPointType.ByPointType;
  public SharedPString PointName;
  public TPSData.PointType PointType;
  public SharedPFloat HeightOffset;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.HeightOffset?.SafeSetReferenceID(uid);
    this.PointName?.SafeSetReferenceID(uid);
  }

  public Vector3 GetPos1()
  {
    BeObject beObject = this._caster?.beObject;
    if ((Object) beObject == (Object) null || (Object) beObject.gameObject == (Object) null)
      beObject = this._owner?.beObject;
    if ((bool) (Object) beObject)
      return this.mountPointType == global::MountPointType.ByPointName ? beObject.GetPointPosByName(this.PointName.Value) : beObject.GetPointPos(this.PointType);
    LogManager.LogError("@Id: {excelID} [创建实体组]->[获取起点位置]->[获取创造者投射地面的坐标] => m_CasterObj = Null && selfObject = Null");
    return Vector3.zero;
  }

  public override IEntityGetStartPos Copy()
  {
    EntityGetOriginOnGroundPosBase originOnGroundPosBase = ReferencePool.Acquire<EntityGetOriginOnGroundPosBase>();
    originOnGroundPosBase.PointType = this.PointType;
    originOnGroundPosBase.mountPointType = this.mountPointType;
    originOnGroundPosBase.PointName = this.PointName?.Copy();
    return (IEntityGetStartPos) originOnGroundPosBase;
  }

  public override Vector3 GetPos()
  {
    Vector3 pos1 = this.GetPos1();
    Debug.DrawLine(pos1, pos1 + Vector3.down * 200f, Color.red, 2f, false);
    RaycastHit hitInfo;
    if (!Physics.Linecast(pos1, pos1 + Vector3.down * 200f, out hitInfo, 1 << LayerManager.MovingPlatform))
      return pos1;
    Vector3 point = hitInfo.point;
    Vector3 up = Vector3.up;
    SharedPFloat heightOffset = this.HeightOffset;
    double num = heightOffset != null ? (double) heightOffset.Value : 1.0;
    Vector3 vector3 = up * (float) num;
    return point + vector3;
  }

  public override void Clear()
  {
    SharedPFloat heightOffset = this.HeightOffset;
    if (heightOffset != null)
      ((IReference) heightOffset).Release();
    SharedPString pointName = this.PointName;
    if (pointName == null)
      return;
    ((IReference) pointName).Release();
  }
}
