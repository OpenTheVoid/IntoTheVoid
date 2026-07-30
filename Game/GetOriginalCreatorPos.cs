// Decompiled with JetBrains decompiler
// Type: GetOriginalCreatorPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetOriginalCreatorPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public MountPointType mountPointType = MountPointType.ByPointType;
  public SharedPString pointName;
  public TPSData.PointType pointType = TPSData.PointType.chest;

  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    BeUnit beUnit = componentData.Type != ComponentType.Buff ? componentData.Caster : componentData.Owner;
    if (beUnit == null || !(bool) (Object) beUnit.beObject)
      return Vector3.zero;
    GameObject gameObject = this.mountPointType != MountPointType.ByPointName ? beUnit.beObject.GetPointGameObject(this.pointType) : beUnit.beObject.GetPointObjByName(this.pointName.GetValue(componentData.UID));
    if (!offsetPos.VIsZero())
    {
      Vector3 vector3 = gameObject.transform.TransformPoint(offsetPos);
      offsetPos = !componentData.reversePos ? gameObject.transform.position - vector3 : vector3 - gameObject.transform.position;
    }
    return gameObject.transform.position;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    BeUnit beUnit = componentData.Type != ComponentType.Buff ? componentData.Caster : componentData.Owner;
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
      return (GameObject) null;
    return this.mountPointType == MountPointType.ByPointName ? beUnit.beObject.GetPointObjByName(this.pointName.GetValue(componentData.UID)) : beUnit.beObject.GetPointGameObject(this.pointType);
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    BeUnit beUnit = componentData.Type != ComponentType.Buff ? componentData.Caster : componentData.Owner;
    return beUnit != null && (bool) (Object) beUnit.beObject;
  }

  public BeUnit GetFollowUnit(ComponentData componentData)
  {
    return componentData.Type == ComponentType.Buff ? componentData.Owner : componentData.Caster;
  }

  public Vector3 GetFollowScale(ComponentData componentData)
  {
    return IEffectStartPos.MultPointScale(componentData.Type != ComponentType.Buff ? componentData.Caster : componentData.Owner, this.pointType);
  }

  public void SafeSetReferenceID(int uid) => this.pointName?.SafeSetReferenceID(uid);

  public IEffectStartPos Copy()
  {
    GetOriginalCreatorPos originalCreatorPos = ReferencePool.Acquire<GetOriginalCreatorPos>();
    originalCreatorPos.pointType = this.pointType;
    originalCreatorPos.pointName = this.pointName?.Copy();
    originalCreatorPos.mountPointType = this.mountPointType;
    return (IEffectStartPos) originalCreatorPos;
  }

  public void Clear()
  {
    SharedPString pointName = this.pointName;
    if (pointName == null)
      return;
    ((IReference) pointName).Release();
  }
}
