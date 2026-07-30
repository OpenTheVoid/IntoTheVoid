// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetOriginPointDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetOriginPointDirection : EntityGetStartRotFunc
{
  public EntityGetOriginPointDirection.Space space;
  public EntityGetOriginPointDirection.MountPointType mountPointType;
  public SharedPString PointName;
  public PointType Point;

  public override IEntityGetStartRotation Copy()
  {
    EntityGetOriginPointDirection originPointDirection = ReferencePool.Acquire<EntityGetOriginPointDirection>();
    originPointDirection.space = this.space;
    originPointDirection.Point = this.Point;
    originPointDirection.mountPointType = this.mountPointType;
    originPointDirection.PointName = this.PointName?.Copy();
    return (IEntityGetStartRotation) originPointDirection;
  }

  public override void Clear()
  {
    SharedPString pointName = this.PointName;
    if (pointName == null)
      return;
    ((IReference) pointName).Release();
  }

  public override Quaternion GetRot()
  {
    BeObject beObject = this._caster?.beObject;
    if ((Object) beObject != (Object) null && (Object) beObject.gameObject != (Object) null)
    {
      GameObject pointObj = this.GetPointOBJ();
      if ((Object) pointObj != (Object) null)
      {
        if (this.space == EntityGetOriginPointDirection.Space.Local)
          return Quaternion.Euler(pointObj.transform.eulerAngles);
        if (this.space == EntityGetOriginPointDirection.Space.World)
          return Quaternion.Euler(pointObj.transform.localEulerAngles);
      }
    }
    return Quaternion.identity;
  }

  private GameObject GetPointOBJ()
  {
    BeObject beObject1 = this._owner?.beObject;
    if ((Object) beObject1 != (Object) null && (Object) beObject1.gameObject != (Object) null)
      return beObject1.GetPointGameObject(this.Point);
    BeObject beObject2 = this._caster?.beObject;
    return (Object) beObject2 != (Object) null && (Object) beObject2.gameObject != (Object) null ? beObject2.GetPointGameObject(this.Point) : (GameObject) null;
  }

  public enum Space : byte
  {
    World,
    Local,
  }

  public enum MountPointType : byte
  {
    ByPointType,
    ByPointName,
  }
}
