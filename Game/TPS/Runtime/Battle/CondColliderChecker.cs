// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondColliderChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondColliderChecker : ConditionBase
{
  public IColliderOrColliders Colliders;
  public IColliderCondBase[] CondArray;

  public override void Clear()
  {
    base.Clear();
    IColliderOrColliders colliders = this.Colliders;
    if (colliders != null)
      ((IReference) colliders).Release();
    IColliderCondBase[] condArray = this.CondArray;
    if (condArray == null)
      return;
    condArray.Release();
  }

  public override IConditionComponent Copy()
  {
    CondColliderChecker condColliderChecker = ReferencePool.Acquire<CondColliderChecker>();
    condColliderChecker.Colliders = this.Colliders?.Copy();
    IColliderCondBase[] condArray = this.CondArray;
    condColliderChecker.CondArray = condArray != null ? condArray.Copy() : (IColliderCondBase[]) null;
    return (IConditionComponent) condColliderChecker;
  }

  public override bool OnCondition()
  {
    List<GameObject> allCollider = this.Colliders.GetAllCollider();
    if (allCollider == null)
      return false;
    if (this.CondArray == null)
      return true;
    bool flag = true;
    for (int index = 0; index < this.CondArray.Length; ++index)
    {
      IColliderCondBase cond = this.CondArray[index];
      if (cond != null)
        flag &= cond.OnCondition(allCollider);
    }
    return flag;
  }
}
