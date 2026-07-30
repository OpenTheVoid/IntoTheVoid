// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondColliderLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondColliderLayer : 
  IColliderCondBase,
  IReference,
  IDynamicReference,
  IDynamicCopy<IColliderCondBase>
{
  public LayerMask layer = (LayerMask) LayerManager.Enemy;

  public void Clear()
  {
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IColliderCondBase Copy()
  {
    CondColliderLayer condColliderLayer = ReferencePool.Acquire<CondColliderLayer>();
    condColliderLayer.layer = this.layer;
    return (IColliderCondBase) condColliderLayer;
  }

  public bool OnCondition(List<GameObject> colliders)
  {
    foreach (GameObject collider in colliders)
    {
      if (!((Object) collider == (Object) null) && LayerMaskExtensions.Contains(this.layer, collider.layer))
        return true;
    }
    return false;
  }
}
