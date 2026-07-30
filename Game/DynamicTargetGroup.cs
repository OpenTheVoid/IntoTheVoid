// Decompiled with JetBrains decompiler
// Type: DynamicTargetGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace;
using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DynamicTargetGroup : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference,
  IDynamicGroup
{
  public TPSData.PointType pointType;
  public SharedPBeUnitList dynamicTargets;

  public void SafeSetReferenceID(int uid) => this.dynamicTargets?.SafeSetReferenceID(uid);

  public IEffectStartPos Copy()
  {
    DynamicTargetGroup dynamicTargetGroup = ReferencePool.Acquire<DynamicTargetGroup>();
    dynamicTargetGroup.dynamicTargets = this.dynamicTargets?.Copy();
    dynamicTargetGroup.pointType = this.pointType;
    return (IEffectStartPos) dynamicTargetGroup;
  }

  public void Clear()
  {
    SharedPBeUnitList dynamicTargets = this.dynamicTargets;
    if (dynamicTargets == null)
      return;
    ((IReference) dynamicTargets).Release();
  }

  public IEnumerable<Tuple<BeUnit, GameObject>> ForeachEveryOne(int uid)
  {
    List<BeUnit> beUnitList = this.dynamicTargets?.GetValue(uid);
    if (beUnitList != null)
    {
      foreach (BeUnit beUnit in beUnitList)
        yield return new Tuple<BeUnit, GameObject>(beUnit, (GameObject) null);
    }
  }

  public IEnumerable<Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3>> EnumerateUnit(
    ComponentData data,
    Vector3 offsetPos,
    BeUnit unit,
    GameObject obj)
  {
    if (this.dynamicTargets?.GetValue(data.UID) != null)
    {
      if (unit == null || unit.Invalid() || (UnityEngine.Object) unit.beObject == (UnityEngine.Object) null)
      {
        yield return IEffectStartPos.DefaultData;
      }
      else
      {
        GameObject pointGameObject = unit.beObject.GetPointGameObject(this.pointType);
        if (!(bool) (UnityEngine.Object) pointGameObject)
        {
          yield return IEffectStartPos.DefaultData;
        }
        else
        {
          if (!offsetPos.VIsZero())
          {
            Vector3 vector3 = pointGameObject.transform.TransformPoint(offsetPos);
            offsetPos = !data.reversePos ? pointGameObject.transform.position - vector3 : vector3 - pointGameObject.transform.position;
          }
          Vector3 scale = IEffectStartPos.MultPointScale(unit, this.pointType);
          yield return IEffectStartPos.Result(pointGameObject.transform.position, pointGameObject, offsetPos, unit, scale);
        }
      }
    }
  }

  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos) => Vector3.zero;

  public GameObject GetFollowObj(ComponentData componentData) => (GameObject) null;

  public bool CheckIsValid(ComponentData componentData)
  {
    return this.dynamicTargets?.GetValue(componentData.UID) != null;
  }

  public BeUnit GetFollowUnit(ComponentData componentData) => (BeUnit) null;

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;
}
