// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.CharacterTargetFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[Serializable]
public class CharacterTargetFilter : IPriorityFilter
{
  public BeObject GetSelectCharacter(BeAIObject ownerObj, Collider[] hitColliders, int count)
  {
    if (LinqExtensions.IsNullOrEmpty<Collider>((IList<Collider>) hitColliders))
      return (BeObject) null;
    BeUnit attackTarget = Singleton<CharacterManager>.instance.Character?.beObject?.GetAttackTarget();
    if (attackTarget == null)
      return (BeObject) null;
    for (int index = 0; index < count; ++index)
    {
      Collider hitCollider = hitColliders[index];
      if ((bool) (UnityEngine.Object) hitCollider)
      {
        BeObject beObject = hitCollider.gameObject.TryGetBeObject();
        if ((bool) (UnityEngine.Object) beObject)
        {
          BeUnit beUnit = beObject.beUnit;
          if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) == 0 && attackTarget == beObject.beUnit)
            return beObject;
        }
      }
    }
    return (BeObject) null;
  }
}
