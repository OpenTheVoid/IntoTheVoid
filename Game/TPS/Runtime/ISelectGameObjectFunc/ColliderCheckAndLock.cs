// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.ColliderCheckAndLock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public class ColliderCheckAndLock : 
  ITargetObject,
  IDynamicParams<ITargetObject>,
  IDynamicReference,
  IDynamicCopy<ITargetObject>,
  IReference,
  IDynamicEditorInit
{
  public CollisionType collisionType;
  public MyLayerMask m_ImpactLayers;
  public SharedPInt CheckCount;
  private GameObject target;
  private HashSet<Collider> colliderHashSet;

  public void SafeSetReferenceID(int uid)
  {
    this.collisionType.SafeSetReferenceID(uid);
    this.CheckCount?.SafeSetReferenceID(uid);
  }

  public ITargetObject Copy()
  {
    ColliderCheckAndLock colliderCheckAndLock = ReferencePool.Acquire<ColliderCheckAndLock>();
    colliderCheckAndLock.collisionType = this.collisionType.Copy();
    colliderCheckAndLock.m_ImpactLayers = this.m_ImpactLayers;
    colliderCheckAndLock.CheckCount = this.CheckCount?.Copy();
    return (ITargetObject) colliderCheckAndLock;
  }

  public void Clear()
  {
    this.collisionType.Release();
    SharedPInt checkCount = this.CheckCount;
    if (checkCount != null)
      ((IReference) checkCount).Release();
    this.target = (GameObject) null;
    this.colliderHashSet?.Clear();
    this.colliderHashSet = (HashSet<Collider>) null;
  }

  public bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    if ((Object) this.target != (Object) null && this.target.TryGetBeUnit() != null && !this.target.TryGetBeUnit().IsDead)
    {
      targetPos = this.target.transform.position;
      return true;
    }
    SharedPInt checkCount = this.CheckCount;
    int initialSize = Mathf.Min(checkCount != null ? checkCount.GetValue() : 10, 200);
    if (this.colliderHashSet == null)
      this.colliderHashSet = IHashSetPool<Collider>.Get();
    bool targetPosition = false;
    if (Utility.SmartOverlapCast(this.collisionType, entityUnit.beObject.gameObject, (LayerMask) (int) this.m_ImpactLayers, this.colliderHashSet, initialSize))
    {
      float num1 = float.MaxValue;
      foreach (Collider colliderHash in this.colliderHashSet)
      {
        if (!((Object) colliderHash == (Object) null) && !((Object) colliderHash.gameObject == (Object) null))
        {
          float num2 = Vector3.Magnitude(colliderHash.transform.position - entityUnit.beObject.transform.position);
          if ((double) num1 > (double) num2)
          {
            num1 = num2;
            targetPos = colliderHash.transform.position;
            this.target = colliderHash.gameObject;
            targetPosition = true;
          }
        }
      }
    }
    return targetPosition;
  }

  public void EditorInit()
  {
  }
}
