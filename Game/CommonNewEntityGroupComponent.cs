// Decompiled with JetBrains decompiler
// Type: CommonNewEntityGroupComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonNewEntityGroupComponent : CommonComponentBase
{
  public SharedPInt newDycID;
  public SharedPFloat newQuantity;
  public SharedPBeUnit entityCreator;
  public EntityGroupType permutation;
  public SharedPFloat Radius;
  public SharedPInt LoopSize;
  public SharedPFloat RotationConstraint;
  public SharedPFloat NormalDistributionFactor;
  public SharedPVector3 TargetPoint;
  public EntityGroupStartPosType startPosType;
  public SharedPString areaName;
  public SharedPBool bCustomPoint;
  public TPSData.PointType PointType;
  public DynSharedPVector3 startDynamicPos;
  public DynSharedPVector3 startPosDynamic;
  public DynSharedPVector3 startPosSpaceDynamic;
  public DynSharedPVector3 startRotSpaceDynamic;
  public DynSharedPVector3 startScaleSpaceDynamic;
  public SharedPBool CreatorScaleMult;
  public SharedPBeUnit TargetBeUnit;
  public SharedPVector3 dynamicTargetPos;
  public EntityGroupStartRotationType directionType;
  public Coverage newCoverage;
  public SharedPBeUnitList targets;
  public SharedPBool targetObjRandom;
  public SharedPInt maxCount;
  public SharedPBool loop;
  public TPSData.PointType m_TargetPoint;
  public SharedPVector3 m_CenterDir;
  public SharedPBool UpdateSnapShoot;
  public SharedParams[] sourceParamsList;
  public SharedPBeUnit TargetParams;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonNewEntityGroupComponent));

  public override void EditorInit()
  {
    this.newDycID = SharedPInt.Acquire();
    this.newQuantity = SharedPFloat.Acquire();
    this.newQuantity.Value = 1f;
    this.areaName = SharedPString.Acquire();
    this.bCustomPoint = SharedPBool.Acquire();
    this.dynamicTargetPos = SharedPVector3.Acquire();
    this.targetObjRandom = SharedPBool.Acquire();
    this.maxCount = SharedPInt.Acquire();
    this.loop = SharedPBool.Acquire();
    this.newCoverage = ReferencePool.Acquire<Coverage>();
    this.startDynamicPos = (DynSharedPVector3) new DynSharedPNormalVector3();
    this.startDynamicPos.EditorInit();
    this.startPosDynamic = (DynSharedPVector3) new DynSharedPFixedVector3();
    this.startPosDynamic.EditorInit();
    this.startPosSpaceDynamic = (DynSharedPVector3) new DynSharedPFixedVector3();
    this.startPosSpaceDynamic.EditorInit();
    this.sourceParamsList = new SharedParams[0];
    this.UpdateSnapShoot = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.newDycID?.SafeSetReferenceID(uid);
    this.newQuantity?.SafeSetReferenceID(uid);
    this.bCustomPoint?.SafeSetReferenceID(uid);
    this.startDynamicPos?.SafeSetReferenceID(uid);
    this.startPosDynamic?.SafeSetReferenceID(uid);
    this.startPosSpaceDynamic?.SafeSetReferenceID(uid);
    this.startRotSpaceDynamic?.SafeSetReferenceID(uid);
    this.startScaleSpaceDynamic?.SafeSetReferenceID(uid);
    this.CreatorScaleMult?.SafeSetReferenceID(uid);
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.dynamicTargetPos?.SafeSetReferenceID(uid);
    this.newCoverage?.SafeSetReferenceID(uid);
    this.targetObjRandom?.SafeSetReferenceID(uid);
    this.targets?.SafeSetReferenceID(uid);
    this.maxCount?.SafeSetReferenceID(uid);
    this.loop?.SafeSetReferenceID(uid);
    this.areaName?.SafeSetReferenceID(uid);
    this.m_CenterDir?.SafeSetReferenceID(uid);
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.SafeSetReferenceID(uid);
    this.entityCreator?.SafeSetReferenceID(uid);
    this.UpdateSnapShoot?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.LoopSize?.SafeSetReferenceID(uid);
    this.RotationConstraint?.SafeSetReferenceID(uid);
    this.NormalDistributionFactor?.SafeSetReferenceID(uid);
    this.TargetPoint?.SafeSetReferenceID(uid);
    this.TargetParams?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonNewEntityGroupComponent entityGroupComponent = ReferencePool.Acquire<CommonNewEntityGroupComponent>();
    entityGroupComponent.newDycID = this.newDycID?.Copy();
    entityGroupComponent.newQuantity = this.newQuantity?.Copy();
    entityGroupComponent.permutation = this.permutation;
    entityGroupComponent.startPosType = this.startPosType;
    entityGroupComponent.bCustomPoint = this.bCustomPoint?.Copy();
    entityGroupComponent.PointType = this.PointType;
    entityGroupComponent.startDynamicPos = this.startDynamicPos?.Copy();
    entityGroupComponent.startPosDynamic = this.startPosDynamic?.Copy();
    entityGroupComponent.startPosSpaceDynamic = this.startPosSpaceDynamic?.Copy();
    entityGroupComponent.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
    entityGroupComponent.startScaleSpaceDynamic = this.startScaleSpaceDynamic?.Copy();
    entityGroupComponent.CreatorScaleMult = this.CreatorScaleMult?.Copy();
    entityGroupComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    entityGroupComponent.dynamicTargetPos = this.dynamicTargetPos?.Copy();
    entityGroupComponent.directionType = this.directionType;
    entityGroupComponent.newCoverage = this.newCoverage?.Copy();
    entityGroupComponent.targets = this.targets?.Copy();
    entityGroupComponent.targetObjRandom = this.targetObjRandom?.Copy();
    entityGroupComponent.maxCount = this.maxCount?.Copy();
    entityGroupComponent.loop = this.loop?.Copy();
    entityGroupComponent.areaName = this.areaName?.Copy();
    entityGroupComponent.m_TargetPoint = this.m_TargetPoint;
    entityGroupComponent.m_CenterDir = this.m_CenterDir?.Copy();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    entityGroupComponent.sourceParamsList = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    entityGroupComponent.entityCreator = this.entityCreator?.Copy();
    entityGroupComponent.UpdateSnapShoot = this.UpdateSnapShoot?.Copy();
    entityGroupComponent.Radius = this.Radius?.Copy();
    entityGroupComponent.LoopSize = this.LoopSize?.Copy();
    entityGroupComponent.RotationConstraint = this.RotationConstraint?.Copy();
    entityGroupComponent.NormalDistributionFactor = this.NormalDistributionFactor?.Copy();
    entityGroupComponent.TargetPoint = this.TargetPoint?.Copy();
    entityGroupComponent.TargetParams = this.TargetParams?.Copy();
    return (IComponent) entityGroupComponent;
  }

  public override void Clear()
  {
    SharedPInt newDycId = this.newDycID;
    if (newDycId != null)
      ((IReference) newDycId).Release();
    SharedPFloat newQuantity = this.newQuantity;
    if (newQuantity != null)
      ((IReference) newQuantity).Release();
    SharedPBool bCustomPoint = this.bCustomPoint;
    if (bCustomPoint != null)
      ((IReference) bCustomPoint).Release();
    DynSharedPVector3 startDynamicPos = this.startDynamicPos;
    if (startDynamicPos != null)
      ((IReference) startDynamicPos).Release();
    DynSharedPVector3 startPosDynamic = this.startPosDynamic;
    if (startPosDynamic != null)
      ((IReference) startPosDynamic).Release();
    DynSharedPVector3 startPosSpaceDynamic = this.startPosSpaceDynamic;
    if (startPosSpaceDynamic != null)
      ((IReference) startPosSpaceDynamic).Release();
    DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    if (startRotSpaceDynamic != null)
      ((IReference) startRotSpaceDynamic).Release();
    DynSharedPVector3 scaleSpaceDynamic = this.startScaleSpaceDynamic;
    if (scaleSpaceDynamic != null)
      ((IReference) scaleSpaceDynamic).Release();
    SharedPBool creatorScaleMult = this.CreatorScaleMult;
    if (creatorScaleMult != null)
      ((IReference) creatorScaleMult).Release();
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPVector3 dynamicTargetPos = this.dynamicTargetPos;
    if (dynamicTargetPos != null)
      ((IReference) dynamicTargetPos).Release();
    Coverage newCoverage = this.newCoverage;
    if (newCoverage != null)
      ((IReference) newCoverage).Release();
    SharedPBool targetObjRandom = this.targetObjRandom;
    if (targetObjRandom != null)
      ((IReference) targetObjRandom).Release();
    SharedPBeUnitList targets = this.targets;
    if (targets != null)
      ((IReference) targets).Release();
    SharedPInt maxCount = this.maxCount;
    if (maxCount != null)
      ((IReference) maxCount).Release();
    SharedPBool loop = this.loop;
    if (loop != null)
      ((IReference) loop).Release();
    SharedPString areaName = this.areaName;
    if (areaName != null)
      ((IReference) areaName).Release();
    SharedPVector3 centerDir = this.m_CenterDir;
    if (centerDir != null)
      ((IReference) centerDir).Release();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.Release();
    SharedPBool updateSnapShoot = this.UpdateSnapShoot;
    if (updateSnapShoot != null)
      ((IReference) updateSnapShoot).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPInt loopSize = this.LoopSize;
    if (loopSize != null)
      ((IReference) loopSize).Release();
    SharedPFloat rotationConstraint = this.RotationConstraint;
    if (rotationConstraint != null)
      ((IReference) rotationConstraint).Release();
    SharedPFloat distributionFactor = this.NormalDistributionFactor;
    if (distributionFactor != null)
      ((IReference) distributionFactor).Release();
    SharedPVector3 targetPoint = this.TargetPoint;
    if (targetPoint != null)
      ((IReference) targetPoint).Release();
    SharedPBeUnit entityCreator = this.entityCreator;
    if (entityCreator != null)
      ((IReference) entityCreator).Release();
    SharedPBeUnit targetParams = this.TargetParams;
    if (targetParams == null)
      return;
    ((IReference) targetParams).Release();
  }

  public override bool OnEnter()
  {
    using (CommonNewEntityGroupComponent.s_PreparePerfMarker.Auto())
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

  public void SkillCreatEntity(SkillUnitBase skillUnit)
  {
    if (skillUnit == null)
    {
      LogManager.LogError("技能数据出错!!!" + this.OwnerExcelID.ToString());
    }
    else
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillCreateEntityBefore", skillUnit);
      float mSkillMult = skillUnit.mSkillMult;
      float skillAttrValue = skillUnit.GetSkillAttrValue(SkillAttr.AttrType.SkillMultOnlyTriggerOnce);
      if ((double) skillAttrValue > 0.0)
        mSkillMult *= skillAttrValue;
      BeUnit beUnit = this.GetDynamicOriginalCreator() ?? skillUnit.OriginalCreator;
      if (this.UpdateSnapShoot != null && this.UpdateSnapShoot.Value)
        skillUnit.SnapShot = BeUnitSnapShot.SnapShotAndUse(beUnit);
      this.NewEntityGroupComponentOnEnter(this, (BaseUnit) skillUnit, beUnit, mSkillMult, context: ContextType.SKILL);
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
      LogManager.LogError("buff數據出錯!!!" + this.OwnerExcelID.ToString());
    }
    else
    {
      BeUnit originBeUnit = this.GetDynamicOriginalCreator();
      if (originBeUnit == null && buffUnit.Target != null && (UnityEngine.Object) buffUnit.Target.GetBeObject() != (UnityEngine.Object) null)
        originBeUnit = buffUnit.Target.GetBeUnit();
      if (this.UpdateSnapShoot != null && this.UpdateSnapShoot.Value)
        BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) buffUnit, this.UpdateSnapShoot.Value);
      this.NewEntityGroupComponentOnEnter(this, (BaseUnit) buffUnit, originBeUnit, 1f, context: ContextType.BUFF);
    }
  }

  public void EntityCreatEntity(EntityUnit entityUnit)
  {
    if (entityUnit == null)
    {
      LogManager.LogError("实体數據出錯!!!" + this.OwnerExcelID.ToString());
    }
    else
    {
      BeUnit beUnit = this.GetDynamicOriginalCreator() ?? entityUnit.OriginalCreator ?? (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
      if (this.UpdateSnapShoot != null && this.UpdateSnapShoot.Value)
        entityUnit.SnapShot = BeUnitSnapShot.SnapShotAndUse(beUnit);
      float skillMult = entityUnit.SkillMult;
      this.NewEntityGroupComponentOnEnter(this, (BaseUnit) entityUnit, beUnit, skillMult, entityUnit.beObject, ContextType.ENTITY);
    }
  }

  protected void NewEntityGroupComponentOnEnter(
    CommonNewEntityGroupComponent com,
    BaseUnit creatorUnit,
    BeUnit originBeUnit,
    float skillDmgMult,
    EntityObject selfEntity = null,
    ContextType context = ContextType.NULL)
  {
    int num1 = 0;
    if (com.newDycID != null && com.newDycID.Value > 0)
      num1 = com.newDycID.Value;
    if (num1 == 0)
    {
      LogManager.UnitLogError(creatorUnit, $"创建实体获取实体编排类失败：@ID:{num1} == 0");
    }
    else
    {
      SharedPFloat newQuantity = com.newQuantity;
      int num2 = (int) math.floor(newQuantity != null ? newQuantity.Value : 0.0f);
      if (num2 == 0)
        return;
      EntityComposerFactory instance = Singleton<EntityComposerFactory>.GetInstance();
      int permutation = (int) com.permutation;
      CommonNewEntityGroupComponent com1 = com;
      BeUnit origin = originBeUnit;
      EntityObject selfEntity1 = selfEntity;
      int count = num2;
      SharedPFloat radius1 = this.Radius;
      double radius2 = radius1 != null ? (double) radius1.GetValue() : 0.0;
      SharedPInt loopSize1 = this.LoopSize;
      int loopSize2 = loopSize1 != null ? loopSize1.GetValue() : 1;
      SharedPFloat rotationConstraint1 = this.RotationConstraint;
      double rotationConstraint2 = rotationConstraint1 != null ? (double) rotationConstraint1.GetValue() : 0.0;
      SharedPFloat distributionFactor = this.NormalDistributionFactor;
      double normalDistributionFactor = distributionFactor != null ? (double) distributionFactor.GetValue() : 0.5;
      SharedPVector3 targetPoint1 = this.TargetPoint;
      Vector3 targetPoint2 = targetPoint1 != null ? targetPoint1.GetValue() : Vector3.zero;
      EntityComposer composer = instance.Create((EntityGroupType) permutation, com1, origin, selfEntity1, count, (float) radius2, loopSize2, (float) rotationConstraint2, (float) normalDistributionFactor, targetPoint2);
      if (composer == null)
      {
        LogManager.UnitLogError(creatorUnit, $"创建实体获取实体编排类失败：@ID:{num1} 排列方式{com.permutation}, 数量{num2}");
      }
      else
      {
        composer.m_Count = num2;
        if (originBeUnit == null)
          originBeUnit = (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
        if (originBeUnit == null)
        {
          LogManager.LogError("警告！！！！ originBeUnit == null");
        }
        else
        {
          EntityMetaInfo entityMetaInfo = EntityMetaInfo.New();
          entityMetaInfo.ID = num1;
          entityMetaInfo.CreateCoverage = com.newCoverage;
          entityMetaInfo.TargetParmas = com.TargetParams?.Value;
          entityMetaInfo.SourceParamsList = com.sourceParamsList;
          entityMetaInfo.Caster = originBeUnit;
          entityMetaInfo.Creator = creatorUnit;
          entityMetaInfo.SkillMult = skillDmgMult;
          entityMetaInfo.ItemID = 0;
          originBeUnit.InvokeOnBeforeCreateEntityModifier(entityMetaInfo, composer);
          Singleton<EntityManager>.instance.NewCreateEntitiesAsync(entityMetaInfo, composer, context);
          composer?.UnUse();
        }
      }
    }
  }
}
