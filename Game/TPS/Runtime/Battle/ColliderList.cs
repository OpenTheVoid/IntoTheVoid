// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ColliderList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ColliderList : 
  IColliderOrColliders,
  IReference,
  IDynamicReference,
  IDynamicCopy<IColliderOrColliders>
{
  public SharedPGameObjectList colliders;

  public void Clear()
  {
    SharedPGameObjectList colliders = this.colliders;
    if (colliders == null)
      return;
    ((IReference) colliders).Release();
  }

  public void SafeSetReferenceID(int uid) => this.colliders?.SafeSetReferenceID(uid);

  public IColliderOrColliders Copy()
  {
    ColliderList colliderList = ReferencePool.Acquire<ColliderList>();
    colliderList.colliders = this.colliders?.Copy();
    return (IColliderOrColliders) colliderList;
  }

  public List<GameObject> GetAllCollider()
  {
    SharedPGameObjectList colliders = this.colliders;
    if (colliders == null)
      return (List<GameObject>) null;
    List<GameObject> source = colliders.Value;
    return source == null ? (List<GameObject>) null : source.ToList<GameObject>();
  }
}
