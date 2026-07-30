// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.RunTime.Tools;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Pool;

#nullable disable
namespace TPS.RunTime;

public class EntityUnit : 
  BeUnit,
  IPassOnDynamicParams,
  ISpawnableTarget,
  IUnitEnterOrExitRoom,
  IReference,
  ISnapShootUnit
{
  public BeUnit TargetParmas;
  private int _realElapsedTime;
  private int _durationTime;
  private int? _updateInterval;
  private EntityEventTriggerBase _eventTriggerBase;
  private EntityEventArgsHelper m_EventArgs;
  public EntityEventArgsHelper m_SubTriggerEventArgs;
  private float _lastIntervalTimer;
  private bool _isDestroying;
  private Dictionary<string, IEntityEventHandler> m_RegisteredEventHandlers;
  public HashSet<int> DamagedUnitHashSet = new HashSet<int>();
  private List<EffectData> _effectGOList;
  private static readonly EntityTriggerType[] LateUpdateTriggerType = new EntityTriggerType[7]
  {
    EntityTriggerType.OnCollision,
    EntityTriggerType.OnEnter,
    EntityTriggerType.OnStay,
    EntityTriggerType.OnLeave,
    EntityTriggerType.OnCharacterEnter,
    EntityTriggerType.OnCharacterStay,
    EntityTriggerType.OnCharacterExit
  };
  private float _interactCDTimer;
  private List<EntityUnit.DelayDestroy> _delayDestroyTaskList;

  public EntityObject beObject
  {
    get => (EntityObject) base.beObject;
    set => base.beObject = (BeObject) value;
  }

  public EntityMetaInfo EntityMetaInfo { get; set; }

  public IEntityComposer Composer { get; set; }

  public object Userdata { get; set; }

  public InteractiveUnit linkInteractiveUnit { get; set; }

  public GameObject targetGameObject { get; set; }

  public int itemID { get; set; }

  public EntitySht EntitySht { get; private set; }

  public int TotalDurationTime
  {
    get => this._durationTime;
    set
    {
      int num = this.TotalDurationTime - this._realElapsedTime;
      this._durationTime = value >= 0 || value == -1 ? value : 100;
      if (this._durationTime != -1)
        this.AddStatus(EntityUpdateFlag.UpdateDuration);
      if (this.TotalDurationTime - this._realElapsedTime == num)
        return;
      this.ResetDelayDeadTimer();
    }
  }

  public EntityUpdateFlag _updateFlag { get; set; }

  public void AddStatus(EntityUpdateFlag status) => this._updateFlag |= status;

  public void RemoveStatus(EntityUpdateFlag status) => this._updateFlag &= ~status;

  public bool HasStatus(EntityUpdateFlag status) => (this._updateFlag & status) != 0;

  public Vector3 specialEndPoint { get; set; }

  public int UpdateInterval
  {
    get
    {
      int? updateInterval = this._updateInterval;
      if (updateInterval.HasValue)
        return updateInterval ?? default;
      return this.EntitySht.IntervalTimer >= 33 ? this.EntitySht.IntervalTimer : 33;
    }
    set
    {
      int updateInterval1 = this.UpdateInterval;
      this._updateInterval = new int?(value < 33 ? 33 : value);
      int? updateInterval2 = this._updateInterval;
      int num = updateInterval1;
      if ((updateInterval2 ?? default) == num & updateInterval2.HasValue)
        return;
      this.SetInterval();
    }
  }

  public bool initPolygonCollider { get; set; }

  public int AudioTriggerID { get; set; }

  public int AudioTriggerIndex { get; set; }

  public int AudioTriggerIndexUnitID { get; set; }

  public IEntityComposer EntityComposer { get; set; }

  public float CurDurationTimer { get; private set; }

  public bool PauseDurationTimer { get; set; }

  private ElementFlag _elementFlag { get; set; }

  public ElementFlag ElementFlag
  {
    get
    {
      if (this._elementFlag != ElementFlag.Null)
        return this._elementFlag;
      foreach (ElementFlag elementFlag in this.EntitySht.ElementFlag)
        this._elementFlag |= elementFlag;
      return this._elementFlag;
    }
    set => this._elementFlag = value;
  }

  public override float TimeScale
  {
    get
    {
      double localTimeScale = (double) this.LocalTimeScale;
      BeUnit originalCreator = this.OriginalCreator;
      double num = originalCreator == null || !originalCreator.IgnoreGlobalTimeScale ? (double) GameGlobalManager.GlobalTimeScale : 1.0;
      return (float) (localTimeScale * num);
    }
  }

  public override float LocalTimeScale
  {
    get => this.OriginalCreator?.Attr == null ? 1f : this.OriginalCreator.LocalTimeScale;
  }

  public int Id4BindNetworkedUnit { get; set; }

  public void SetEntityComposer(IEntityComposer entityComposer)
  {
    this.EntityComposer = entityComposer;
    this.EntityComposer?.Compose(this);
  }

  public override void OnInit()
  {
    base.OnInit();
    this.needDestroy = false;
    this._isDestroying = false;
    this.StateInfo = UnitState.UnReady;
  }

  public override void OnCreate()
  {
    if (this._effectGOList == null)
    {
      if (this._effectGOList == null)
        this._effectGOList = IPool<EffectData>.Get();
    }
    else
      this._effectGOList.Clear();
    this.DamagedUnitHashSet.Clear();
    this.needDestroy = false;
    this._isDestroying = false;
    this.EntitySht = (EntitySht) Singleton<ExcelDataLoader>.GetInstance().Get(this.ExcelID, typeof (EntitySht));
    if (this.EntitySht != null)
      this.TotalDurationTime = this.EntitySht.DelayDead;
    if (this.RoomBase == null)
      Singleton<MapManager>.instance.activeRoom?.RegisterEntity(this);
    this.StateInfo = UnitState.Ready;
  }

  public void ComposerOnCreate() => this.SetEntityComposer(this.Composer);

  public void OnCreateAfter()
  {
    this.SetElementBySkill();
    this.InitComponentsData();
    this.RegisterEvents();
    this.SetInterval();
    this.ResetDelayDeadTimer();
    this.TriggerEvent(EntityTriggerType.OnCreate);
  }

  protected override void InitShied()
  {
  }

  protected override void InitCamp() => this.Camp = CampType.Interaction;

  private void SetElementBySkill()
  {
    SkillUnitBase skillUnit;
    if (!Singleton<ContextManager>.instance.TryGetSkillData(this, out skillUnit))
      return;
    ElementFlag elementFlag = skillUnit.CalElementFlag();
    if (elementFlag == ElementFlag.Null)
      return;
    this.ElementFlag = elementFlag;
  }

  protected override void RegisterEvent()
  {
  }

  protected override void UnRegisterEvent()
  {
  }

  private void RegisterEvents()
  {
    this.m_EventArgs = EntityEventArgsHelper.Acquire();
    this.beObject.RegisterEvent(this._eventTriggerBase);
    this.RegisterTriggerEvent();
  }

  private void RegisterTriggerEvent()
  {
    this.m_SubTriggerEventArgs = EntityEventArgsHelper.Acquire();
    if (this.m_RegisteredEventHandlers == null)
      this.m_RegisteredEventHandlers = IDictionaryPool<string, IEntityEventHandler>.Get();
    this.m_RegisteredEventHandlers.Clear();
    for (int iType = 0; iType < EntityEventTriggerBase.EntitySubTriggerTypeCount; ++iType)
    {
      if (this._eventTriggerBase.ContainsSubTrigger(this.excelID, iType))
      {
        EntitySubTriggerEventType triggerEventType = (EntitySubTriggerEventType) iType;
        string key;
        if (EntityTools.NoArgsSubEventsDictionary.TryGetValue(triggerEventType, out key))
        {
          EntityNoArgsHandler entityNoArgsHandler = EntityEventManager.Instance.AcquireNoArgsHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[key] = (IEntityEventHandler) entityNoArgsHandler;
          entityNoArgsHandler.Register();
        }
        else if (EntityTools.IsUniversalEventType(triggerEventType))
        {
          string subEventName = EntityTools.GetSubEventName(triggerEventType);
          EntityUniversalEventHandler universalEventHandler = EntityEventManager.Instance.AcquireUniversalEventHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[subEventName] = (IEntityEventHandler) universalEventHandler;
          universalEventHandler.Register();
        }
        else if (EntityTools.IsSpawnerEventType(triggerEventType))
        {
          string subEventName = EntityTools.GetSubEventName(triggerEventType);
          EntityUniversalEventHandler universalEventHandler = EntityEventManager.Instance.AcquireUniversalEventHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[subEventName] = (IEntityEventHandler) universalEventHandler;
          universalEventHandler.Register();
        }
        else if (EntityTools.IsEvaluatedEventType(triggerEventType))
        {
          string subEventName = EntityTools.GetSubEventName(triggerEventType);
          EntityEvaluatedEventHandler evaluatedEventHandler = EntityEventManager.Instance.AcquireEvaluatedEventHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[subEventName] = (IEntityEventHandler) evaluatedEventHandler;
          evaluatedEventHandler.Register();
        }
        else if (EntityTools.IsRuneEventType(triggerEventType))
        {
          string subEventName = EntityTools.GetSubEventName(triggerEventType);
          EntityRuneEventHandler runeEventHandler = EntityEventManager.Instance.AcquireRuneEventHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[subEventName] = (IEntityEventHandler) runeEventHandler;
          runeEventHandler.Register();
        }
        else if (EntityTools.IsRoomEventType(triggerEventType) && this.RoomBase != null)
        {
          EntityRoomEventHandler roomEventHandler = EntityEventManager.Instance.AcquireRoomEventHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[EntityTools.GetSubEventName(triggerEventType)] = (IEntityEventHandler) roomEventHandler;
          roomEventHandler.Register();
        }
        else if (triggerEventType == EntitySubTriggerEventType.OnKillOther || triggerEventType == EntitySubTriggerEventType.OnAfterEntityReflectDamage)
        {
          EntityDamageEventHandler damageEventHandler = EntityEventManager.Instance.AcquireDamageHandler(this, triggerEventType);
          this.m_RegisteredEventHandlers[triggerEventType == EntitySubTriggerEventType.OnKillOther ? "OnKillOther" : "OnAfterEntityReflectDamage"] = (IEntityEventHandler) damageEventHandler;
          damageEventHandler.Register();
        }
        else
        {
          switch (triggerEventType)
          {
            case EntitySubTriggerEventType.OnAttrValueChange:
              EntityAttrEventHandler attrEventHandler1 = EntityEventManager.Instance.AcquireAttrHandler(this, triggerEventType);
              this.m_RegisteredEventHandlers["OnEntityAttrValueChange"] = (IEntityEventHandler) attrEventHandler1;
              attrEventHandler1.Register();
              continue;
            case EntitySubTriggerEventType.OnInteractionEnd:
              EntityInteractionEventHandler interactionEventHandler = EntityEventManager.Instance.AcquireInteractionHandler(this, triggerEventType);
              this.m_RegisteredEventHandlers["InteractionEnd"] = (IEntityEventHandler) interactionEventHandler;
              interactionEventHandler.Register();
              continue;
            case EntitySubTriggerEventType.OnCreatorAttrValueChange:
              EntityCreatorAttrEventHandler attrEventHandler2 = EntityEventManager.Instance.AcquireCreatorAttrHandler(this, triggerEventType);
              this.m_RegisteredEventHandlers["OnCreatorAttrValueChange"] = (IEntityEventHandler) attrEventHandler2;
              attrEventHandler2.Register();
              continue;
            default:
              if (triggerEventType == EntitySubTriggerEventType.OnCreatorDead && this.OriginalCreator != null)
              {
                EntityCreatorEventHandler creatorEventHandler = EntityEventManager.Instance.AcquireCreatorHandler(this, triggerEventType);
                this.m_RegisteredEventHandlers["OnDeath"] = (IEntityEventHandler) creatorEventHandler;
                creatorEventHandler.Register();
                continue;
              }
              if (triggerEventType == EntitySubTriggerEventType.OnEntityShowUIEvent)
              {
                EntityUIEventHandler entityUiEventHandler = EntityEventManager.Instance.AcquireUIHandler(this, triggerEventType);
                this.m_RegisteredEventHandlers["EntityUI"] = (IEntityEventHandler) entityUiEventHandler;
                entityUiEventHandler.Register();
                continue;
              }
              if (triggerEventType == EntitySubTriggerEventType.TrackMovePause || triggerEventType == EntitySubTriggerEventType.TrackMoveContinue)
              {
                EntityMoveEventHandler moveEventHandler = EntityEventManager.Instance.AcquireMoveHandler(this, triggerEventType);
                this.m_RegisteredEventHandlers[triggerEventType == EntitySubTriggerEventType.TrackMovePause ? "TrackMovePause" : "TrackMoveContinue"] = (IEntityEventHandler) moveEventHandler;
                moveEventHandler.Register();
                continue;
              }
              continue;
          }
        }
      }
    }
  }

  private void UnRegisterEvents()
  {
    if (!(bool) (UnityEngine.Object) this.beObject || (UnityEngine.Object) this.beObject.gameObject == (UnityEngine.Object) null || this._eventTriggerBase == null)
      return;
    this.UnRegisterTriggerEvent();
    this.m_SubTriggerEventArgs?.Release();
    this.m_SubTriggerEventArgs = (EntityEventArgsHelper) null;
    this.m_EventArgs?.Release();
    this.m_EventArgs = (EntityEventArgsHelper) null;
  }

  private void UnRegisterTriggerEvent()
  {
    if (this.m_RegisteredEventHandlers == null)
      return;
    foreach (KeyValuePair<string, IEntityEventHandler> registeredEventHandler in this.m_RegisteredEventHandlers)
    {
      IEntityEventHandler entityEventHandler = registeredEventHandler.Value;
      entityEventHandler.Unregister();
      entityEventHandler.Recycle();
    }
    this.m_RegisteredEventHandlers.Clear();
    IDictionaryPool<string, IEntityEventHandler>.Release(this.m_RegisteredEventHandlers);
    this.m_RegisteredEventHandlers = (Dictionary<string, IEntityEventHandler>) null;
  }

  public bool TryGetEventArg<T>(EntityTriggerType eventType, out T value) where T : IEventTriggerCache
  {
    if (this.m_EventArgs == null)
    {
      value = default (T);
      return false;
    }
    IEventTriggerCache args;
    if (this.m_EventArgs.TryGetValue((int) eventType, out args))
    {
      value = (T) args;
      return true;
    }
    value = default (T);
    return false;
  }

  public bool TryGetSubEventArg<T>(EntitySubTriggerEventType eventType, out T value) where T : IEventTriggerCache
  {
    IEventTriggerCache args;
    if (this.m_SubTriggerEventArgs.TryGetValue((int) eventType, out args))
    {
      value = (T) args;
      return true;
    }
    value = default (T);
    return false;
  }

  public override void InitAttr() => this.InitAttr<EntityAttr>();

  protected override void InitSkill()
  {
  }

  public float GetAttrValue(EntityAttr.AttrType type, AttributeStateType stateType = AttributeStateType.Final)
  {
    return this.Attr.GetValue((int) type, stateType);
  }

  public void SetAttrValue(EntityAttr.AttrType type, float value)
  {
    this.Attr.SetValue((int) type, value);
  }

  public void SetAttrValueNoThousand(EntityAttr.AttrType type, int value)
  {
    ((EntityAttr) this.Attr).SetValueNoThousand((int) type, value);
  }

  public int GetAttrValueNoThousand(EntityAttr.AttrType type)
  {
    return ((EntityAttr) this.Attr).GetValueNoThousand((int) type);
  }

  public void AddValue(EntityAttr.AttrType attr, float rawValue)
  {
    this.Attr.AddValue((int) attr, rawValue);
  }

  public void OnCollisionFunc(Collider hitCollider, Vector3 position, Vector3 forceDirection)
  {
    EventParams.OnCollision onCollision;
    if (this.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
      onCollision.Add(hitCollider, position, forceDirection);
    else
      this.m_EventArgs.Add(3, (IEventTriggerCache) new EventParams.OnCollision(hitCollider, position, forceDirection));
  }

  public void OnTriggerEnterFunc(Collider other)
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || !this._eventTriggerBase.ContainsTrigger(this.excelID, 2))
      return;
    EventParams.OnTrigger onTrigger;
    if (this.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger))
      onTrigger.Add(this.beObject.transform.position, other);
    else
      this.m_EventArgs.Add(2, (IEventTriggerCache) new EventParams.OnTrigger(this.beObject.transform.position, other));
  }

  public void OnTriggerStayFunc(Collider other)
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || !this._eventTriggerBase.ContainsTrigger(this.excelID, 7))
      return;
    EventParams.OnTrigger onTrigger;
    if (this.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnStay, out onTrigger))
      onTrigger.Add(this.beObject.transform.position, other);
    else
      this.m_EventArgs.Add(7, (IEventTriggerCache) new EventParams.OnTrigger(this.beObject.transform.position, other));
  }

  public void OnTriggerExitFunc(Collider other)
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || !this._eventTriggerBase.ContainsTrigger(this.excelID, 4))
      return;
    EventParams.OnTrigger onTrigger;
    if (this.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnLeave, out onTrigger))
      onTrigger.Add(this.beObject.transform.position, other);
    else
      this.m_EventArgs.Add(4, (IEventTriggerCache) new EventParams.OnTrigger(this.beObject.transform.position, other));
  }

  public void OnInteractEventFunc(int index)
  {
    this.m_EventArgs.Add(6, (IEventTriggerCache) new EventParams.IntCache(index));
    QuestEvent.InteractEntity(this);
    this.TriggerEvent(EntityTriggerType.OnInteractBefore);
    this.TriggerEvent(EntityTriggerType.OnInteract);
    this.m_EventArgs.Remove(6);
  }

  public void OnDropFunc(BeUnit beUnit)
  {
    this.m_EventArgs.Add(21, (IEventTriggerCache) new EventParams.OnDrop(beUnit));
    this.TriggerEvent(EntityTriggerType.OnDropTriggerEnter);
    this.m_EventArgs.Remove(21);
  }

  public void OnDamageEvent(EntityTriggerType eventType, DamageProcessInfo damageInfo)
  {
    this.m_EventArgs.Add((int) eventType, (IEventTriggerCache) new EventParams.DamageInfoCache(damageInfo));
    this.TriggerEvent(eventType);
    this.m_EventArgs.Remove((int) eventType);
  }

  public void OnCharacterEnterFuc(CharacterObject characterObject)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if ((UnityEngine.Object) characterObject == (UnityEngine.Object) null || characterObject.beUnit == null)
        return;
      this.m_EventArgs.Add(9, (IEventTriggerCache) new EventParams.CharacterUnitCache(characterObject.beUnit));
    }
    else
      this.m_EventArgs.Add(9, (IEventTriggerCache) new EventParams.CharacterUnitCache((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character));
    if (this.OriginalCreator != null && this.OriginalCreator != this)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.OriginalCreator, "OnCharacterEnter");
    QuestEvent.CharacterEnter(this);
  }

  public void OnCharacterEnterImmediateFuc(CharacterObject characterObject)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if ((UnityEngine.Object) characterObject == (UnityEngine.Object) null || characterObject.beUnit == null)
        return;
      this.m_EventArgs.Add(19, (IEventTriggerCache) new EventParams.CharacterUnitCache(characterObject.beUnit));
    }
    else
      this.m_EventArgs.Add(19, (IEventTriggerCache) new EventParams.CharacterUnitCache((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character));
    this.TriggerEvent(EntityTriggerType.OnCharacterEnterImmediate);
    this.m_EventArgs.Remove(19);
  }

  public void OnCharacterStayFuc(CharacterObject characterObject)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if ((UnityEngine.Object) characterObject == (UnityEngine.Object) null || characterObject.beUnit == null)
        return;
      this.m_EventArgs.Add(10, (IEventTriggerCache) new EventParams.CharacterUnitCache(characterObject.beUnit));
    }
    else
      this.m_EventArgs.Add(10, (IEventTriggerCache) new EventParams.CharacterUnitCache((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character));
  }

  public void OnCharacterExitFunc(CharacterObject characterObject)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if ((UnityEngine.Object) characterObject == (UnityEngine.Object) null || characterObject.beUnit == null)
        return;
      if (this.OriginalCreator != this)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.OriginalCreator, "OnCharacterExit");
      this.m_EventArgs.Add(11, (IEventTriggerCache) new EventParams.CharacterUnitCache(characterObject.beUnit));
    }
    else
    {
      if (this.OriginalCreator != this)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.OriginalCreator, "OnCharacterExit");
      this.m_EventArgs.Add(11, (IEventTriggerCache) new EventParams.CharacterUnitCache((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character));
    }
    QuestEvent.CharacterExit(this);
  }

  protected override void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    this.m_SubTriggerEventArgs.Add(1, (IEventTriggerCache) new EventParams.OnAttrValueChange(attr, finalValue, changedValue));
    this.SubTriggerEvent(EntitySubTriggerEventType.OnAttrValueChange);
    this.m_SubTriggerEventArgs?.Remove(1);
  }

  public void OnEntityAttrValueChange(int attr, float finaleValue, float changedValue)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float, float>((object) this, nameof (OnEntityAttrValueChange), attr, finaleValue, changedValue);
  }

  public void AddEffect(EffectData effect) => this._effectGOList.Add(effect);

  public EffectData GetEffect(int excelID)
  {
    foreach (EffectData effectGo in this._effectGOList)
    {
      if (effectGo.ExcelID == excelID)
        return effectGo;
    }
    return (EffectData) null;
  }

  public void Removeffect(EffectData effect)
  {
    if (effect == null)
      return;
    List<EffectData> effectGoList = this._effectGOList;
    // ISSUE: explicit non-virtual call
    if ((effectGoList != null ? ((effectGoList.Remove(effect)) ? 1 : 0) : 0) == 0)
      return;
    EntityUnit.HideEffect(effect);
  }

  private static void HideEffect(EffectData effect)
  {
    if (effect == null || effect == null)
      return;
    effect.Recycle();
  }

  public void DestroyEffect()
  {
    if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) this._effectGOList))
      return;
    foreach (EffectData effectGo in this._effectGOList)
    {
      if (effectGo != null)
        EntityUnit.HideEffect(effectGo);
    }
    if (this._effectGOList == null)
      return;
    IPool<EffectData>.Release(this._effectGOList);
    this._effectGOList = (List<EffectData>) null;
  }

  public void DestroyEffect(int effectID, int number)
  {
    if (effectID == 0 || number == 0 || this._effectGOList == null)
      return;
    for (int index = this._effectGOList.Count - 1; index >= 0; --index)
    {
      EffectData effectGo = this._effectGOList[index];
      if (effectGo != null && effectID == effectGo.ExcelID)
      {
        if (number < 0)
          break;
        --number;
        if ((UnityEngine.Object) effectGo.BeObject != (UnityEngine.Object) null)
          effectGo.BeObject.EntityDestroyEffect();
        else
          EntityExtension.HideEntityWithLoading(effectGo.Id);
        this._effectGOList.RemoveAt(index);
      }
    }
  }

  public override void LateUpdate(float timer) => this.TriggerLateUpdateEvent();

  private void TriggerLateUpdateEvent()
  {
    if (this._eventTriggerBase == null || this.m_EventArgs == null || this.m_EventArgs.Count == 0)
      return;
    for (int index = 0; index < EntityUnit.LateUpdateTriggerType.Length; ++index)
    {
      int type = (int) EntityUnit.LateUpdateTriggerType[index];
      if (this.m_EventArgs == null || this.m_EventArgs.ContainsKey(type))
      {
        this.TriggerEvent(EntityUnit.LateUpdateTriggerType[index]);
        this.m_EventArgs?.Remove(type);
      }
    }
  }

  public override void LogicUpdate(float timer)
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    if (!LinqExtensions.IsNullOrEmpty<EntityUnit.DelayDestroy>((IList<EntityUnit.DelayDestroy>) this._delayDestroyTaskList))
    {
      for (int index = 0; index < this._delayDestroyTaskList.Count; ++index)
      {
        EntityUnit.DelayDestroy delayDestroyTask = this._delayDestroyTaskList[index];
        if ((double) delayDestroyTask.Time > 0.0)
        {
          delayDestroyTask.Time -= timer;
        }
        else
        {
          this._DestroyProgress(delayDestroyTask.Type, delayDestroyTask.EffectIDValue);
          ((IReference) delayDestroyTask).Release();
          this._delayDestroyTaskList.RemoveAt(index);
        }
      }
    }
    bool flag1 = this.HasStatus(EntityUpdateFlag.UpdateInterval);
    bool flag2 = this.HasStatus(EntityUpdateFlag.UpdateDuration);
    bool flag3 = this.HasStatus(EntityUpdateFlag.UpdateInteractCd);
    if (!(flag1 | flag2 | flag3))
      return;
    float num = this.CalDeltaTimer(timer);
    if (flag1)
    {
      this.UpdateIntervalTimer(num);
      this.OnInterval();
    }
    if (flag2)
    {
      this.CheckSetDestroyed();
      this.UpdateDurationTimer(num);
      this.UpdateRealElapsedTime(num);
    }
    if (!flag3)
      return;
    this.UpdateInteractCdTimer(num);
  }

  private float CalDeltaTimer(float timer)
  {
    return (float) ((double) timer * (double) this.TimeScale * 1000.0);
  }

  private void UpdateRealElapsedTime(float deltaTimer) => this._realElapsedTime += (int) deltaTimer;

  private void UpdateInteractCdTimer(float timer)
  {
    if ((double) this._interactCDTimer <= 0.0)
      return;
    this._interactCDTimer -= timer / 1000f;
    if ((double) this._interactCDTimer > 0.0)
      return;
    this.AfterInteract();
  }

  private void UpdateDurationTimer(float deltaTimer)
  {
    if (this.TotalDurationTime == -1 || this.PauseDurationTimer)
      return;
    this.CurDurationTimer -= deltaTimer;
  }

  private void UpdateIntervalTimer(float deltaTimer) => this._lastIntervalTimer += deltaTimer;

  private void CheckSetDestroyed()
  {
    if (this.TotalDurationTime == -1 || (double) this.CurDurationTimer > 0.0)
      return;
    this.SetDestroyed();
  }

  private void OnInterval()
  {
    if (!this.HasStatus(EntityUpdateFlag.TriggerInterval) || (double) this._lastIntervalTimer < (double) this.UpdateInterval)
      return;
    this.TriggerEvent(EntityTriggerType.OnInterval);
    this._lastIntervalTimer -= (float) this.UpdateInterval;
  }

  private void SetInterval() => this._lastIntervalTimer = 0.0f;

  private void ResetDelayDeadTimer()
  {
    this.CurDurationTimer = (float) Mathf.Max(this.TotalDurationTime - this._realElapsedTime, 0);
  }

  public void ResetDeadTimer()
  {
    if (this.TotalDurationTime != -1)
      this.CurDurationTimer = (float) this.TotalDurationTime;
    this._realElapsedTime = 0;
  }

  public bool CanInteract => (double) this._interactCDTimer <= 0.0;

  private void ResetInteractCD()
  {
    this._interactCDTimer = this.GetAttrValue(EntityAttr.AttrType.InteractCD) / 1000f;
    if ((double) this._interactCDTimer > 0.0)
      return;
    this._interactCDTimer = 0.3f;
  }

  private void InitComponentsData()
  {
    this._eventTriggerBase = EntityEventTriggerBase.Acquire();
    this._eventTriggerBase.UpdatePhysicFlag(this);
  }

  public void TriggerEvent(EntityTriggerType eType, bool isSkipNetwork = false)
  {
    if (this.isDestroyed || this.needDestroy || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    if (eType == EntityTriggerType.OnInteract)
    {
      this._eventTriggerBase?.TriggerInteractEvent(this, new Action<bool>(this.InteractProcess));
      if (isSkipNetwork || !Singleton<RoomManagerDemo>.instance.IsInTown || this.linkInteractiveUnit == null)
        return;
      Singleton<RoomManagerDemo>.instance.TownInteractOperate((BeUnit) this.linkInteractiveUnit, eType);
    }
    else
      this._eventTriggerBase?.TriggerEvent(eType, this);
  }

  private void InteractProcess(bool suc)
  {
    this.OnInteract();
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && Singleton<RoomManagerDemo>.instance.CanSendInteractMsg(this))
    {
      int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this);
      if (networkedId != 0)
        RoomManagerDemo.SendActionSubMsg<C_Interact>(new C_Interact()
        {
          NetworkedId = networkedId
        });
    }
    if (!suc)
      return;
    this.OnInteractSuccess();
  }

  private void OnInteract()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>((object) Singleton<CharacterManager>.instance.Character, nameof (OnInteract), this);
  }

  public bool CanTriggerEnter() => this.HasStatus(EntityUpdateFlag.TriggerEnter);

  public bool CanTriggerExit() => this.HasStatus(EntityUpdateFlag.TriggerExit);

  private void OnInteractSuccess()
  {
    this.ResetInteractCD();
    if ((UnityEngine.Object) this.beObject.GetComponent<TriggerEnterHandler>() != (UnityEngine.Object) null)
    {
      this.AddValue(EntityAttr.AttrType.InteractCount, -1f);
      this.AddValue(EntityAttr.AttrType.CurInteractCount, 1f);
    }
    if ((double) this.GetAttrValue(EntityAttr.AttrType.InteractCount) < 1.0)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "UIDestroyPriceComponent");
    this.beObject.TriggerCollider.enabled = false;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, nameof (OnInteractSuccess));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>((object) Singleton<CharacterManager>.instance.Character, nameof (OnInteractSuccess), this);
  }

  private void AfterInteract()
  {
    this.beObject.TriggerCollider.enabled = true;
    this._eventTriggerBase?.TriggerEvent(EntityTriggerType.OnInteractEnd, this);
    QuestEvent.InteractEnd(this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>((object) Singleton<CharacterManager>.instance.Character, "OnInteractEnd", this);
  }

  public void SubTriggerEvent(EntitySubTriggerEventType eType)
  {
    if (this.isDestroyed)
      return;
    this._eventTriggerBase?.Sub_TriggerEvent(eType, this);
  }

  public void SetEventDelayerCall(EntityTriggerType type, int timer)
  {
    Debug.LogError((object) "组件已经废弃！!!!!");
  }

  public override float GetDestroyTimer()
  {
    return (UnityEngine.Object) this.beObject == (UnityEngine.Object) null ? 0.0f : this.beObject.delayDestroyTime;
  }

  public void DestroyProgress(DestroyType destroyType, int effectIDValue, float delayTime)
  {
    if ((double) delayTime <= 0.0)
    {
      this._DestroyProgress(destroyType, effectIDValue);
    }
    else
    {
      EntityUnit.DelayDestroy delayDestroy = ReferencePool.Acquire<EntityUnit.DelayDestroy>();
      delayDestroy.Type = destroyType;
      delayDestroy.EffectIDValue = effectIDValue;
      delayDestroy.Time = delayTime;
      if (this._delayDestroyTaskList == null)
        this._delayDestroyTaskList = CollectionPool<List<EntityUnit.DelayDestroy>, EntityUnit.DelayDestroy>.Get();
      this._delayDestroyTaskList.Add(delayDestroy);
    }
  }

  private void _DestroyProgress(DestroyType destroyType, int effectIDValue)
  {
    switch (destroyType)
    {
      case DestroyType.Prefab:
      case DestroyType.All:
        this.SetDestroyed();
        break;
      case DestroyType.Effect:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BaseUnit, int, int>("OnDestroyEntityEffect", (BaseUnit) this, effectIDValue, int.MaxValue);
        this.DestroyEffect(effectIDValue, int.MaxValue);
        break;
      case DestroyType.OnlyMapUIGuid:
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnDestroyMapUIGuid");
        break;
    }
  }

  public void SetDestroyed()
  {
    if (this.needDestroy || this.isDestroyed || this._isDestroying)
      return;
    this._isDestroying = true;
    this.OnDestroyedEvent();
    this._isDestroying = false;
    this.needDestroy = true;
  }

  private void OnDestroyedEvent()
  {
    this.TriggerEvent(EntityTriggerType.OnDestory);
    if (this.OriginalCreator != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>((object) this.OriginalCreator, "OnEntityDestroy", this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnEntityDestroy");
    this._eventTriggerBase?.ExecuteDestroyed();
  }

  public override void OnExit()
  {
    this.StopAudio();
    this.OnDestroyedEvent();
    this.OnEntityExit();
    base.OnExit();
    ((IReference) this).Release();
  }

  protected override void StopAudio()
  {
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    Singleton<AudioManager>.instance.PlayVoice("Stop_allexceptmusic", this.beObject.gameObject);
  }

  public override void OnDestroy()
  {
    if (this.isDestroyed)
      return;
    if (!this.needDestroy)
      this.OnDestroyedEvent();
    QuestEvent.DestroyEntity(this);
    this.OnEntityExit();
    base.OnDestroy();
  }

  private void OnEntityExit()
  {
    this.UnRegisterEvents();
    this.DestroyAttr();
    this.SpawnerObjCounter?.DelSpawnerUnit((BaseUnit) this);
    this.DestroyEffect();
    Singleton<GameEventManager>.instance.RemoveAll((BaseUnit) this);
    this.EntitySht = (EntitySht) null;
    this.SharedDestParamsArray?.Recycle();
    this.SharedDestParamsArray = (SharedParamsArray) null;
    Singleton<EntityManager>.GetInstance().Release(this._eventTriggerBase);
    Singleton<ContextManager>.GetInstance().ReleaseContextData((BaseUnit) this);
    this._eventTriggerBase = (EntityEventTriggerBase) null;
    this.needDestroy = false;
  }

  public SharedParamsArray SharedDestParamsArray { get; set; }

  public ICounter SpawnerObjCounter { get; set; }

  public Vector3 SpawnerPos { get; set; }

  public RoomBase RoomBase { get; set; }

  public bool HasEntityFlag(EntityFlag checkFlag)
  {
    if (this.EntitySht == null)
      return false;
    foreach (EntityFlag entityFlag in this.EntitySht.EntityFlag)
    {
      if (entityFlag != EntityFlag.Null && (checkFlag & entityFlag) != EntityFlag.Null)
        return true;
    }
    return false;
  }

  public bool HasEntityTag(EntityTag checkTag)
  {
    if (this.EntitySht == null)
      return false;
    foreach (EntityTag entityTag in this.EntitySht.EntityTag)
    {
      if (entityTag != EntityTag.Null && (checkTag & entityTag) != EntityTag.Null)
        return true;
    }
    return false;
  }

  public bool HasElementFlag(ElementFlag checkFlag)
  {
    if (this.EntitySht == null)
      return false;
    foreach (ElementFlag elementFlag in this.EntitySht.ElementFlag)
    {
      if (elementFlag != ElementFlag.Null && (checkFlag & elementFlag) != ElementFlag.Null)
        return true;
    }
    return false;
  }

  public void ActivitySelf()
  {
    if (!(bool) (UnityEngine.Object) this.beObject)
      return;
    this.beObject.CustomActive(true);
  }

  public void HideSelf()
  {
    if (!(bool) (UnityEngine.Object) this.beObject)
      return;
    this.beObject.CustomActive(false);
  }

  public void SetPositionAndRotation(Vector3 pos, Quaternion rot)
  {
    this.beObject.transform.SetPositionAndRotation(pos, rot);
  }

  public void SetPosition(Vector3 pos) => this.beObject.transform.position = pos;

  public void SetLocalScale(Vector3 scale) => this.beObject.transform.localScale = scale;

  public void SetRotation(Quaternion rot) => this.beObject.transform.rotation = rot;

  public void SetTarget(GameObject target) => this.beObject.Target = target;

  public void SetBeUnitRoomState(RoomBase room, bool visible)
  {
    visible = visible && this.RoomBase == room;
    Singleton<EffectManager>.instance.ShowOrHideFollowTargetEffects((BeUnit) this, visible);
    this.beObject.Visible = visible;
    this.LocalTimeScale = visible ? 1f : 0.0f;
    if (visible)
      return;
    switch (this.OriginalCreator)
    {
      case AlliedUnit _:
      case EnemyUnit _:
      case SummonedUnit _:
      case InteractiveUnit _:
        this.SetDestroyed();
        break;
    }
  }

  public void SaveTpsData() => this._eventTriggerBase?.RefreshCache();

  public override void SelfRelease()
  {
    base.SelfRelease();
    ((IReference) this).Release();
  }

  public void Clear()
  {
    this.DisposeEvent();
    this.SnapShot?.Recycle();
    this.SnapShot = (BeUnitSnapShot) null;
    this.beObject = (EntityObject) null;
    this.EntityMetaInfo?.Recycle();
    this.EntityMetaInfo = (EntityMetaInfo) null;
    this.Composer = (IEntityComposer) null;
    this.Userdata = (object) null;
    this.linkInteractiveUnit = (InteractiveUnit) null;
    this.targetGameObject = (GameObject) null;
    this.itemID = 0;
    this.EntitySht = (EntitySht) null;
    this.TotalDurationTime = 0;
    this._updateFlag = EntityUpdateFlag.None;
    this.specialEndPoint = Vector3.zero;
    this.initPolygonCollider = false;
    this.AudioTriggerID = 0;
    this.AudioTriggerIndex = 0;
    this.EntityComposer = (IEntityComposer) null;
    this.CurDurationTimer = 0.0f;
    this.PauseDurationTimer = false;
    this._elementFlag = ElementFlag.Null;
    this.SharedDestParamsArray = (SharedParamsArray) null;
    this.SpawnerObjCounter = (ICounter) null;
    this.SpawnerPos = Vector3.zero;
    this.RoomBase = (RoomBase) null;
    this.AllSkill = (HashSet<int>) null;
    this.SkillAttr = (SkillAttr) null;
    this.SuccessCallBack = (CreateBeObjectSuccessCallback) null;
    this.CanBeHurt = false;
    this.Camp = CampType.Null;
    this.m_BeUnitCamp = BeUnitCamp.None;
    this.StateMachine = (StateMachineBase) null;
    this.ComMult = 1f;
    this.SkillMult = 1f;
    if (this.SkillFlagGroup != null)
    {
      IHashSetPool<ISkillFlag>.Release(this.SkillFlagGroup);
      this.SkillFlagGroup = (HashSet<ISkillFlag>) null;
    }
    this.LFlag = StateFlag.NUll;
    this.BFlag = StateFlag.NUll;
    IDictionaryPool<StateFlag, int>.Release(this.BTagFlag);
    this.BTagFlag = (Dictionary<StateFlag, int>) null;
    this.ImmuneFlag.Clear();
    this.Attr = (IBeUnitAttr) null;
    this.excelID = 0;
    this.uid = 0;
    this.BornPos = Vector3.zero;
    this.BornQuaternion = Quaternion.identity;
    this.needDestroy = false;
    this.LifeFlag = UnitStateFlag.None;
    this.IgnoreGlobalTimeScale = false;
    this.OriginalCreator = (BeUnit) null;
    this._realElapsedTime = 0;
    this._durationTime = 0;
    this._updateInterval = new int?();
    this._eventTriggerBase?.Release();
    this._eventTriggerBase = (EntityEventTriggerBase) null;
    this.m_EventArgs = (EntityEventArgsHelper) null;
    this.m_SubTriggerEventArgs = (EntityEventArgsHelper) null;
    this._lastIntervalTimer = 0.0f;
    if (this._effectGOList != null)
    {
      IPool<EffectData>.Release(this._effectGOList);
      this._effectGOList = (List<EffectData>) null;
    }
    this._interactCDTimer = 0.0f;
    if (this._delayDestroyTaskList == null)
      return;
    this._delayDestroyTaskList.Clear();
    CollectionPool<List<EntityUnit.DelayDestroy>, EntityUnit.DelayDestroy>.Release(this._delayDestroyTaskList);
    this._delayDestroyTaskList = (List<EntityUnit.DelayDestroy>) null;
  }

  public BeUnitSnapShot SnapShot { get; set; }

  public BeUnit GetOwner => this.OriginalCreator;

  public int GetExcelID => this.excelID;

  public class DelayDestroy : IReference
  {
    public float Time { get; set; }

    public DestroyType Type { get; set; }

    public int EffectIDValue { get; set; }

    public void Clear()
    {
      this.Time = 0.0f;
      this.EffectIDValue = 0;
    }
  }
}
