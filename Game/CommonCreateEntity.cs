// Decompiled with JetBrains decompiler
// Type: CommonCreateEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonCreateEntity : CommonComponentBase
{
  public SharedPInt EntityID;
  public SharedPBeUnit entityCreator;
  public IEntityComposerFunc ComposerFunc;
  public Coverage newCoverage;
  public SharedPBool UpdateSnapShoot;
  public SharedParams[] sourceParamsList;
  public SharedPBool IsDestroyDelayHandle;
  private List<CoroutineHandle> delayHandles;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonCreateEntity));

  public override void EditorInit()
  {
    this.EntityID = SharedPInt.Acquire();
    this.UpdateSnapShoot = SharedPBool.Acquire();
    this.IsDestroyDelayHandle = SharedPBool.Acquire();
    this.sourceParamsList = new SharedParams[0];
  }

  public override void OnAwake(int uid)
  {
    this.EntityID?.SafeSetReferenceID(uid);
    this.ComposerFunc?.SafeSetReferenceID(uid);
    this.newCoverage?.SafeSetReferenceID(uid);
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.SafeSetReferenceID(uid);
    this.entityCreator?.SafeSetReferenceID(uid);
    this.UpdateSnapShoot?.SafeSetReferenceID(uid);
    this.IsDestroyDelayHandle?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCreateEntity commonCreateEntity = ReferencePool.Acquire<CommonCreateEntity>();
    commonCreateEntity.ComposerFunc = this.ComposerFunc?.Copy();
    commonCreateEntity.EntityID = this.EntityID?.Copy();
    commonCreateEntity.newCoverage = this.newCoverage?.Copy();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    commonCreateEntity.sourceParamsList = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    commonCreateEntity.entityCreator = this.entityCreator?.Copy();
    commonCreateEntity.UpdateSnapShoot = this.UpdateSnapShoot?.Copy();
    commonCreateEntity.IsDestroyDelayHandle = this.IsDestroyDelayHandle?.Copy();
    return (IComponent) commonCreateEntity;
  }

  public override void Clear()
  {
    IEntityComposerFunc composerFunc = this.ComposerFunc;
    if (composerFunc != null)
      ((IReference) composerFunc).Release();
    SharedPInt entityId = this.EntityID;
    if (entityId != null)
      ((IReference) entityId).Release();
    Coverage newCoverage = this.newCoverage;
    if (newCoverage != null)
      ((IReference) newCoverage).Release();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.Release();
    SharedPBeUnit entityCreator = this.entityCreator;
    if (entityCreator != null)
      ((IReference) entityCreator).Release();
    SharedPBool updateSnapShoot = this.UpdateSnapShoot;
    if (updateSnapShoot != null)
      ((IReference) updateSnapShoot).Release();
    SharedPBool destroyDelayHandle = this.IsDestroyDelayHandle;
    if (destroyDelayHandle == null)
      return;
    ((IReference) destroyDelayHandle).Release();
  }

  public override bool OnEnter()
  {
    using (CommonCreateEntity.s_PreparePerfMarker.Auto())
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          this.EntityCreatEntity((EntityUnit) this.Self);
          break;
        case ComponentType.SKill:
          this.SkillCreatEntity((SkillUnitBase) this.Self);
          break;
        case ComponentType.Buff:
          this.BuffCreatEntity((BuffUnit) this.Self);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if (!LinqExtensions.IsNullOrEmpty<CoroutineHandle>((IList<CoroutineHandle>) this.delayHandles))
    {
      SharedPBool destroyDelayHandle = this.IsDestroyDelayHandle;
      if ((destroyDelayHandle != null ? (destroyDelayHandle.GetValue() ? 1 : 0) : 0) != 0)
      {
        int index = 0;
        for (int count = this.delayHandles.Count; index < count; ++index)
          Timing.KillCoroutines(this.delayHandles[index]);
      }
      this.delayHandles.Clear();
      this.delayHandles = (List<CoroutineHandle>) null;
    }
    return true;
  }

  public void SkillCreatEntity(SkillUnitBase skillUnit)
  {
    if (skillUnit == null)
    {
      LogManager.LogError("技能数据出错!!!");
    }
    else
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillCreateEntityBefore", skillUnit);
      float mSkillMult = skillUnit.mSkillMult;
      float skillAttrValue = skillUnit.GetSkillAttrValue(SkillAttr.AttrType.SkillMultOnlyTriggerOnce);
      if ((double) skillAttrValue > 0.0)
        mSkillMult *= skillAttrValue;
      BeUnit originBeUnit = this.GetDynamicOriginalCreator() ?? skillUnit.OriginalCreator;
      if (this.UpdateSnapShoot != null && this.UpdateSnapShoot.Value)
        BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) skillUnit);
      this.NewEntityGroupComponentOnEnter((BaseUnit) skillUnit, originBeUnit, mSkillMult, ContextType.SKILL);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillCreateEntityAfter", skillUnit);
    }
  }

  private BeUnit GetDynamicOriginalCreator()
  {
    BeUnit beUnit = this.entityCreator?.Value;
    return beUnit != null && (bool) (UnityEngine.Object) beUnit.beObject ? beUnit : (BeUnit) null;
  }

  public void BuffCreatEntity(BuffUnit buffUnit)
  {
    if (buffUnit == null)
    {
      Debug.LogError((object) "buff数据出错!!!");
    }
    else
    {
      BeUnit originBeUnit = this.GetDynamicOriginalCreator();
      if (originBeUnit == null && buffUnit.Target != null && (UnityEngine.Object) buffUnit.Target.GetBeObject() != (UnityEngine.Object) null)
        originBeUnit = buffUnit.Target.GetBeUnit();
      if (this.UpdateSnapShoot != null && this.UpdateSnapShoot.Value)
        BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) buffUnit, true);
      this.NewEntityGroupComponentOnEnter((BaseUnit) buffUnit, originBeUnit, 1f, ContextType.BUFF);
    }
  }

  public void EntityCreatEntity(EntityUnit entityUnit)
  {
    if (entityUnit == null)
    {
      Debug.LogError((object) "实体数据出错!!!");
    }
    else
    {
      BeUnit beUnit = (this.GetDynamicOriginalCreator() ?? entityUnit.OriginalCreator) ?? (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
      if (this.UpdateSnapShoot != null && this.UpdateSnapShoot.Value)
        entityUnit.SnapShot = BeUnitSnapShot.SnapShotAndUse(beUnit);
      this.NewEntityGroupComponentOnEnter((BaseUnit) entityUnit, beUnit, entityUnit.SkillMult, ContextType.ENTITY);
    }
  }

  protected void NewEntityGroupComponentOnEnter(
    BaseUnit creatorUnit,
    BeUnit originBeUnit,
    float skillDmgMult,
    ContextType context = ContextType.NULL)
  {
    int num = 0;
    if (this.EntityID != null && this.EntityID.Value > 0)
      num = this.EntityID.Value;
    if (num == 0)
    {
      if (creatorUnit == null)
        LogManager.LogError("creatorUnit == null");
      else
        LogManager.UnitLogError(creatorUnit, $"创建实体获取实体编排类失败：@ID:{num} == 0");
    }
    else
    {
      EntityMetaInfo info = EntityMetaInfo.New();
      info.ID = num;
      info.CreateCoverage = this.newCoverage;
      info.SourceParamsList = this.sourceParamsList;
      info.Caster = originBeUnit;
      info.Creator = creatorUnit;
      info.SkillMult = skillDmgMult;
      info.ItemID = 0;
      if (this.ComposerFunc == null)
      {
        LogManager.UnitLogError(creatorUnit, $"创建实体失败：ComposerFunc == null, @EntityID:{num}");
      }
      else
      {
        this.ComposerFunc.Init(this.OwnerExcelID, this.Owner, this.Caster);
        this.delayHandles = Singleton<EntityManager>.GetInstance().NewCreateEntitiesAsync2(info, this.ComposerFunc, context);
      }
    }
  }
}
