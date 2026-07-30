// Decompiled with JetBrains decompiler
// Type: CasterPointTypeRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CasterPointTypeRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public MountPointType mountPointType;
  public SharedPString pointName;
  public TPSData.PointType pointType;
  public SharedPVector3 offsetAngle;

  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    if (componentData.Caster == null || componentData.Caster.Invalid())
      return Quaternion.identity;
    GameObject gameObject = this.mountPointType == MountPointType.ByPointName ? componentData.Caster.beObject.GetPointObjByName(this.pointName.GetValue(componentData.UID))?.gameObject : componentData.Caster.beObject.GetPointGameObject(this.pointType);
    if (!(bool) (Object) gameObject)
      return Quaternion.identity;
    if (this.offsetAngle == null)
      return gameObject.transform.rotation;
    Quaternion q = Quaternion.Euler(this.offsetAngle.GetValue(componentData.UID));
    return (gameObject.transform.localToWorldMatrix * Matrix4x4.Rotate(q)).rotation;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return componentData.Caster != null && !componentData.Caster.Invalid();
  }

  public void SafeSetReferenceID(int uid)
  {
    this.pointName?.SafeSetReferenceID(uid);
    this.offsetAngle?.SafeSetReferenceID(uid);
  }

  public IEffectRotation Copy()
  {
    CasterPointTypeRotation pointTypeRotation = ReferencePool.Acquire<CasterPointTypeRotation>();
    pointTypeRotation.pointType = this.pointType;
    pointTypeRotation.mountPointType = this.mountPointType;
    pointTypeRotation.pointName = this.pointName?.Copy();
    pointTypeRotation.offsetAngle = this.offsetAngle?.Copy();
    return (IEffectRotation) pointTypeRotation;
  }

  public void Clear()
  {
    SharedPString pointName = this.pointName;
    if (pointName != null)
      ((IReference) pointName).Release();
    SharedPVector3 offsetAngle = this.offsetAngle;
    if (offsetAngle == null)
      return;
    ((IReference) offsetAngle).Release();
  }
}
