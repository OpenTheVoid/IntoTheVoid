// Decompiled with JetBrains decompiler
// Type: DynamicTarger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DynamicTarger : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public MountPointType mountPointType;
  public SharedPString pointName;
  public TPSData.PointType pointType;
  public SharedPBeUnit dynamicTarget;
  public SharedPVector3 offsetPos;

  public void SafeSetReferenceID(int uid)
  {
    this.dynamicTarget?.SafeSetReferenceID(uid);
    this.pointName?.SafeSetReferenceID(uid);
    this.offsetPos?.SafeSetReferenceID(uid);
  }

  public IEffectStartPos Copy()
  {
    DynamicTarger dynamicTarger = ReferencePool.Acquire<DynamicTarger>();
    dynamicTarger.dynamicTarget = this.dynamicTarget?.Copy();
    dynamicTarger.pointType = this.pointType;
    dynamicTarger.mountPointType = this.mountPointType;
    dynamicTarger.pointName = this.pointName?.Copy();
    dynamicTarger.offsetPos = this.offsetPos?.Copy();
    return (IEffectStartPos) dynamicTarger;
  }

  public void Clear()
  {
    SharedPBeUnit dynamicTarget = this.dynamicTarget;
    if (dynamicTarget != null)
      ((IReference) dynamicTarget).Release();
    SharedPString pointName = this.pointName;
    if (pointName != null)
      ((IReference) pointName).Release();
    SharedPVector3 offsetPos = this.offsetPos;
    if (offsetPos == null)
      return;
    ((IReference) offsetPos).Release();
  }

  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    if (this.dynamicTarget == null)
    {
      LogManager.LogError($"{componentData.OwnerExcelID}获取特效动态目标位置时，动态目标配置为null");
      return Vector3.zero;
    }
    BeUnit beUnit = this.dynamicTarget.GetValue(componentData.UID);
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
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
    if (this.dynamicTarget == null)
    {
      LogManager.LogError($"{componentData.OwnerExcelID} 获取特效动态目标位置时，动态目标配置为null。");
      return (GameObject) null;
    }
    BeUnit beUnit = this.dynamicTarget.GetValue(componentData.UID);
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
      return (GameObject) null;
    return this.mountPointType == MountPointType.ByPointName ? beUnit.beObject.GetPointObjByName(this.pointName.GetValue(componentData.UID)) : beUnit.beObject.GetPointGameObject(this.pointType);
  }

  public BeUnit GetFollowUnit(ComponentData componentData)
  {
    if (this.dynamicTarget == null)
    {
      LogManager.LogError($"{componentData.OwnerExcelID} 获取特效动态目标位置时，动态目标配置为null");
      return (BeUnit) null;
    }
    BeUnit beUnit = this.dynamicTarget.GetValue(componentData.UID);
    return (beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0 ? (BeUnit) null : beUnit;
  }

  public Vector3 GetFollowScale(ComponentData componentData)
  {
    return IEffectStartPos.MultPointScale(this.dynamicTarget?.GetValue(componentData.UID) ?? (BeUnit) null, this.pointType);
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return (this.dynamicTarget?.GetValue(componentData.UID)?.Invalid() ?? true) == false;
  }
}
