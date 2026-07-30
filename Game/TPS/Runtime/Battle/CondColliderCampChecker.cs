// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondColliderCampChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondColliderCampChecker : 
  IColliderCondBase,
  IReference,
  IDynamicReference,
  IDynamicCopy<IColliderCondBase>
{
  public CampType CampType;

  public void Clear()
  {
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IColliderCondBase Copy()
  {
    CondColliderCampChecker colliderCampChecker = ReferencePool.Acquire<CondColliderCampChecker>();
    colliderCampChecker.CampType = this.CampType;
    return (IColliderCondBase) colliderCampChecker;
  }

  public bool OnCondition(List<GameObject> colliders)
  {
    foreach (GameObject collider in colliders)
    {
      if (!((Object) collider == (Object) null) && !((Object) collider.gameObject == (Object) null))
      {
        if (this.CampType == CampType.Null)
          return true;
        BeUnit beUnit = collider.TryGetBeUnit();
        if (beUnit != null)
        {
          if (beUnit is EntityUnit)
          {
            if (beUnit.OriginalCreator != null && beUnit.OriginalCreator.Camp == this.CampType)
              return true;
          }
          else if (beUnit.Camp == this.CampType)
            return true;
        }
      }
    }
    return false;
  }
}
