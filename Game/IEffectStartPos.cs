// Decompiled with JetBrains decompiler
// Type: IEffectStartPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public interface IEffectStartPos : IDynamicReference, IDynamicCopy<IEffectStartPos>, IReference
{
  static Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3> DefaultData = new Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3>(Vector3.zero, (GameObject) null, Vector3.zero, (BeUnit) null, Vector3.zero);

  Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos);

  GameObject GetFollowObj(ComponentData componentData);

  bool CheckIsValid(ComponentData componentData);

  BeUnit GetFollowUnit(ComponentData componentData);

  Vector3 GetFollowScale(ComponentData componentData);

  static Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3> Result(
    Vector3 pos,
    GameObject gameObject,
    Vector3 offset,
    BeUnit followBeUnit,
    Vector3 scale)
  {
    return new Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3>(pos, gameObject, offset, followBeUnit, scale);
  }

  static Vector3 MultPointScale(BeUnit beUnit, TPSData.PointType pointType)
  {
    if (beUnit == null || (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null || pointType != TPSData.PointType.ArtFixChest1 && pointType != TPSData.PointType.ArtFixChest2 && pointType != TPSData.PointType.ArtFixChest3 && pointType != TPSData.PointType.ArtFixChest4 && pointType != TPSData.PointType.chest && pointType != TPSData.PointType.Null && pointType != TPSData.PointType.attack2)
      return Vector3.one;
    if (beUnit.beObject is EnemyObject beObject1)
    {
      Vector3 one;
      if ((UnityEngine.Object) beObject1 != (UnityEngine.Object) null && beObject1.objectAsset is EnemyAsset objectAsset && objectAsset.PointerTypeEffectScale != null && objectAsset.PointerTypeEffectScale.TryGetValue(pointType, out one))
        return one.Mult(beUnit.beObject.transform.localScale);
    }
    else
    {
      Vector3 one;
      if (beUnit.beObject is AlliedObject beObject && (UnityEngine.Object) beObject != (UnityEngine.Object) null && beObject.objectAsset is AlliedAsset objectAsset && objectAsset.PointerTypeEffectScale != null && objectAsset.PointerTypeEffectScale.TryGetValue(pointType, out one))
        return one.Mult(beUnit.beObject.transform.localScale);
    }
    return Vector3.one;
  }

  static Vector3 GetPointScale(BeUnit beUnit, TPSData.PointType pointType)
  {
    if (beUnit == null || (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null || pointType != TPSData.PointType.ArtFixChest1 && pointType != TPSData.PointType.ArtFixChest2 && pointType != TPSData.PointType.ArtFixChest3 && pointType != TPSData.PointType.ArtFixChest4 && pointType != TPSData.PointType.chest && pointType != TPSData.PointType.Null && pointType != TPSData.PointType.attack2)
      return Vector3.one;
    if (beUnit.beObject is EnemyObject beObject1)
    {
      Vector3 pointScale;
      if ((UnityEngine.Object) beObject1 != (UnityEngine.Object) null && beObject1.objectAsset is EnemyAsset objectAsset && objectAsset.PointerTypeEffectScale != null && objectAsset.PointerTypeEffectScale.TryGetValue(pointType, out pointScale))
        return pointScale;
    }
    else
    {
      Vector3 pointScale;
      if (beUnit.beObject is AlliedObject beObject && (UnityEngine.Object) beObject != (UnityEngine.Object) null && beObject.objectAsset is AlliedAsset objectAsset && objectAsset.PointerTypeEffectScale != null && objectAsset.PointerTypeEffectScale.TryGetValue(pointType, out pointScale))
        return pointScale;
    }
    return Vector3.one;
  }
}
