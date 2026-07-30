// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondColliderWeaknessChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondColliderWeaknessChecker : 
  IColliderCondBase,
  IReference,
  IDynamicReference,
  IDynamicCopy<IColliderCondBase>
{
  public SharedPGameObject R_Weakness;

  public void Clear()
  {
    SharedPGameObject rWeakness = this.R_Weakness;
    if (rWeakness == null)
      return;
    ((IReference) rWeakness).Release();
  }

  public void SafeSetReferenceID(int uid) => this.R_Weakness?.SafeSetReferenceID(uid);

  public IColliderCondBase Copy()
  {
    CondColliderWeaknessChecker colliderWeaknessChecker = ReferencePool.Acquire<CondColliderWeaknessChecker>();
    colliderWeaknessChecker.R_Weakness = this.R_Weakness?.Copy();
    return (IColliderCondBase) colliderWeaknessChecker;
  }

  public bool OnCondition(List<GameObject> colliders)
  {
    foreach (GameObject collider in colliders)
    {
      if (!((Object) collider == (Object) null) && !((Object) collider.gameObject == (Object) null))
      {
        HurtBox component = collider.GetComponent<HurtBox>();
        if (!((Object) component == (Object) null) && component.AttachPointUnit != null)
        {
          this.R_Weakness?.SetValue(collider);
          return true;
        }
      }
    }
    return false;
  }
}
