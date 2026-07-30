// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.DistanceFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[Serializable]
public class DistanceFilter : IPriorityFilter
{
  public BeObject GetSelectCharacter(BeAIObject ownerObj, Collider[] hitColliders, int count)
  {
    if (!(bool) (UnityEngine.Object) ownerObj)
      return (BeObject) null;
    if (LinqExtensions.IsNullOrEmpty<Collider>((IList<Collider>) hitColliders) || count <= 0)
      return (BeObject) null;
    float num = float.MaxValue;
    BeObject selectCharacter = (BeObject) null;
    Vector3 position = ownerObj.transform.position;
    for (int index = 0; index < count; ++index)
    {
      Collider hitCollider = hitColliders[index];
      if ((bool) (UnityEngine.Object) hitCollider)
      {
        float sqrMagnitude = (hitCollider.transform.position - position).sqrMagnitude;
        if ((double) sqrMagnitude < (double) num)
        {
          BeObject beObject = hitCollider.gameObject.TryGetBeObject();
          if ((bool) (UnityEngine.Object) beObject && beObject.beUnit != null && !beObject.beUnit.Invalid() && Singleton<ThreatManager>.instance.CanBeThreatTarget(beObject.beUnit))
          {
            num = sqrMagnitude;
            selectCharacter = beObject;
          }
        }
      }
    }
    return selectCharacter;
  }
}
