// Decompiled with JetBrains decompiler
// Type: DetectionTargetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class DetectionTargetComponent : EntityComponentBase
{
  public CollisionType collisionType;
  public SharedPFloat maxCollisionCount;
  public MyLayerMask m_ImpactLayers;
  public SharedPBool m_IsBlockDamage;
  public MyLayerMask m_BlockLayers;
  public SharedPBeUnitList R_BeUnitList;
  public SharedPGameObjectList R_BeGameObjectList;
  public BeUnitCampRelation Camp;
  private HashSet<BeUnit> beUnitHashSet;
  private HashSet<GameObject> beGameObjectHashSet;
  private HashSet<Collider> colliderHashSet;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (DetectionTargetComponent));

  public override void EditorInit()
  {
    this.collisionType = new CollisionType();
    this.collisionType.EditorInit();
    this.maxCollisionCount = SharedPFloat.Acquire();
    this.maxCollisionCount.Value = 100f;
    this.m_IsBlockDamage = SharedPBool.Acquire();
    this.R_BeUnitList = SharedPBeUnitList.Acquire();
    this.R_BeGameObjectList = SharedPGameObjectList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.collisionType.SafeSetReferenceID(uid);
    this.maxCollisionCount?.SafeSetReferenceID(uid);
    this.m_IsBlockDamage?.SafeSetReferenceID(uid);
    this.R_BeUnitList?.SafeSetReferenceID(uid);
    this.R_BeGameObjectList?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DetectionTargetComponent detectionTargetComponent = ReferencePool.Acquire<DetectionTargetComponent>();
    detectionTargetComponent.collisionType = this.collisionType.Copy();
    detectionTargetComponent.maxCollisionCount = this.maxCollisionCount?.Copy();
    detectionTargetComponent.m_ImpactLayers = this.m_ImpactLayers;
    detectionTargetComponent.m_IsBlockDamage = this.m_IsBlockDamage?.Copy();
    detectionTargetComponent.m_BlockLayers = this.m_BlockLayers;
    detectionTargetComponent.R_BeUnitList = this.R_BeUnitList?.Copy();
    detectionTargetComponent.R_BeGameObjectList = this.R_BeGameObjectList?.Copy();
    detectionTargetComponent.Camp = this.Camp;
    return (IComponent) detectionTargetComponent;
  }

  public override void Clear()
  {
    this.collisionType.Release();
    SharedPFloat maxCollisionCount = this.maxCollisionCount;
    if (maxCollisionCount != null)
      ((IReference) maxCollisionCount).Release();
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if (isBlockDamage != null)
      ((IReference) isBlockDamage).Release();
    SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
    if (rBeUnitList != null)
      ((IReference) rBeUnitList).Release();
    SharedPGameObjectList beGameObjectList = this.R_BeGameObjectList;
    if (beGameObjectList == null)
      return;
    ((IReference) beGameObjectList).Release();
  }

  public override bool OnEnter()
  {
    using (DetectionTargetComponent.s_PreparePerfMarker.Auto())
    {
      this.R_BeUnitList?.SetValue((List<BeUnit>) null);
      this.R_BeGameObjectList?.SetValue((List<GameObject>) null);
      this.colliderHashSet = IHashSetPool<Collider>.Get();
      if (this.m_Entity == null)
        return false;
      int initialSize = Mathf.Max(100, (int) this.maxCollisionCount.Value);
      int num = this.m_Entity.OriginalCreator.GetLayerMask(this.Camp);
      if (num == 0)
        num = (int) this.m_ImpactLayers;
      GameObject mEntityGo = this.m_EntityGO;
      if (this.collisionType.type == ColliderType.BoxCollider && (this.collisionType.sizeX == null || this.collisionType.sizeY == null || this.collisionType.sizeZ == null))
        return false;
      if (Utility.SmartOverlapCast(this.collisionType, mEntityGo, (LayerMask) num, this.colliderHashSet, initialSize))
      {
        this.beUnitHashSet = IHashSetPool<BeUnit>.Get();
        this.beGameObjectHashSet = IHashSetPool<GameObject>.Get();
        this.CheckBlock(this.colliderHashSet);
        foreach (Collider colliderHash in this.colliderHashSet)
        {
          if (!((Object) colliderHash == (Object) null))
          {
            BeUnit beUnitByCollider = colliderHash.TryGetBeUnitByCollider();
            if (beUnitByCollider != null)
            {
              BeUnit originalCreator = this.m_Entity.OriginalCreator;
              BeUnit other = beUnitByCollider;
              if (this.Camp == BeUnitCampRelation.None || BeUnitCampUtility.CheckCampRelation(originalCreator, other, this.Camp))
              {
                if (this.beUnitHashSet.Count < initialSize)
                {
                  this.beUnitHashSet.Add(beUnitByCollider);
                  this.beGameObjectHashSet.Add(colliderHash.gameObject);
                }
                else
                  break;
              }
            }
          }
        }
        this.R_BeUnitList?.SetValue(this.beUnitHashSet.ToList<BeUnit>());
        this.R_BeGameObjectList?.SetValue(this.beGameObjectHashSet.ToList<GameObject>());
        if (this.beUnitHashSet != null)
        {
          IHashSetPool<BeUnit>.Release(this.beUnitHashSet);
          this.beUnitHashSet = (HashSet<BeUnit>) null;
        }
        if (this.beGameObjectHashSet != null)
        {
          IHashSetPool<GameObject>.Release(this.beGameObjectHashSet);
          this.beGameObjectHashSet = (HashSet<GameObject>) null;
        }
      }
    }
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if (this.beUnitHashSet != null)
    {
      IHashSetPool<BeUnit>.Release(this.beUnitHashSet);
      this.beUnitHashSet = (HashSet<BeUnit>) null;
    }
    if (this.beGameObjectHashSet != null)
    {
      IHashSetPool<GameObject>.Release(this.beGameObjectHashSet);
      this.beGameObjectHashSet = (HashSet<GameObject>) null;
    }
    if (this.colliderHashSet != null)
    {
      IHashSetPool<Collider>.Release(this.colliderHashSet);
      this.colliderHashSet = (HashSet<Collider>) null;
    }
    return base.OnExit();
  }

  private void CheckBlock(HashSet<Collider> colliders)
  {
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if ((isBlockDamage != null ? (isBlockDamage.GetValue() ? 1 : 0) : 0) == 0)
      return;
    SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
    Utility.CheckBlock(dynamicWorldCenter != null ? dynamicWorldCenter.Value : this.m_EntityGO.transform.position, colliders, (int) this.m_BlockLayers);
  }
}
