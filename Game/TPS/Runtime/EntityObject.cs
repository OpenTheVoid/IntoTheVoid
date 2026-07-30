// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityObject : BeObject
{
  public Collider PhysicalCollider;
  public Collider TriggerCollider;
  private int _eventExcelID;
  private EntityEventTriggerBase _eventTriggerBase;
  private Dictionary<string, EntityObjectEventHandlerBase> m_RegisteredEventHandlers;
  private static readonly HashSet<EntityObject> _activeUnits = new HashSet<EntityObject>();
  private static bool _globalEventsRegistered = false;
  private bool _isRegistered;

  public override ScriptableObject objectAsset { get; }

  public EntityUnit beUnit
  {
    get => (EntityUnit) base.beUnit;
    set => base.beUnit = (BeUnit) value;
  }

  public bool showInMap { get; set; }

  public bool showInMaxMap { get; set; }

  public bool showInCityPoint { get; set; }

  public float maxShowDistance { get; set; }

  public bool canLockAttackByChara { get; set; }

  public float delayDestroyTime { get; set; }

  protected internal override void OnInitComponent(object userData)
  {
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    if ((UnityEngine.Object) this.TriggerCollider != (UnityEngine.Object) null)
      this.TriggerCollider.enabled = true;
    this.delayDestroyTime = 0.0f;
    this.beUnit = userData as EntityUnit;
    this.beUnit.beObject = this;
    this.transform.SetPositionAndRotation(this.beUnit.BornPos, this.beUnit.BornQuaternion);
    this.beUnit.ComposerOnCreate();
  }

  protected override void InitNormalHurtBox()
  {
  }

  protected internal override void OnShowNextFrame(object userData)
  {
    base.OnShowNextFrame(userData);
    if (this.beUnit == null || this.beUnit.isDestroyed)
      return;
    this.beUnit.OnCreate();
    this.beUnit.OnShowCallBack((BeObject) this);
    this.beUnit.OnCreateAfter();
    this.InternalSetVisible(true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityObject>("OnEntityShow", this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("OnEntityCreateFinished", this.beUnit.ExcelID);
  }

  public override void OnObjectCreate() => this.canLockAttackByChara = false;

  public override void OnObjectRecycle()
  {
    if (this.beUnit == null)
      return;
    EntityExtension.HideEntityWithLoading(this.beUnit.UID);
    this.beUnit = (EntityUnit) null;
  }

  protected override void OnDestroy()
  {
    this.UnRegisterEvent();
    base.OnDestroy();
  }

  protected override void FindPoint()
  {
  }

  protected override void FindComponent()
  {
  }

  protected override void FindHurtBoxComponent()
  {
  }

  public override Vector3 GetPointPos(TPSData.PointType pointType) => this.transform.position;

  public override GameObject GetPointGameObject(TPSData.PointType pointType) => this.gameObject;

  public override bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit result,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    LogManager.LogError("未实现");
    return false;
  }

  protected override void InitPositionBuffer()
  {
  }

  protected override void UpdatePositionBuffer(float timer)
  {
  }

  public void RegisterEvent(EntityEventTriggerBase eventTriggerBase)
  {
    if (this._eventExcelID == this.beUnit.ExcelID)
      return;
    this._eventTriggerBase = eventTriggerBase;
    this._eventExcelID = this.beUnit.ExcelID;
    if (this.m_RegisteredEventHandlers == null)
      this.m_RegisteredEventHandlers = IDictionaryPool<string, EntityObjectEventHandlerBase>.Get();
    this.m_RegisteredEventHandlers.Clear();
    for (int index = 0; index < EntityEventTriggerBase.EntityTriggerTypeCount; ++index)
    {
      int iType = index;
      if (this._eventTriggerBase.ContainsTrigger(this._eventExcelID, iType))
      {
        EntityTriggerType entityTriggerType = (EntityTriggerType) iType;
        string key;
        if (EntityTools.NoArgsEventsDictionary.TryGetValue(entityTriggerType, out key))
        {
          EntityObjectNoArgsEventHandler argsEventHandler = EntityObjectEventManager.Instance.AcquireNoArgsHandler(this, entityTriggerType);
          this.m_RegisteredEventHandlers[key] = (EntityObjectEventHandlerBase) argsEventHandler;
          argsEventHandler.Register();
        }
        else if (EntityTools.IsCollisionEventType(entityTriggerType))
        {
          EntityObjectColliderEventHandler colliderEventHandler = EntityObjectEventManager.Instance.AcquireColliderHandler(this, entityTriggerType);
          this.m_RegisteredEventHandlers[EntityTools.GetEventName(entityTriggerType)] = (EntityObjectEventHandlerBase) colliderEventHandler;
          colliderEventHandler.Register();
        }
        else if (EntityTools.IsDrop(entityTriggerType))
        {
          EntityObjectDropEventHandler dropEventHandler = EntityObjectEventManager.Instance.AcquireDropHandler(this, entityTriggerType);
          this.m_RegisteredEventHandlers[EntityTools.GetEventName(entityTriggerType)] = (EntityObjectEventHandlerBase) dropEventHandler;
          dropEventHandler.Register();
        }
        else if (EntityTools.IsCharacterEventType(entityTriggerType))
        {
          EntityObjectCharacterEventHandler characterEventHandler = EntityObjectEventManager.Instance.AcquireCharacterHandler(this, entityTriggerType);
          this.m_RegisteredEventHandlers[EntityTools.GetEventName(entityTriggerType)] = (EntityObjectEventHandlerBase) characterEventHandler;
          characterEventHandler.Register();
        }
        else if (entityTriggerType == EntityTriggerType.OnInteractBefore || entityTriggerType == EntityTriggerType.OnInteract)
        {
          EntityObjectInteractEventHandler interactEventHandler = EntityObjectEventManager.Instance.AcquireInteractHandler(this, entityTriggerType);
          this.m_RegisteredEventHandlers["OnEntityInteractEvent"] = (EntityObjectEventHandlerBase) interactEventHandler;
          interactEventHandler.Register();
        }
        else if (entityTriggerType == EntityTriggerType.CalculateGiveDamageAfter || entityTriggerType == EntityTriggerType.OnHitOtherAfter)
        {
          EntityObjectDamageEventHandler damageEventHandler = EntityObjectEventManager.Instance.AcquireDamageHandler(this, entityTriggerType);
          this.m_RegisteredEventHandlers[EntityTools.GetEventName(entityTriggerType)] = (EntityObjectEventHandlerBase) damageEventHandler;
          damageEventHandler.Register();
        }
        else if (entityTriggerType <= EntityTriggerType.OnDestory)
        {
          if ((uint) entityTriggerType <= 1U || entityTriggerType == EntityTriggerType.OnDestory)
            ;
        }
        else if (entityTriggerType != EntityTriggerType.EntityEventTrigger)
          ;
      }
    }
    EntityObjectNoArgsEventHandler argsEventHandler1 = EntityObjectEventManager.Instance.AcquireNoArgsHandler(this, EntityTriggerType.OnDestory);
    this.m_RegisteredEventHandlers["OnEntityDestroySelf"] = (EntityObjectEventHandlerBase) argsEventHandler1;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.gameObject, "OnEntityDestroySelf", new Action(argsEventHandler1.Handle));
    if (this._isRegistered)
      return;
    EntityObject._activeUnits.Add(this);
    this._isRegistered = true;
    if (EntityObject._globalEventsRegistered)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent("StopBeUnitAudio", new Action(EntityObject.OnGlobalStopAudio));
    EntityObject._globalEventsRegistered = true;
  }

  private static void OnGlobalStopAudio()
  {
    foreach (EntityObject activeUnit in EntityObject._activeUnits)
      activeUnit.StopAudio();
  }

  public void UnRegisterEvent()
  {
    if (this._eventTriggerBase == null)
      return;
    if (this.m_RegisteredEventHandlers != null)
    {
      foreach (KeyValuePair<string, EntityObjectEventHandlerBase> registeredEventHandler in this.m_RegisteredEventHandlers)
      {
        string key = registeredEventHandler.Key;
        EntityObjectEventHandlerBase handler = registeredEventHandler.Value;
        handler.Unregister();
        EntityObjectEventManager.Instance.ReleaseHandler((IEntityObjectEventHandler) handler);
      }
      IDictionaryPool<string, EntityObjectEventHandlerBase>.Release(this.m_RegisteredEventHandlers);
      this.m_RegisteredEventHandlers = (Dictionary<string, EntityObjectEventHandlerBase>) null;
    }
    this._eventTriggerBase = (EntityEventTriggerBase) null;
    if (!this._isRegistered)
      return;
    EntityObject._activeUnits.Remove(this);
    this._isRegistered = false;
    if (EntityObject._activeUnits.Count != 0 || !EntityObject._globalEventsRegistered)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent("StopBeUnitAudio", new Action(EntityObject.OnGlobalStopAudio));
    EntityObject._globalEventsRegistered = false;
  }

  public bool CheckEntityUnit() => this.beUnit == null || this.beUnit.Invalid();

  private void StopAudio()
  {
    if (this.CheckEntityUnit() || !((UnityEngine.Object) this != (UnityEngine.Object) null))
      return;
    Singleton<AudioManager>.instance.PlayVoice("Stop_allexceptmusic", this.gameObject);
  }
}
