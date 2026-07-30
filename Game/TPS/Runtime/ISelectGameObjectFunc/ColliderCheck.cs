// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.ColliderCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public class ColliderCheck : 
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
  private HashSet<Collider> colliderHashSet;

  public void SafeSetReferenceID(int uid)
  {
    this.collisionType.SafeSetReferenceID(uid);
    this.CheckCount?.SafeSetReferenceID(uid);
  }

  public ITargetObject Copy()
  {
    ColliderCheck colliderCheck = ReferencePool.Acquire<ColliderCheck>();
    colliderCheck.collisionType = this.collisionType.Copy();
    colliderCheck.m_ImpactLayers = this.m_ImpactLayers;
    colliderCheck.CheckCount = this.CheckCount?.Copy();
    return (ITargetObject) colliderCheck;
  }

  public void Clear()
  {
    this.collisionType.Release();
    SharedPInt checkCount = this.CheckCount;
    if (checkCount != null)
      ((IReference) checkCount).Release();
    if (this.colliderHashSet == null)
      return;
    IHashSetPool<Collider>.Release(this.colliderHashSet);
    this.colliderHashSet = (HashSet<Collider>) null;
  }

  public bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    this.CheckCount?.GetValue();
    this.colliderHashSet = IHashSetPool<Collider>.Get();
    bool targetPosition = false;
    if (Utility.SmartOverlapCast(this.collisionType, entityUnit.beObject.gameObject, (LayerMask) (int) this.m_ImpactLayers, this.colliderHashSet))
    {
      float num1 = float.MaxValue;
      foreach (Collider colliderHash in this.colliderHashSet)
      {
        if (!((Object) colliderHash == (Object) null))
        {
          float num2 = Vector3.Magnitude(colliderHash.transform.position - entityUnit.beObject.transform.position);
          if ((double) num1 > (double) num2)
          {
            num1 = num2;
            targetPos = colliderHash.transform.position;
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
