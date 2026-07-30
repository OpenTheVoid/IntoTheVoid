// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.SingleCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class SingleCollider : 
  IColliderOrColliders,
  IReference,
  IDynamicReference,
  IDynamicCopy<IColliderOrColliders>
{
  public SharedPGameObject collider;

  public void Clear()
  {
    SharedPGameObject collider = this.collider;
    if (collider == null)
      return;
    ((IReference) collider).Release();
  }

  public void SafeSetReferenceID(int uid) => this.collider?.SafeSetReferenceID(uid);

  public IColliderOrColliders Copy()
  {
    SingleCollider singleCollider = ReferencePool.Acquire<SingleCollider>();
    singleCollider.collider = this.collider?.Copy();
    return (IColliderOrColliders) singleCollider;
  }

  public List<GameObject> GetAllCollider()
  {
    if (!((Object) this.collider?.Value != (Object) null))
      return (List<GameObject>) null;
    return new List<GameObject>() { this.collider.Value };
  }
}
