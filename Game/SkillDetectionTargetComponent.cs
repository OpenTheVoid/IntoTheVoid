// Decompiled with JetBrains decompiler
// Type: SkillDetectionTargetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class SkillDetectionTargetComponent : SkillComponentBase
{
  public CollisionType collisionType;
  public SharedPFloat maxCollisionCount;
  public MyLayerMask m_ImpactLayers;
  public QueryTriggerInteraction m_QueryTriggerInteraction = QueryTriggerInteraction.Ignore;
  public SharedPBool m_IsBlockDamage;
  public MyLayerMask m_BlockLayers;
  public SharedPBool m_IsBlockStartPosSelf;
  public IGiveUtilFilter[] m_UnitFilter;
  public SharedPBeUnitList R_BeUnitList;
  public SharedPGameObjectList R_GameobjectList;
  public CampType teamCom;
  public BeUnitCampRelation Camp;
  private HashSet<BeUnit> beUnitHashSet;
  private HashSet<GameObject> beGameObjectHashSet;
  private HashSet<Collider> colliderHashSet;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (SkillDetectionTargetComponent));

  public override void EditorInit()
  {
    this.collisionType = new CollisionType();
    this.collisionType.EditorInit();
    this.maxCollisionCount = SharedPFloat.Acquire();
    this.m_IsBlockDamage = SharedPBool.Acquire();
    this.R_BeUnitList = SharedPBeUnitList.Acquire();
    this.R_GameobjectList = SharedPGameObjectList.Acquire();
    this.m_IsBlockStartPosSelf = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.collisionType.SafeSetReferenceID(uid);
    this.maxCollisionCount?.SafeSetReferenceID(uid);
    this.m_IsBlockDamage?.SafeSetReferenceID(uid);
    IGiveUtilFilter[] unitFilter = this.m_UnitFilter;
    if (unitFilter != null)
      unitFilter.SafeSetReferenceID(uid);
    this.R_BeUnitList?.SafeSetReferenceID(uid);
    this.R_GameobjectList?.SafeSetReferenceID(uid);
    this.m_IsBlockStartPosSelf?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SkillDetectionTargetComponent detectionTargetComponent = ReferencePool.Acquire<SkillDetectionTargetComponent>();
    detectionTargetComponent.collisionType = this.collisionType.Copy();
    detectionTargetComponent.maxCollisionCount = this.maxCollisionCount?.Copy();
    detectionTargetComponent.m_ImpactLayers = this.m_ImpactLayers;
    detectionTargetComponent.m_QueryTriggerInteraction = this.m_QueryTriggerInteraction;
    detectionTargetComponent.m_IsBlockDamage = this.m_IsBlockDamage?.Copy();
    detectionTargetComponent.m_BlockLayers = this.m_BlockLayers;
    IGiveUtilFilter[] unitFilter = this.m_UnitFilter;
    detectionTargetComponent.m_UnitFilter = unitFilter != null ? unitFilter.Copy() : (IGiveUtilFilter[]) null;
    detectionTargetComponent.R_BeUnitList = this.R_BeUnitList?.Copy();
    detectionTargetComponent.R_GameobjectList = this.R_GameobjectList?.Copy();
    detectionTargetComponent.m_IsBlockStartPosSelf = this.m_IsBlockStartPosSelf?.Copy();
    detectionTargetComponent.teamCom = this.teamCom;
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
    IGiveUtilFilter[] unitFilter = this.m_UnitFilter;
    if (unitFilter != null)
      unitFilter.Release();
    SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
    if (rBeUnitList != null)
      ((IReference) rBeUnitList).Release();
    SharedPGameObjectList rGameobjectList = this.R_GameobjectList;
    if (rGameobjectList != null)
      ((IReference) rGameobjectList).Release();
    SharedPBool blockStartPosSelf = this.m_IsBlockStartPosSelf;
    if (blockStartPosSelf == null)
      return;
    ((IReference) blockStartPosSelf).Release();
  }

  public override bool OnEnter()
  {
    using (SkillDetectionTargetComponent.s_PreparePerfMarker.Auto())
    {
      if (!this.Invoke())
        return false;
    }
    return base.OnEnter();
  }

  private bool Invoke()
  {
    this.R_BeUnitList?.SetValue((List<BeUnit>) null);
    this.R_GameobjectList?.SetValue((List<GameObject>) null);
    this.colliderHashSet = IHashSetPool<Collider>.Get();
    int initialSize = Mathf.Min(200, (int) this.maxCollisionCount.Value);
    int num = this.m_Caster.GetLayerMask(this.Camp);
    if (num == 0)
      num = (int) this.m_ImpactLayers;
    int triggerInteraction = (int) this.m_QueryTriggerInteraction;
    if (this.collisionType.type == ColliderType.BoxCollider && (this.collisionType.sizeX == null || this.collisionType.sizeY == null || this.collisionType.sizeZ == null))
      return false;
    if (Utility.SmartOverlapCast(this.collisionType, this.m_CasterObj.gameObject, (LayerMask) num, this.colliderHashSet, initialSize))
    {
      if (this.beUnitHashSet == null)
        this.beUnitHashSet = IHashSetPool<BeUnit>.Get();
      if (this.beGameObjectHashSet == null)
        this.beGameObjectHashSet = IHashSetPool<GameObject>.Get();
      this.beUnitHashSet.Clear();
      this.beGameObjectHashSet.Clear();
      this.CheckBlock(this.colliderHashSet);
      foreach (Collider colliderHash in this.colliderHashSet)
      {
        if (!((Object) colliderHash == (Object) null))
        {
          BeObject objectByCollider = colliderHash.TryGetBeObjectByCollider();
          if (!((Object) objectByCollider == (Object) null) && objectByCollider.beUnit != null)
          {
            BeUnit mCaster = this.m_Caster;
            BeUnit beUnit = objectByCollider.beUnit;
            if (this.Camp != BeUnitCampRelation.None)
            {
              if (!BeUnitCampUtility.CheckCampRelation(mCaster, beUnit, this.Camp))
                continue;
            }
            else if (this.teamCom != CampType.Null && objectByCollider.beUnit.Camp != this.teamCom)
              continue;
            if (this.beUnitHashSet.Count < initialSize)
            {
              if (LinqExtensions.IsNullOrEmpty<IGiveUtilFilter>((IList<IGiveUtilFilter>) this.m_UnitFilter) || !this.m_UnitFilter.BeFilter(objectByCollider.beUnit))
              {
                this.beUnitHashSet.Add(objectByCollider.beUnit);
                this.beGameObjectHashSet.Add(colliderHash.gameObject);
              }
            }
            else
              break;
          }
        }
      }
      this.R_BeUnitList?.SetValue(this.beUnitHashSet.ToList<BeUnit>());
      this.R_GameobjectList?.SetValue(this.beGameObjectHashSet.ToList<GameObject>());
    }
    return true;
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
    Vector3 vector3 = new Vector3(0.0f, 0.0f, 0.0f);
    SharedPBool blockStartPosSelf = this.m_IsBlockStartPosSelf;
    Vector3 startPos;
    if ((blockStartPosSelf != null ? (blockStartPosSelf.GetValue() ? 1 : 0) : 0) != 0)
    {
      startPos = this.m_CasterObj.transform.position;
    }
    else
    {
      SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
      startPos = dynamicWorldCenter != null ? dynamicWorldCenter.Value : this.m_CasterObj.transform.position;
    }
    Utility.CheckBlock(startPos, colliders, (int) this.m_BlockLayers);
  }
}
