// Decompiled with JetBrains decompiler
// Type: SkillDetectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class SkillDetectionComponent : SkillComponentBase
{
  public CollisionType collisionType;
  public SharedPInt maxCollisionCount;
  public MyLayerMask m_ImpactLayers;
  public SharedPGameObjectList R_List_Collider;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (SkillDetectionComponent));
  private HashSet<Collider> colliderHashSet;

  public override void OnAwake(int uid)
  {
    this.collisionType.SafeSetReferenceID(uid);
    this.maxCollisionCount?.SafeSetReferenceID(uid);
    this.R_List_Collider?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    return (IComponent) new SkillDetectionComponent()
    {
      collisionType = this.collisionType.Copy(),
      maxCollisionCount = this.maxCollisionCount?.Copy(),
      m_ImpactLayers = this.m_ImpactLayers,
      R_List_Collider = this.R_List_Collider?.Copy()
    };
  }

  public override void Clear()
  {
    this.collisionType.Release();
    SharedPInt maxCollisionCount = this.maxCollisionCount;
    if (maxCollisionCount != null)
      ((IReference) maxCollisionCount).Release();
    SharedPGameObjectList rListCollider = this.R_List_Collider;
    if (rListCollider == null)
      return;
    ((IReference) rListCollider).Release();
  }

  public override bool OnEnter()
  {
    using (SkillDetectionComponent.s_PreparePerfMarker.Auto())
    {
      this.R_List_Collider?.SetValue((List<GameObject>) null);
      if (this.colliderHashSet == null)
        this.colliderHashSet = IHashSetPool<Collider>.Get();
      SharedPInt maxCollisionCount = this.maxCollisionCount;
      if (Utility.SmartOverlapCast(this.collisionType, this.m_CasterObj.gameObject, (LayerMask) (int) this.m_ImpactLayers, this.colliderHashSet, Mathf.Min(maxCollisionCount != null ? maxCollisionCount.Value : 0, 200)))
        this.R_List_Collider?.SetValue(this.colliderHashSet.Where<Collider>((Func<Collider, bool>) (collider => (UnityEngine.Object) collider != (UnityEngine.Object) null)).Select<Collider, GameObject>((Func<Collider, GameObject>) (collider => collider.gameObject)).ToList<GameObject>());
      IHashSetPool<Collider>.Release(this.colliderHashSet);
      this.colliderHashSet = (HashSet<Collider>) null;
    }
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if (this.colliderHashSet != null)
    {
      IHashSetPool<Collider>.Release(this.colliderHashSet);
      this.colliderHashSet = (HashSet<Collider>) null;
    }
    return base.OnExit();
  }
}
