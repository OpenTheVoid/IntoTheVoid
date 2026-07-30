// Decompiled with JetBrains decompiler
// Type: SkillDetectionTargetWeaknessComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class SkillDetectionTargetWeaknessComponent : SkillComponentBase
{
  public CollisionType collisionType;
  public SharedPFloat maxCollisionCount;
  public SharedPGameObjectList R_ObjList;
  public CampType teamCom;
  private HashSet<Collider> colliderHashSet;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (SkillDetectionTargetWeaknessComponent));

  public override void EditorInit()
  {
    this.collisionType = new CollisionType();
    this.maxCollisionCount = SharedPFloat.Acquire();
    this.R_ObjList = SharedPGameObjectList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.collisionType.SafeSetReferenceID(uid);
    this.maxCollisionCount?.SafeSetReferenceID(uid);
    this.R_ObjList?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SkillDetectionTargetWeaknessComponent weaknessComponent = ReferencePool.Acquire<SkillDetectionTargetWeaknessComponent>();
    weaknessComponent.collisionType = this.collisionType.Copy();
    weaknessComponent.maxCollisionCount = this.maxCollisionCount?.Copy();
    weaknessComponent.R_ObjList = this.R_ObjList?.Copy();
    weaknessComponent.teamCom = this.teamCom;
    return (IComponent) weaknessComponent;
  }

  public override void Clear()
  {
    this.collisionType.Release();
    SharedPFloat maxCollisionCount = this.maxCollisionCount;
    if (maxCollisionCount != null)
      ((IReference) maxCollisionCount).Release();
    SharedPGameObjectList rObjList = this.R_ObjList;
    if (rObjList == null)
      return;
    ((IReference) rObjList).Release();
  }

  public override bool OnEnter()
  {
    using (SkillDetectionTargetWeaknessComponent.s_PreparePerfMarker.Auto())
    {
      this.colliderHashSet = IHashSetPool<Collider>.Get();
      this.DetectionTargetWeaknessComponentOnEnter(this);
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

  private void DetectionTargetWeaknessComponentOnEnter(SkillDetectionTargetWeaknessComponent com)
  {
    com.R_ObjList?.SetValue((List<GameObject>) null);
    int initialSize = math.max(200, (int) com.maxCollisionCount.Value);
    CollisionType collisionType = com.collisionType;
    int num = 1 << LayerManager.Enemy;
    if (collisionType.type == ColliderType.BoxCollider && (collisionType.sizeX == null || collisionType.sizeY == null || collisionType.sizeZ == null) || !Utility.SmartOverlapCast(collisionType, com.m_Caster.beObject.gameObject, (LayerMask) num, this.colliderHashSet, initialSize))
      return;
    HashSet<GameObject> source = new HashSet<GameObject>();
    foreach (Collider colliderHash in this.colliderHashSet)
    {
      if (!((Object) colliderHash == (Object) null))
      {
        BeObject componentInParent = colliderHash.GetComponentInParent<BeObject>();
        if (!((Object) componentInParent == (Object) null) && componentInParent.beUnit != null && (com.teamCom == CampType.Null || componentInParent.beUnit.Camp == com.teamCom))
        {
          if (source.Count < initialSize)
          {
            if (componentInParent.HurtBox.AttachPointUnit != null)
              source.Add(componentInParent.gameObject);
          }
          else
            break;
        }
      }
    }
    com.R_ObjList?.SetValue(source.ToList<GameObject>());
  }
}
