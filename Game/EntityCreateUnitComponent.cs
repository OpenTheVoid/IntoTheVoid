// Decompiled with JetBrains decompiler
// Type: EntityCreateUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Protos;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
public class EntityCreateUnitComponent : EntityComponentBase
{
  public EntityCreateUnitComponent.IEntityCreateUnit EntityCreateUnit;

  public override void OnAwake(int uid) => this.EntityCreateUnit?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    EntityCreateUnitComponent createUnitComponent = ReferencePool.Acquire<EntityCreateUnitComponent>();
    createUnitComponent.EntityCreateUnit = this.EntityCreateUnit?.Copy();
    return (IComponent) createUnitComponent;
  }

  public override void Clear()
  {
    EntityCreateUnitComponent.IEntityCreateUnit entityCreateUnit = this.EntityCreateUnit;
    if (entityCreateUnit == null)
      return;
    ((IReference) entityCreateUnit).Release();
  }

  public override bool OnEnter()
  {
    EntityCreateUnitComponent.IEntityCreateUnit entityCreateUnit = this.EntityCreateUnit;
    return entityCreateUnit != null && entityCreateUnit.OnEnter(this);
  }

  public override bool OnExit() => true;

  public interface IEntityCreateUnit : 
    IDynamicReference,
    IDynamicCopy<EntityCreateUnitComponent.IEntityCreateUnit>,
    IReference
  {
    bool OnEnter(EntityCreateUnitComponent com);
  }

  public abstract class EntityCreateUnitBase : 
    EntityCreateUnitComponent.IEntityCreateUnit,
    IDynamicReference,
    IDynamicCopy<EntityCreateUnitComponent.IEntityCreateUnit>,
    IReference
  {
    public SharedPInt ID;
    public BeUnitGroupType group;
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

    public virtual void SafeSetReferenceID(int uid)
    {
      this.ID?.SafeSetReferenceID(uid);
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

    public abstract EntityCreateUnitComponent.IEntityCreateUnit Copy();

    public virtual void Clear()
    {
      SharedPInt id = this.ID;
      if (id != null)
        ((IReference) id).Release();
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

    public abstract bool OnEnter(EntityCreateUnitComponent com);
  }

  public class EntityCreateEnemyUnit : EntityCreateUnitComponent.EntityCreateUnitBase
  {
    public EntityCreateUnitComponent.IGetLevel GetLevel;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.GetLevel?.SafeSetReferenceID(uid);
    }

    public override EntityCreateUnitComponent.IEntityCreateUnit Copy()
    {
      EntityCreateUnitComponent.EntityCreateEnemyUnit entityCreateEnemyUnit = ReferencePool.Acquire<EntityCreateUnitComponent.EntityCreateEnemyUnit>();
      entityCreateEnemyUnit.ID = this.ID?.Copy();
      entityCreateEnemyUnit.group = this.group;
      entityCreateEnemyUnit.Count = this.Count?.Copy();
      entityCreateEnemyUnit.startPosType = this.startPosType;
      entityCreateEnemyUnit.bCustomPoint = this.bCustomPoint?.Copy();
      entityCreateEnemyUnit.PointType = this.PointType;
      entityCreateEnemyUnit.startDynamicPos = this.startDynamicPos?.Copy();
      entityCreateEnemyUnit.startPosDynamic = this.startPosDynamic?.Copy();
      entityCreateEnemyUnit.startPosSpaceDynamic = this.startPosSpaceDynamic?.Copy();
      entityCreateEnemyUnit.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
      entityCreateEnemyUnit.dynamicTargetPos = this.dynamicTargetPos?.Copy();
      entityCreateEnemyUnit.directionType = this.directionType;
      entityCreateEnemyUnit.maxCount = this.maxCount?.Copy();
      entityCreateEnemyUnit.loop = this.loop?.Copy();
      entityCreateEnemyUnit.areaName = this.areaName?.Copy();
      entityCreateEnemyUnit.R_Unit = this.R_Unit?.Copy();
      entityCreateEnemyUnit.GetLevel = this.GetLevel?.Copy();
      return (EntityCreateUnitComponent.IEntityCreateUnit) entityCreateEnemyUnit;
    }

    public override void Clear()
    {
      base.Clear();
      EntityCreateUnitComponent.IGetLevel getLevel = this.GetLevel;
      if (getLevel == null)
        return;
      ((IReference) getLevel).Release();
    }

    public override bool OnEnter(EntityCreateUnitComponent com)
    {
      SharedPInt id1 = this.ID;
      int id2 = id1 != null ? id1.GetValue() : 0;
      if (id2 <= 0)
      {
        LogManager.LogError("@策划 [EntityCreateEnemyUnit] => 实体创建敌人, " + $"实体ExcelID={com.OwnerExcelID} 创建单位的EnemyLevelSht.ID ={id2} 配置错误");
        return false;
      }
      SharedPFloat count = this.Count;
      int num1 = (int) Mathf.Floor(count != null ? count.Value : 0.0f);
      EnemyComposerFactory.EnemyComposerData enemyComposerData = new EnemyComposerFactory.EnemyComposerData();
      enemyComposerData.creator = com.m_Entity;
      enemyComposerData.groupType = this.group;
      enemyComposerData.count = num1;
      enemyComposerData.startPosType = this.startPosType;
      enemyComposerData.areaName = this.areaName?.Value ?? "";
      ref EnemyComposerFactory.EnemyComposerData local1 = ref enemyComposerData;
      SharedPBool bCustomPoint = this.bCustomPoint;
      int num2 = bCustomPoint != null ? (bCustomPoint.GetValue() ? 1 : 0) : 0;
      local1.customPoint = num2 != 0;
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
      int num3 = maxCount != null ? maxCount.GetValue() : 0;
      local7.maxCount = num3;
      ref EnemyComposerFactory.EnemyComposerData local8 = ref enemyComposerData;
      SharedPBool loop = this.loop;
      int num4 = loop != null ? (loop.GetValue() ? 1 : 0) : 0;
      local8.isLoop = num4 != 0;
      EnemyComposerFactory.EnemyComposerData data = enemyComposerData;
      EnemyComposer enemyComposer = Singleton<EnemyComposerFactory>.GetInstance().Create(data);
      if (enemyComposer == null)
      {
        LogManager.LogError($"创建怪物编排类失败! 排列方式：{this.group}, 创建实体数量:{num1}");
        return false;
      }
      EnemyComposer.EnemyComposition[] enemyCompositionArray = enemyComposer.Compose();
      EntityCreateUnitComponent.IGetLevel getLevel = this.GetLevel;
      int enemyLv = getLevel != null ? getLevel.Invoke(com.m_Entity.OriginalCreator) : 1;
      for (int index = 0; index < num1; ++index)
      {
        Quaternion rotation = enemyCompositionArray[index].Rotation;
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        {
          if (RoomManagerDemo.IsAiOnThisMachine(com.m_Entity.OriginalCreator))
            RoomManagerDemo.SendActionSubMsg<CS_CreateEnemyByEnemy>(new CS_CreateEnemyByEnemy()
            {
              EnemyLevelId = id2,
              Pos = new v3()
              {
                X = enemyCompositionArray[index].Position.x,
                Y = enemyCompositionArray[index].Position.y,
                Z = enemyCompositionArray[index].Position.z
              },
              Rot = new v3()
              {
                X = rotation.eulerAngles.x,
                Y = rotation.eulerAngles.y,
                Z = rotation.eulerAngles.z
              },
              Lv = enemyLv,
              CreatorNetId = Singleton<RoomManagerDemo>.GetInstance().GetNetworkedId(com.m_Entity.OriginalCreator)
            });
        }
        else
          Singleton<EnemyManager>.instance.CreateEnemyAsync(id2, enemyCompositionArray[index].Position, CallBack: (CreateBeObjectSuccessCallback) (beObject =>
          {
            this.R_Unit?.SetValue(beObject.beUnit);
            beObject.CachedTransform.rotation = rotation;
          }), enemyLv: enemyLv);
      }
      return true;
    }
  }

  public class EntityCreateInteractionUnit : EntityCreateUnitComponent.EntityCreateUnitBase
  {
    public override EntityCreateUnitComponent.IEntityCreateUnit Copy()
    {
      EntityCreateUnitComponent.EntityCreateInteractionUnit createInteractionUnit = ReferencePool.Acquire<EntityCreateUnitComponent.EntityCreateInteractionUnit>();
      createInteractionUnit.ID = this.ID?.Copy();
      createInteractionUnit.group = this.group;
      createInteractionUnit.Count = this.Count?.Copy();
      createInteractionUnit.startPosType = this.startPosType;
      createInteractionUnit.bCustomPoint = this.bCustomPoint?.Copy();
      createInteractionUnit.PointType = this.PointType;
      createInteractionUnit.startDynamicPos = this.startDynamicPos?.Copy();
      createInteractionUnit.startPosDynamic = this.startPosDynamic?.Copy();
      createInteractionUnit.startPosSpaceDynamic = this.startPosSpaceDynamic?.Copy();
      createInteractionUnit.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
      createInteractionUnit.dynamicTargetPos = this.dynamicTargetPos?.Copy();
      createInteractionUnit.directionType = this.directionType;
      createInteractionUnit.maxCount = this.maxCount?.Copy();
      createInteractionUnit.loop = this.loop?.Copy();
      createInteractionUnit.areaName = this.areaName?.Copy();
      createInteractionUnit.R_Unit = this.R_Unit?.Copy();
      return (EntityCreateUnitComponent.IEntityCreateUnit) createInteractionUnit;
    }

    public override bool OnEnter(EntityCreateUnitComponent com)
    {
      SharedPInt id = this.ID;
      int levelID = id != null ? id.GetValue() : 0;
      if (levelID <= 0)
      {
        LogManager.LogError("@策划 [EntityCreateInteractionUnit] => 实体创建交互物, " + $"实体ExcelID={com?.m_Entity?.ExcelID} 创建单位的LevelShtID.id={levelID} 配置错误");
        return false;
      }
      SharedPFloat count = this.Count;
      int num1 = (int) Mathf.Floor(count != null ? count.Value : 0.0f);
      EnemyComposerFactory.EnemyComposerData enemyComposerData = new EnemyComposerFactory.EnemyComposerData();
      enemyComposerData.creator = com.m_Entity;
      enemyComposerData.groupType = this.group;
      enemyComposerData.count = num1;
      enemyComposerData.startPosType = this.startPosType;
      enemyComposerData.areaName = this.areaName?.Value ?? "";
      ref EnemyComposerFactory.EnemyComposerData local1 = ref enemyComposerData;
      SharedPBool bCustomPoint = this.bCustomPoint;
      int num2 = bCustomPoint != null ? (bCustomPoint.GetValue() ? 1 : 0) : 0;
      local1.customPoint = num2 != 0;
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
      int num3 = maxCount != null ? maxCount.GetValue() : 0;
      local7.maxCount = num3;
      ref EnemyComposerFactory.EnemyComposerData local8 = ref enemyComposerData;
      SharedPBool loop = this.loop;
      int num4 = loop != null ? (loop.GetValue() ? 1 : 0) : 0;
      local8.isLoop = num4 != 0;
      EnemyComposerFactory.EnemyComposerData data = enemyComposerData;
      EnemyComposer enemyComposer = Singleton<EnemyComposerFactory>.GetInstance().Create(data);
      if (enemyComposer == null)
      {
        LogManager.LogError($"创建交互物编排类失败! 排列方式：{this.group}, 创建实体数量:{num1}");
        return false;
      }
      EnemyComposer.EnemyComposition[] enemyCompositionArray = enemyComposer.Compose();
      for (int index = 0; index < num1; ++index)
        Singleton<InteractiveManager>.instance.Create(levelID, enemyCompositionArray[index].Position, enemyCompositionArray[index].Rotation, callBack: (CreateBeObjectSuccessCallback) (beObject => this.R_Unit?.SetValue(beObject.beUnit)));
      return true;
    }
  }

  public interface IGetLevel : 
    IDynamicReference,
    IDynamicCopy<EntityCreateUnitComponent.IGetLevel>,
    IReference
  {
    int Invoke(BeUnit creator);
  }

  public class GetLevelByCreator : 
    EntityCreateUnitComponent.IGetLevel,
    IDynamicReference,
    IDynamicCopy<EntityCreateUnitComponent.IGetLevel>,
    IReference
  {
    public void SafeSetReferenceID(int uid)
    {
    }

    public EntityCreateUnitComponent.IGetLevel Copy()
    {
      return (EntityCreateUnitComponent.IGetLevel) ReferencePool.Acquire<EntityCreateUnitComponent.GetLevelByCreator>();
    }

    public void Clear()
    {
    }

    public int Invoke(BeUnit creator) => !(creator is EnemyUnit enemyUnit) ? 1 : enemyUnit.EmyLv;
  }

  public class GetLevelByInput : 
    EntityCreateUnitComponent.IGetLevel,
    IDynamicReference,
    IDynamicCopy<EntityCreateUnitComponent.IGetLevel>,
    IReference
  {
    public SharedPInt Level;

    public void SafeSetReferenceID(int uid) => this.Level?.SafeSetReferenceID(uid);

    public EntityCreateUnitComponent.IGetLevel Copy()
    {
      EntityCreateUnitComponent.GetLevelByInput getLevelByInput = ReferencePool.Acquire<EntityCreateUnitComponent.GetLevelByInput>();
      getLevelByInput.Level = this.Level?.Copy();
      return (EntityCreateUnitComponent.IGetLevel) getLevelByInput;
    }

    public void Clear()
    {
      SharedPInt level = this.Level;
      if (level == null)
        return;
      ((IReference) level).Release();
    }

    public int Invoke(BeUnit creator)
    {
      SharedPInt level = this.Level;
      return level == null ? 1 : level.GetValue();
    }
  }

  public class GetLevelByRoomConfig : 
    EntityCreateUnitComponent.IGetLevel,
    IDynamicReference,
    IDynamicCopy<EntityCreateUnitComponent.IGetLevel>,
    IReference
  {
    public void SafeSetReferenceID(int uid)
    {
    }

    public EntityCreateUnitComponent.IGetLevel Copy()
    {
      return (EntityCreateUnitComponent.IGetLevel) ReferencePool.Acquire<EntityCreateUnitComponent.GetLevelByRoomConfig>();
    }

    public int Invoke(BeUnit creator)
    {
      return Singleton<MapManager>.instance.activeRoom == null || Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel[0] == 0 ? 1 : Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel[0];
    }

    public void Clear()
    {
    }
  }
}
