// Decompiled with JetBrains decompiler
// Type: DynamicGameobjGroup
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
public class DynamicGameobjGroup : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference,
  IDynamicGroup
{
  public SharedPGameObjectList DynamicObjectList;

  public void SafeSetReferenceID(int uid) => this.DynamicObjectList?.SafeSetReferenceID(uid);

  public IEffectStartPos Copy()
  {
    DynamicGameobjGroup dynamicGameobjGroup = ReferencePool.Acquire<DynamicGameobjGroup>();
    dynamicGameobjGroup.DynamicObjectList = this.DynamicObjectList?.Copy();
    return (IEffectStartPos) dynamicGameobjGroup;
  }

  public void Clear()
  {
    SharedPGameObjectList dynamicObjectList = this.DynamicObjectList;
    if (dynamicObjectList == null)
      return;
    ((IReference) dynamicObjectList).Release();
  }

  IEnumerable<Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3>> IDynamicGroup.EnumerateUnit(
    ComponentData data,
    Vector3 offsetPos,
    BeUnit unit,
    GameObject obj)
  {
    if (this.DynamicObjectList?.GetValue(data.UID) != null)
    {
      if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      {
        yield return IEffectStartPos.DefaultData;
      }
      else
      {
        if (!offsetPos.VIsZero())
        {
          Vector3 vector3 = obj.transform.TransformPoint(offsetPos);
          offsetPos = !data.reversePos ? obj.transform.position - vector3 : vector3 - obj.transform.position;
        }
        yield return IEffectStartPos.Result(obj.transform.position, obj, offsetPos, obj.TryGetBeUnit(), Vector3.one);
      }
    }
  }

  public IEnumerable<Tuple<BeUnit, GameObject>> ForeachEveryOne(int uid)
  {
    List<GameObject> gameObjectList = this.DynamicObjectList?.GetValue(uid);
    if (gameObjectList != null)
    {
      foreach (GameObject gameObject in gameObjectList)
        yield return new Tuple<BeUnit, GameObject>((BeUnit) null, gameObject);
    }
  }

  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    LogManager.LogError("目标组跟随要做特殊处理");
    return Vector3.zero;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    LogManager.LogError("目标组跟随要做特殊处理");
    return (GameObject) null;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return this.DynamicObjectList?.GetValue(componentData.UID) != null;
  }

  public BeUnit GetFollowUnit(ComponentData componentData)
  {
    LogManager.LogError("目标组跟随要做特殊处理");
    return (BeUnit) null;
  }

  public Vector3 GetFollowScale(ComponentData componentData)
  {
    LogManager.LogError("目标组跟随要做特殊处理");
    return Vector3.one;
  }
}
