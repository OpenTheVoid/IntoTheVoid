// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Entity;
using GameFramework;
using GameFramework.Pool;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UniRx.Async;
using Unity.Profiling;
using UnityEngine;



#nullable disable
namespace TPS.RunTime.Battle;

public class EntityManager : BeUnitManager<EntityUnit, EntityManager>, IUnitEnterOrExitRoom
{
  public const string Path = "Assets/ABResources/Data/Scriptables/EntityArrangementData/ArrangementSo.asset";
  private static List<EntityUnit> _canAttackEntity;
  private EntityArrangementDataSo _dataSo;
  private Queue<EntityEventTriggerBase> _helperGroup;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("EntityManagerLateUpdate");

  public override void Init()
  {
    base.Init();
    this.DataBaseGroup = new ScriptableObjectGroup<int, DDataBase>();
    this.DataBaseGroup.Init((ScriptableObjectGroup<int, DDataBase>.LoadDataSync) null, new ScriptableObjectGroup<int, DDataBase>.LoadDataAsync(this.ASyncLoadSkillData));
    if (this._helperGroup != null)
      return;
    this._helperGroup = new Queue<EntityEventTriggerBase>();
  }

  public override void OnEnter()
  {
    Singleton<EntityRotateAroundGroup>.GetInstance().OnEnter();
    EntityManager._canAttackEntity = new List<EntityUnit>();
    this.LoadEntityDataSo();
    this.RegisterEvent();
    base.OnEnter();
  }

  protected override void AddEvent()
  {
    GameGlobalManager.s_OnApplicationLogicUpdate += new Action<float>((this).LogicUpdate);
    base.AddEvent();
  }

  protected override void RemoveEvent()
  {
    GameGlobalManager.s_OnApplicationLogicUpdate -= new Action<float>((this).LogicUpdate);
    base.RemoveEvent();
  }

  private void LoadEntityDataSo()
  {
    if (!((UnityEngine.Object) this._dataSo == (UnityEngine.Object) null))
      return;
    ResourceManager.LoadAsset<EntityArrangementDataSo>("Assets/ABResources/Data/Scriptables/EntityArrangementData/ArrangementSo.asset", (CallBack<EntityArrangementDataSo>) (data => this._dataSo = data));
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.SetBeUnitRoomState));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.SetBeUnitRoomState));
  }

  protected override void OnExit()
  {
    BattleSingletonBase<EntityRotateAroundGroup>.SafeExit();
    this.UnRegisterEvent();
    this.RemoveUpdateEvent();
    this.RemoveAllUnit();
    this.ClearAllCanAttackEntitys();
    this.ClearHelperGroup();
    this.ClearAll();
    this.DataBaseGroup?.Unload();
  }

  protected override void Remove(EntityUnit beUnit)
  {
    beUnit.OnExit();
    this.RemoveUnit(beUnit);
  }

  private void ClearHelperGroup()
  {
    if (this._helperGroup == null)
      return;
    foreach (EntityEventTriggerBase eventTriggerBase in this._helperGroup)
      eventTriggerBase?.Release();
    this._helperGroup.Clear();
  }

  public EntityArrangementData GetArrangementData(int index)
  {
    if ((UnityEngine.Object) this._dataSo == (UnityEngine.Object) null)
      return (EntityArrangementData) null;
    return this._dataSo.mEntityArrangementDataTable == null ? (EntityArrangementData) null : CollectionExtensions.GetValueOrDefault<int, EntityArrangementData>((IReadOnlyDictionary<int, EntityArrangementData>) this._dataSo.mEntityArrangementDataTable, index);
  }

  public static void RefreshLength(int excelID) => DataHelper.SaveEntityData(excelID);

  private EntityUnit CreateOneEntity(
    BeUnit caster,
    EntityMetaInfo info,
    IEntityComposer composer,
    ContextType context)
  {
    GameObject gameObject = caster.SnapTargetShot();
    RoomBase roomBase = info.Creator is EntityUnit creator ? creator.RoomBase : (RoomBase) null;
    SharedParams[] sourceParamsList = info.SourceParamsList;
    SharedParamsArray sharedParamsArray = sourceParamsList == null || sourceParamsList.Length == 0 ? SharedParamsArray.New(sourceParamsList) : SharedParamsArray.NewCopy(sourceParamsList);
    EntityUnit oneEntity = this.Create<EntityUnit>(info.ID);
    oneEntity.EntityMetaInfo = info.Use();
    oneEntity.Composer = composer;
    oneEntity.targetGameObject = gameObject;
    oneEntity.SharedDestParamsArray = sharedParamsArray.Use();
    oneEntity.TargetParmas = info.TargetParmas;
    oneEntity.itemID = info.ItemID;
    oneEntity.SkillMult = info.SkillMult;
    oneEntity.OriginalCreator = info.Caster;
    oneEntity.RoomBase = roomBase;
    TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
    if (caster is CharacterUnit && teamUnit != null && teamUnit.HasFlag(TeamStateFlag.FocusState))
      oneEntity.AddState(StateFlag.FocusState);
    Singleton<ContextManager>.instance.CreateEntity(context, info.Creator, (BaseUnit) oneEntity);
    return oneEntity;
  }

  public void NewCreateEntitiesAsync(
    EntityMetaInfo info,
    EntityComposer composer,
    ContextType context,
    bool emitEvent = true)
  {
    if (info.CreateCoverage != null)
    {
      Coverage createCoverage = info.CreateCoverage;
      BaseUnit creator = info.Creator;
      int excelId = creator != null ? creator.ExcelID : 0;
      createCoverage.CreatorId = excelId;
    }
    int realCount = composer.GetRealCount();
    if (realCount <= 0)
      return;
    int id = info.ID;
    BeUnit caster = info.Caster;
    if (caster == null || caster.isDestroyed)
      return;
    if (emitEvent)
    {
      EntityUnit[] array1 = GameFramework.Pool.ArrayPool<EntityUnit>.Shared.Rent(realCount);
      IEntityComposer[] array2 = composer.Compose();
      for (int index = 0; index < realCount; ++index)
      {
        if (index < array2.Length)
        {
          EntityUnit oneEntity = this.CreateOneEntity(caster, info, array2[index], context);
          this.AfterCreateEntity(caster, oneEntity, info);
          EntityExtension.ShowEntity(oneEntity);
          array1[index] = oneEntity;
        }
      }
      GameFramework.Pool.ArrayPool<IEntityComposer>.Shared.Return(array2, true);
      composer.Use();
      EntityMetaInfo entityMetaInfo = EntityMetaInfo.Copy(info);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityMetaInfo, EntityComposer, EntityUnit[]>((object) info.Caster, "OnBeforeCreateEntities", entityMetaInfo, composer, array1);
      GameFramework.Pool.ArrayPool<EntityUnit>.Shared.Return(array1, true);
    }
    else
    {
      IEntityComposer[] array = composer.Compose();
      for (int index = 0; index < realCount; ++index)
      {
        if (index < array.Length)
        {
          EntityUnit oneEntity = this.CreateOneEntity(caster, info, array[index], context);
          this.AfterCreateEntity(caster, oneEntity, info);
          EntityExtension.ShowEntity(oneEntity);
        }
      }
      GameFramework.Pool.ArrayPool<IEntityComposer>.Shared.Return(array, true);
    }
  }

  private void AfterCreateEntity(BeUnit caster, EntityUnit entity, EntityMetaInfo info)
  {
    entity.OnInit();
    EntityManager.SnapShotMult(info.Creator, entity);
    BeUnitSnapShot.SnapShotAndUse((BeUnit) entity);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>((object) caster, "OnEntityCreate", entity);
  }

  public List<CoroutineHandle> NewCreateEntitiesAsync2(
    EntityMetaInfo info,
    IEntityComposerFunc composer,
    ContextType context)
  {
    if (info.CreateCoverage != null)
    {
      Coverage createCoverage = info.CreateCoverage;
      BaseUnit creator = info.Creator;
      int excelId = creator != null ? creator.ExcelID : 0;
      createCoverage.CreatorId = excelId;
    }
    int id = info.ID;
    int realCount = composer.GetRealCount();
    if (realCount <= 0)
      return (List<CoroutineHandle>) null;
    BeUnit caster = info.Caster;
    if (caster == null || caster.isDestroyed)
      return (List<CoroutineHandle>) null;
    List<CoroutineHandle> entitiesAsync2 = (List<CoroutineHandle>) null;
    if (realCount > 0)
    {
      IEntityComposer[] array = composer.Compose();
      for (int index = 0; index < realCount; ++index)
      {
        if (index < array.Length)
        {
          EntityUnit oneEntity = this.CreateOneEntity(caster, info, array[index], context);
          this.AfterCreateEntity(caster, oneEntity, info);
          float delayerTimer = array[index].GetDelayerTimer();
          if ((double) delayerTimer > 0.0)
          {
            CoroutineHandle coroutineHandle = EntityExtension.ShowEntityDelay(oneEntity, delayerTimer);
            if (entitiesAsync2 == null)
              entitiesAsync2 = new List<CoroutineHandle>();
            entitiesAsync2.Add(coroutineHandle);
          }
          else
            EntityExtension.ShowEntity(oneEntity);
        }
      }
      GameFramework.Pool.ArrayPool<IEntityComposer>.Shared.Return(array, true);
    }
    else
    {
      EntityComposition composer1 = composer.ComposeOne();
      EntityUnit oneEntity = this.CreateOneEntity(caster, info, (IEntityComposer) composer1, context);
      this.AfterCreateEntity(caster, oneEntity, info);
      float delayerTimer = composer1.GetDelayerTimer();
      if ((double) delayerTimer > 0.0)
        entitiesAsync2 = new List<CoroutineHandle>()
        {
          EntityExtension.ShowEntityDelay(oneEntity, delayerTimer)
        };
      else
        EntityExtension.ShowEntity(oneEntity);
    }
    return entitiesAsync2;
  }

  private static void SnapShotMult(BaseUnit curUnit, EntityUnit nextUnit)
  {
    switch (curUnit)
    {
      case DataUnit dataUnit:
        nextUnit.ComMult = dataUnit.Mult.ComMult;
        nextUnit.SkillMult = dataUnit.Mult.SkillMult;
        break;
      case BeUnit beUnit:
        nextUnit.ComMult = beUnit.ComMult;
        nextUnit.SkillMult = beUnit.SkillMult;
        break;
    }
  }

  protected override TK Create<TK>(int excelID)
  {
    EntityUnit data = ReferencePool.Acquire<EntityUnit>();
    this.InitData<EntityUnit>(excelID, data);
    return (TK) data;
  }

  public EntityUnit CreateEntityAsync(
    int id,
    Vector3 pos,
    Quaternion rot,
    BeObject creator = null,
    object userdata = null,
    CreateBeObjectSuccessCallback callBack = null)
  {
    BeUnit beUnit = ((UnityEngine.Object) creator != (UnityEngine.Object) null ? creator.beUnit : (BeUnit) Singleton<EnvironmentManager>.instance.Environment) ?? (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
    EntityUnit entity = this.Create<EntityUnit>(id);
    entity.BornPos = pos;
    entity.BornQuaternion = rot;
    entity.OriginalCreator = beUnit;
    entity.targetGameObject = beUnit?.SnapTargetShot();
    entity.Userdata = userdata;
    entity.SuccessCallBack = (CreateBeObjectSuccessCallback) (beObject =>
    {
      CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(beObject);
      entity.SetBeUnitRoomState(Singleton<MapManager>.instance.activeRoom, true);
    });
    entity.OnInit();
    EntityExtension.ShowEntity(entity);
    return entity;
  }

  public EntityUnit CreateEntity(
    int entityID,
    Vector3 pos,
    Quaternion rot,
    BeObject creator = null,
    Action<EntityUnit> resultAsync = null,
    RoomBase roomBase = null)
  {
    return this.CreateEntityAsync(entityID, pos, rot, creator);
  }

  public EntityUnit Register(
    int id,
    EntityObject beObject,
    object userdata = null,
    CreateBeObjectSuccessCallback callBack = null)
  {
    EntityUnit entity = this.Create<EntityUnit>(id);
    entity.BornPos = beObject.transform.position;
    entity.BornQuaternion = beObject.transform.rotation;
    BeUnit beUnit = Singleton<EnvironmentManager>.instance.Environment != null ? (BeUnit) Singleton<EnvironmentManager>.instance.Environment : (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
    entity.OriginalCreator = beUnit;
    entity.targetGameObject = beUnit?.SnapTargetShot();
    entity.Userdata = userdata;
    entity.SuccessCallBack = (CreateBeObjectSuccessCallback) (e =>
    {
      CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(e);
      entity.SetBeUnitRoomState(Singleton<MapManager>.instance.activeRoom, true);
    });
    entity.OnInit();
    EntityExtension.ShowEntity(entity);
    return entity;
  }

  public void ClearAllCanAttackEntitys()
  {
    if (EntityManager._canAttackEntity != null)
    {
      foreach (EntityUnit entityUnit in EntityManager._canAttackEntity)
      {
        if ((bool) (UnityEngine.Object) entityUnit?.beObject)
          entityUnit.beObject.canLockAttackByChara = false;
      }
    }
    EntityManager._canAttackEntity?.Clear();
  }

  public bool SetEntityCanAimLock(EntityUnit unit)
  {
    if (EntityManager.AssertEntity(unit) || EntityManager._canAttackEntity.Exists((Predicate<EntityUnit>) (x => x != null && x.UID == unit.UID)))
      return false;
    unit.beObject.canLockAttackByChara = true;
    EntityManager._canAttackEntity.Add(unit);
    return true;
  }

  public bool SetEntityUnAimLock(EntityUnit unit)
  {
    if (EntityManager.AssertEntity(unit))
      return false;
    unit.beObject.canLockAttackByChara = false;
    if (EntityManager._canAttackEntity.Find((Predicate<EntityUnit>) (x => x != null && x.UID == unit.UID)) != null)
      EntityManager._canAttackEntity.Remove(unit);
    return true;
  }

  private static bool AssertEntity(EntityUnit beEntity)
  {
    return beEntity == null || beEntity.IsDead || (UnityEngine.Object) beEntity.beObject == (UnityEngine.Object) null || !beEntity.beObject.gameObject.activeSelf || beEntity.HasState(StateFlag.BInvisible) || beEntity.RoomBase != Singleton<MapManager>.instance.activeRoom;
  }

  public void Release(EntityEventTriggerBase @base) => this._helperGroup.Enqueue(@base);

  protected override void LateUpdate(float timer)
  {
    using (EntityManager.s_PreparePerfMarker.Auto())
    {
      this.CleanEntity<EntityUnit, EntityManager>();
      base.LateUpdate(timer);
      if (this._helperGroup.Count > 0)
      {
        int num = Mathf.Max(this._helperGroup.Count / 4, 1);
        for (int index = 0; index < num; ++index)
          this._helperGroup.Dequeue()?.Release();
      }
    }
    Singleton<ContextManager>.GetInstance().Update();
  }

  private async UniTask<DDataBase> ASyncLoadSkillData(int excelID)
  {
    return (DDataBase) await ResourceManager.LoadAssetsAsync<DEntityData>(AssetPathUtility.GetEntityScriptablePath(excelID));
  }

  public DEntityData GetData(int excelID) => (DEntityData) this.DataBaseGroup.GetData(excelID);

  public void AddData(int excelID, DEntityData data)
  {
    this.DataBaseGroup.AddData(excelID, (DDataBase) data);
  }

  public async UniTask<bool> PreLoad(int excelID)
  {
    EntityManager entityManager = this;
    return entityManager.DataBaseGroup != null && await entityManager.DataBaseGroup.PreloadAsync(excelID);
  }

  public void SetBeUnitRoomState(RoomBase room, bool visible)
  {
    if (room == null)
      return;
    int count = this.AllUnit.Count;
    for (int index = 0; index < count; ++index)
    {
      EntityUnit entityUnit = this.AllUnit[index];
      if (entityUnit != null && !entityUnit.Invalid() && (visible || !entityUnit.HasEntityTag(EntityTag.Eternal)))
        entityUnit.SetBeUnitRoomState(room, visible);
    }
  }
}
