// Decompiled with JetBrains decompiler
// Type: EntityCreateEnemyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class EntityCreateEnemyComponent : EntityComponentBase
{
  public EntityCreateEnemyComponent.EntityCreateType createType;
  public SharedPInt EnemyID;
  public EntityCreateEnemyComponent.ComposerGroup group;
  public SharedPFloat Count;
  public EntityGroupStartPosType startPosType;
  public SharedPString areaName;
  public SharedPBool bCustomPoint;
  public TPSData.PointType PointType;
  public DynSharedPVector3 startDynamicPos;
  public DynSharedPVector3 startPosDynamic;
  public DynSharedPVector3 startPosSpaceDynamic;
  public DynSharedPVector3 startRotSpaceDynamic;
  public SharedPVector3 dynamicTargetPos;
  public EntityGroupStartRotationType directionType;
  public SharedPInt maxCount;
  public SharedPBool loop;
  public SharedPBeUnit R_Unit;
  private static readonly Dictionary<EntityCreateEnemyComponent.ComposerGroup, BeUnitGroupType> GroupTypeDic = new Dictionary<EntityCreateEnemyComponent.ComposerGroup, BeUnitGroupType>()
  {
    {
      EntityCreateEnemyComponent.ComposerGroup.JointDistribution,
      BeUnitGroupType.JointDistribution
    },
    {
      EntityCreateEnemyComponent.ComposerGroup.Sector,
      BeUnitGroupType.Sector
    },
    {
      EntityCreateEnemyComponent.ComposerGroup.RandomSector,
      BeUnitGroupType.RandomSector
    },
    {
      EntityCreateEnemyComponent.ComposerGroup.RegularSector,
      BeUnitGroupType.RegularSector
    }
  };

  public override void OnAwake(int uid)
  {
    this.EnemyID?.SafeSetReferenceID(uid);
    this.Count?.SafeSetReferenceID(uid);
    this.bCustomPoint?.SafeSetReferenceID(uid);
    this.startDynamicPos?.SafeSetReferenceID(uid);
    this.startPosDynamic?.SafeSetReferenceID(uid);
    this.startPosSpaceDynamic?.SafeSetReferenceID(uid);
    this.startRotSpaceDynamic?.SafeSetReferenceID(uid);
    this.dynamicTargetPos?.SafeSetReferenceID(uid);
    this.maxCount?.SafeSetReferenceID(uid);
    this.loop?.SafeSetReferenceID(uid);
    this.areaName?.SafeSetReferenceID(uid);
    this.R_Unit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityCreateEnemyComponent createEnemyComponent = ReferencePool.Acquire<EntityCreateEnemyComponent>();
    createEnemyComponent.createType = this.createType;
    createEnemyComponent.EnemyID = this.EnemyID?.Copy();
    createEnemyComponent.group = this.group;
    createEnemyComponent.Count = this.Count?.Copy();
    createEnemyComponent.startPosType = this.startPosType;
    createEnemyComponent.bCustomPoint = this.bCustomPoint?.Copy();
    createEnemyComponent.PointType = this.PointType;
    createEnemyComponent.startDynamicPos = this.startDynamicPos?.Copy();
    createEnemyComponent.startPosDynamic = this.startPosDynamic?.Copy();
    createEnemyComponent.startPosSpaceDynamic = this.startPosSpaceDynamic?.Copy();
    createEnemyComponent.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
    createEnemyComponent.dynamicTargetPos = this.dynamicTargetPos?.Copy();
    createEnemyComponent.directionType = this.directionType;
    createEnemyComponent.maxCount = this.maxCount?.Copy();
    createEnemyComponent.loop = this.loop?.Copy();
    createEnemyComponent.areaName = this.areaName?.Copy();
    createEnemyComponent.R_Unit = this.R_Unit?.Copy();
    return (IComponent) createEnemyComponent;
  }

  public override void Clear()
  {
    SharedPInt enemyId = this.EnemyID;
    if (enemyId != null)
      ((IReference) enemyId).Release();
    SharedPFloat count = this.Count;
    if (count != null)
      ((IReference) count).Release();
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
    SharedPVector3 dynamicTargetPos = this.dynamicTargetPos;
    if (dynamicTargetPos != null)
      ((IReference) dynamicTargetPos).Release();
    SharedPInt maxCount = this.maxCount;
    if (maxCount != null)
      ((IReference) maxCount).Release();
    SharedPBool loop = this.loop;
    if (loop != null)
      ((IReference) loop).Release();
    SharedPString areaName = this.areaName;
    if (areaName != null)
      ((IReference) areaName).Release();
    SharedPBeUnit rUnit = this.R_Unit;
    if (rUnit == null)
      return;
    ((IReference) rUnit).Release();
  }

  public override bool OnEnter()
  {
    int num1 = 0;
    if (this.EnemyID != null && this.EnemyID.Value > 0)
      num1 = this.EnemyID.Value;
    SharedPFloat count = this.Count;
    int num2 = (int) math.floor(count != null ? count.Value : 0.0f);
    EnemyComposerFactory.EnemyComposerData enemyComposerData = new EnemyComposerFactory.EnemyComposerData();
    enemyComposerData.creator = this.m_Entity;
    enemyComposerData.groupType = EntityCreateEnemyComponent.GroupTypeDic[this.group];
    enemyComposerData.count = num2;
    enemyComposerData.startPosType = this.startPosType;
    enemyComposerData.areaName = this.areaName?.Value ?? "";
    ref EnemyComposerFactory.EnemyComposerData local1 = ref enemyComposerData;
    SharedPBool bCustomPoint = this.bCustomPoint;
    int num3 = bCustomPoint != null ? (bCustomPoint.GetValue() ? 1 : 0) : 0;
    local1.customPoint = num3 != 0;
    enemyComposerData.pointType = this.PointType;
    ref EnemyComposerFactory.EnemyComposerData local2 = ref enemyComposerData;
    DynSharedPVector3 startDynamicPos = this.startDynamicPos;
    Vector3 vector3_1 = startDynamicPos != null ? startDynamicPos.Value : Vector3.zero;
    local2.startDynamicPos = vector3_1;
    ref EnemyComposerFactory.EnemyComposerData local3 = ref enemyComposerData;
    DynSharedPVector3 startPosDynamic = this.startPosDynamic;
    Vector3 vector3_2 = startPosDynamic != null ? startPosDynamic.Value : Vector3.zero;
    local3.startPosDynamic = vector3_2;
    ref EnemyComposerFactory.EnemyComposerData local4 = ref enemyComposerData;
    DynSharedPVector3 startPosSpaceDynamic = this.startPosSpaceDynamic;
    Vector3 vector3_3 = startPosSpaceDynamic != null ? startPosSpaceDynamic.Value : Vector3.zero;
    local4.startPosSpaceDynamic = vector3_3;
    ref EnemyComposerFactory.EnemyComposerData local5 = ref enemyComposerData;
    DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    Vector3 vector3_4 = startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero;
    local5.startRotSpaceDynamic = vector3_4;
    ref EnemyComposerFactory.EnemyComposerData local6 = ref enemyComposerData;
    SharedPVector3 dynamicTargetPos = this.dynamicTargetPos;
    Vector3 vector3_5 = dynamicTargetPos != null ? dynamicTargetPos.Value : Vector3.zero;
    local6.dynamicTargetPos = vector3_5;
    enemyComposerData.directionType = this.directionType;
    ref EnemyComposerFactory.EnemyComposerData local7 = ref enemyComposerData;
    SharedPInt maxCount = this.maxCount;
    int num4 = maxCount != null ? maxCount.GetValue() : 0;
    local7.maxCount = num4;
    ref EnemyComposerFactory.EnemyComposerData local8 = ref enemyComposerData;
    SharedPBool loop = this.loop;
    int num5 = loop != null ? (loop.GetValue() ? 1 : 0) : 0;
    local8.isLoop = num5 != 0;
    EnemyComposerFactory.EnemyComposerData data = enemyComposerData;
    EnemyComposer enemyComposer = Singleton<EnemyComposerFactory>.GetInstance().Create(data);
    if (enemyComposer == null)
    {
      LogManager.LogError($"创建怪物编排类失败! 排列方式：{this.group}, 创建实体数量:{num2}");
      return false;
    }
    EnemyComposer.EnemyComposition[] enemyCompositionArray = enemyComposer.Compose();
    if (LinqExtensions.IsNullOrEmpty<Vector3>((IList<Vector3>) enemyComposer.m_PosArray) || LinqExtensions.IsNullOrEmpty<Quaternion>((IList<Quaternion>) enemyComposer.m_RotationArray))
    {
      LogManager.LogError($"创建怪物编排类失败! 排列方式：{this.group}, m_PosArray = null or  m_RotationArray = null");
      return false;
    }
    for (int index = 0; index < num2; ++index)
    {
      switch (this.createType)
      {
        case EntityCreateEnemyComponent.EntityCreateType.Enemy:
          Quaternion rotation = enemyCompositionArray[index].Rotation;
          Singleton<EnemyManager>.instance.CreateEnemyAsync(num1, enemyCompositionArray[index].Position, CallBack: (CreateBeObjectSuccessCallback) (beObject =>
          {
            this.R_Unit?.SetValue(beObject.beUnit);
            beObject.CachedTransform.rotation = rotation;
          }));
          break;
        case EntityCreateEnemyComponent.EntityCreateType.Interaction:
          Singleton<InteractiveManager>.instance.Create(num1, enemyCompositionArray[index].Position, enemyCompositionArray[index].Rotation, callBack: (CreateBeObjectSuccessCallback) (beObject => this.R_Unit?.SetValue(beObject.beUnit)));
          break;
      }
    }
    return true;
  }

  public override bool OnExit() => true;

  public enum EntityCreateType : byte
  {
    Enemy,
    Interaction,
  }

  public enum ComposerGroup : byte
  {
    JointDistribution,
    Sector,
    RandomSector,
    RegularSector,
  }
}
