// Decompiled with JetBrains decompiler
// Type: CommonCheckOverlapCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Opsive.Shared.Game;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonCheckOverlapCast : CommonComponentBase
{
  public SharedPFloat MaxCheckCount;
  public IColliderCheckOverlapCast check;
  public CampType teamCom;
  public SharedPBool Deduplication;
  public SharedPBeUnitList R_BeUnitList;
  public IGiveDamage DamageComponent;
  public SharedPBool m_IsBlockDamage;
  public MyLayerMask m_BlockLayers;
  private static readonly HashSet<BeUnit> s_CachedBeUnitHashSet = new HashSet<BeUnit>(32 /*0x20*/);

  public override void EditorInit()
  {
    this.MaxCheckCount = SharedPFloat.Acquire();
    this.Deduplication = SharedPBool.Acquire();
    this.R_BeUnitList = SharedPBeUnitList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.MaxCheckCount?.SafeSetReferenceID(uid);
    this.check?.SafeSetReferenceID(uid);
    this.R_BeUnitList?.SafeSetReferenceID(uid);
    this.Deduplication?.SafeSetReferenceID(uid);
    this.DamageComponent?.SafeSetReferenceID(uid);
    this.m_IsBlockDamage?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCheckOverlapCast checkOverlapCast = ReferencePool.Acquire<CommonCheckOverlapCast>();
    checkOverlapCast.MaxCheckCount = this.MaxCheckCount?.Copy();
    checkOverlapCast.check = this.check?.Copy();
    checkOverlapCast.teamCom = this.teamCom;
    checkOverlapCast.R_BeUnitList = this.R_BeUnitList?.Copy();
    checkOverlapCast.Deduplication = this.Deduplication?.Copy();
    checkOverlapCast.DamageComponent = this.DamageComponent?.Copy();
    checkOverlapCast.m_IsBlockDamage = this.m_IsBlockDamage?.Copy();
    checkOverlapCast.m_BlockLayers = this.m_BlockLayers;
    return (IComponent) checkOverlapCast;
  }

  public override void Clear()
  {
    SharedPFloat maxCheckCount = this.MaxCheckCount;
    if (maxCheckCount != null)
      ((IReference) maxCheckCount).Release();
    IColliderCheckOverlapCast check = this.check;
    if (check != null)
      ((IReference) check).Release();
    SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
    if (rBeUnitList != null)
      ((IReference) rBeUnitList).Release();
    SharedPBool deduplication = this.Deduplication;
    if (deduplication != null)
      ((IReference) deduplication).Release();
    IGiveDamage damageComponent = this.DamageComponent;
    if (damageComponent != null)
      ((IReference) damageComponent).Release();
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if (isBlockDamage == null)
      return;
    ((IReference) isBlockDamage).Release();
  }

  public override bool OnEnter()
  {
    if (this.check == null)
      return false;
    SharedPFloat maxCheckCount = this.MaxCheckCount;
    Collider[] m_ColliderHit = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(maxCheckCount != null ? (int) maxCheckCount.Value : 200);
    int hit = 0;
    this.check.Check(ref m_ColliderHit, ref hit);
    if (GlobalConfig.instance.drawGizmos)
      this.check.Draw();
    if (hit > 0)
    {
      List<BeUnit> beUnitList = (List<BeUnit>) null;
      Vector3 startPos = this.check.GetStartPos();
      this.CheckBlock(m_ColliderHit, startPos);
      CommonCheckOverlapCast.s_CachedBeUnitHashSet.Clear();
      SharedPBool deduplication = this.Deduplication;
      if ((deduplication != null ? (deduplication.Value ? 1 : 0) : 0) != 0)
      {
        for (int index = 0; index < hit; ++index)
        {
          Collider collider = m_ColliderHit[index];
          if (!((Object) collider == (Object) null))
          {
            BeObject cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<BeObject>(collider.gameObject);
            if (!((Object) cachedParentComponent == (Object) null) && cachedParentComponent.beUnit != null && (this.teamCom == CampType.Null || cachedParentComponent.beUnit.Camp == this.teamCom))
              CommonCheckOverlapCast.s_CachedBeUnitHashSet.Add(cachedParentComponent.beUnit);
          }
        }
        if (CommonCheckOverlapCast.s_CachedBeUnitHashSet.Count > 0)
        {
          beUnitList = new List<BeUnit>(CommonCheckOverlapCast.s_CachedBeUnitHashSet.Count);
          foreach (BeUnit cachedBeUnitHash in CommonCheckOverlapCast.s_CachedBeUnitHashSet)
          {
            if (cachedBeUnitHash != null)
              beUnitList.Add(cachedBeUnitHash);
          }
        }
      }
      else
      {
        for (int index = 0; index < hit; ++index)
        {
          Collider collider = m_ColliderHit[index];
          if (!((Object) collider == (Object) null))
          {
            BeObject cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<BeObject>(collider.gameObject);
            if (!((Object) cachedParentComponent == (Object) null) && cachedParentComponent.beUnit != null && (this.teamCom == CampType.Null || cachedParentComponent.beUnit.Camp == this.teamCom))
            {
              if (beUnitList == null)
                beUnitList = new List<BeUnit>();
              beUnitList.Add(cachedParentComponent.beUnit);
            }
          }
        }
      }
      this.R_BeUnitList?.SetValue(beUnitList);
      if (this.Self is EntityUnit self && this.DamageComponent != null && beUnitList != null)
      {
        int count = beUnitList.Count;
        for (int index = 0; index < count; ++index)
        {
          if (beUnitList[index] != null)
            this.DamageComponent.GiveDamage(self, beUnitList[index]);
        }
      }
    }
    else
      this.R_BeUnitList?.SetValue((List<BeUnit>) null);
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(m_ColliderHit, true);
    return true;
  }

  private void CheckBlock(Collider[] colliders, Vector3 startPos)
  {
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if ((isBlockDamage != null ? (isBlockDamage.GetValue() ? 1 : 0) : 0) == 0)
      return;
    Utility.CheckBlock(startPos, colliders, (int) this.m_BlockLayers);
  }

  public override bool OnExit() => true;
}
