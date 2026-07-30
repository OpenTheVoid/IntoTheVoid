// Decompiled with JetBrains decompiler
// Type: TargetUnitPointRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TargetUnitPointRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public MountPointType mountPointType;
  public SharedPString pointName;
  public TPSData.PointType pointType;
  public SharedPVector3 offsetAngle;
  public SharedPBeUnit beUnit;

  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    BeUnit beUnit = this.beUnit?.GetValue(componentData.UID);
    if (beUnit == null || !(bool) (Object) beUnit.beObject)
      return Quaternion.identity;
    GameObject gameObject = this.mountPointType == MountPointType.ByPointName ? beUnit.beObject.GetPointObjByName(this.pointName.GetValue(componentData.UID))?.gameObject : beUnit.beObject.GetPointGameObject(this.pointType);
    if (!(bool) (Object) gameObject)
      return Quaternion.identity;
    if (this.offsetAngle == null)
      return gameObject.transform.rotation;
    Quaternion q = Quaternion.Euler(this.offsetAngle.GetValue(componentData.UID));
    return (gameObject.transform.localToWorldMatrix * Matrix4x4.Rotate(q)).rotation;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    BeUnit beUnit = this.beUnit?.GetValue(componentData.UID);
    return beUnit != null && (bool) (Object) beUnit.beObject;
  }

  public void SafeSetReferenceID(int uid)
  {
    this.pointName?.SafeSetReferenceID(uid);
    this.offsetAngle?.SafeSetReferenceID(uid);
    this.beUnit?.SafeSetReferenceID(uid);
  }

  public IEffectRotation Copy()
  {
    TargetUnitPointRotation unitPointRotation = ReferencePool.Acquire<TargetUnitPointRotation>();
    unitPointRotation.pointType = this.pointType;
    unitPointRotation.mountPointType = this.mountPointType;
    unitPointRotation.pointName = this.pointName?.Copy();
    unitPointRotation.offsetAngle = this.offsetAngle?.Copy();
    unitPointRotation.beUnit = this.beUnit?.Copy();
    return (IEffectRotation) unitPointRotation;
  }

  public void Clear()
  {
    SharedPString pointName = this.pointName;
    if (pointName != null)
      ((IReference) pointName).Release();
    SharedPVector3 offsetAngle = this.offsetAngle;
    if (offsetAngle != null)
      ((IReference) offsetAngle).Release();
    SharedPBeUnit beUnit = this.beUnit;
    if (beUnit == null)
      return;
    ((IReference) beUnit).Release();
  }
}
