// Decompiled with JetBrains decompiler
// Type: ImplTaskIntercept
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
public class ImplTaskIntercept : 
  ITaskInteractionLogic,
  IDynamicReference,
  IDynamicCopy<ITaskInteractionLogic>,
  IReference
{
  public SharedPInt TimeMs;
  public SharedPVector2 OffsetArrow;
  [FormerlySerializedAs("OffsetArrowLerpTime")]
  public SharedPFloat OffsetArrowLerpSpeed;
  public SharedPInt CompleteEventDispatchIntervalMs;
  public TextDestroyType destroyType = TextDestroyType.QuestEntityUniversalEvent1;
  private float curProgress;
  private bool playerInArea;
  private HashSet<BeUnit> enemiesInArea = new HashSet<BeUnit>();
  private Dictionary<BeUnit, Action> enemyDeathHandlers = new Dictionary<BeUnit, Action>();
  private float lastBroadcastProgress;
  private int lastProgressColorState;
  private Action onDone;
  private float lastProgressForEventCheck;
  private ITextDestroyHandler _destroyHandler;
  public SharedPFloat modifyStayTime;
  public TriggerAndRegisterTriggerEventComponent trigger;
  public MapUIGuidComponent mapUiGuid;
  public ImplTaskIntercept.Effect effPlayerComplete;
  public ImplTaskIntercept.Effect effEnemyComplete;
  public ImplTaskIntercept.Effect effPlayerOcc;
  public ImplTaskIntercept.Effect effEnemyOcc;
  public ImplTaskIntercept.Effect effUnOcc;
  private long lastTickTimeStamp;
  private CoroutineHandle completeEventTimer;
  private bool lastCompleteState;
  private bool isPlayerCompleteState;
  private bool hasReachedPlayerComplete;
  private bool hasReachedEnemyComplete;
  private bool complete;
  private Action DispatchProgressInfo;
  private Action<bool> DispatchEnterOccupyAreaInfo;
  private TaskInteractionComponent m_Com;
  private CoroutineHandle timer;
  private const float TICK_TIME = 100f;
  private CommonEntityData effPlayerCompleteInst;
  private CommonEntityData effEnemyCompleteInst;
  private CommonEntityData effPlayerOccInst;
  private CommonEntityData effEnemyOccInst;
  private CommonEntityData effUnOccInst;

  public void SafeSetReferenceID(int uid)
  {
    this.TimeMs?.SafeSetReferenceID(uid);
    this.OffsetArrow?.SafeSetReferenceID(uid);
    this.modifyStayTime?.SafeSetReferenceID(uid);
    this.OffsetArrowLerpSpeed?.SafeSetReferenceID(uid);
    this.CompleteEventDispatchIntervalMs?.SafeSetReferenceID(uid);
    if (this.trigger != null)
    {
      this.trigger.UID = uid;
      this.trigger?.OnAwake(uid);
    }
    if (this.mapUiGuid == null)
      return;
    this.mapUiGuid.UID = uid;
    this.mapUiGuid?.OnAwake(uid);
  }

  public ITaskInteractionLogic Copy()
  {
    ImplTaskIntercept implTaskIntercept = ReferencePool.Acquire<ImplTaskIntercept>();
    implTaskIntercept.TimeMs = this.TimeMs?.Copy();
    implTaskIntercept.OffsetArrow = this.OffsetArrow?.Copy();
    implTaskIntercept.modifyStayTime = this.modifyStayTime?.Copy();
    implTaskIntercept.OffsetArrowLerpSpeed = this.OffsetArrowLerpSpeed?.Copy();
    implTaskIntercept.CompleteEventDispatchIntervalMs = this.CompleteEventDispatchIntervalMs?.Copy();
    implTaskIntercept.destroyType = this.destroyType;
    implTaskIntercept.trigger = (TriggerAndRegisterTriggerEventComponent) this.trigger?.Copy();
    implTaskIntercept.mapUiGuid = (MapUIGuidComponent) this.mapUiGuid?.Copy();
    implTaskIntercept.effPlayerComplete.effectId = this.effPlayerComplete.effectId?.Copy();
    implTaskIntercept.effPlayerComplete.offset = this.effPlayerComplete.offset?.Copy();
    implTaskIntercept.effPlayerComplete.scale = this.effPlayerComplete.scale?.Copy();
    implTaskIntercept.effEnemyComplete.effectId = this.effEnemyComplete.effectId?.Copy();
    implTaskIntercept.effEnemyComplete.offset = this.effEnemyComplete.offset?.Copy();
    implTaskIntercept.effEnemyComplete.scale = this.effEnemyComplete.scale?.Copy();
    implTaskIntercept.effPlayerOcc.effectId = this.effPlayerOcc.effectId?.Copy();
    implTaskIntercept.effPlayerOcc.offset = this.effPlayerOcc.offset?.Copy();
    implTaskIntercept.effPlayerOcc.scale = this.effPlayerOcc.scale?.Copy();
    implTaskIntercept.effEnemyOcc.effectId = this.effEnemyOcc.effectId?.Copy();
    implTaskIntercept.effEnemyOcc.offset = this.effEnemyOcc.offset?.Copy();
    implTaskIntercept.effEnemyOcc.scale = this.effEnemyOcc.scale?.Copy();
    implTaskIntercept.effUnOcc.effectId = this.effUnOcc.effectId?.Copy();
    implTaskIntercept.effUnOcc.offset = this.effUnOcc.offset?.Copy();
    implTaskIntercept.effUnOcc.scale = this.effUnOcc.scale?.Copy();
    return (ITaskInteractionLogic) implTaskIntercept;
  }

  public void Clear()
  {
    SharedPInt timeMs = this.TimeMs;
    if (timeMs != null)
      ((IReference) timeMs).Release();
    SharedPVector2 offsetArrow = this.OffsetArrow;
    if (offsetArrow != null)
      ((IReference) offsetArrow).Release();
    SharedPFloat modifyStayTime = this.modifyStayTime;
    if (modifyStayTime != null)
      ((IReference) modifyStayTime).Release();
    SharedPFloat offsetArrowLerpSpeed = this.OffsetArrowLerpSpeed;
    if (offsetArrowLerpSpeed != null)
      ((IReference) offsetArrowLerpSpeed).Release();
    SharedPInt dispatchIntervalMs = this.CompleteEventDispatchIntervalMs;
    if (dispatchIntervalMs != null)
      ((IReference) dispatchIntervalMs).Release();
    TriggerAndRegisterTriggerEventComponent trigger = this.trigger;
    if (trigger != null)
      ((IReference) trigger).Release();
    MapUIGuidComponent mapUiGuid = this.mapUiGuid;
    if (mapUiGuid != null)
      ((IReference) mapUiGuid).Release();
    SharedPInt effectId1 = this.effPlayerComplete.effectId;
    if (effectId1 != null)
      ((IReference) effectId1).Release();
    SharedPVector3 offset1 = this.effPlayerComplete.offset;
    if (offset1 != null)
      ((IReference) offset1).Release();
    SharedPVector3 scale1 = this.effPlayerComplete.scale;
    if (scale1 != null)
      ((IReference) scale1).Release();
    SharedPInt effectId2 = this.effEnemyComplete.effectId;
    if (effectId2 != null)
      ((IReference) effectId2).Release();
    SharedPVector3 offset2 = this.effEnemyComplete.offset;
    if (offset2 != null)
      ((IReference) offset2).Release();
    SharedPVector3 scale2 = this.effEnemyComplete.scale;
    if (scale2 != null)
      ((IReference) scale2).Release();
    SharedPInt effectId3 = this.effPlayerOcc.effectId;
    if (effectId3 != null)
      ((IReference) effectId3).Release();
    SharedPVector3 offset3 = this.effPlayerOcc.offset;
    if (offset3 != null)
      ((IReference) offset3).Release();
    SharedPVector3 scale3 = this.effPlayerOcc.scale;
    if (scale3 != null)
      ((IReference) scale3).Release();
    SharedPInt effectId4 = this.effEnemyOcc.effectId;
    if (effectId4 != null)
      ((IReference) effectId4).Release();
    SharedPVector3 offset4 = this.effEnemyOcc.offset;
    if (offset4 != null)
      ((IReference) offset4).Release();
    SharedPVector3 scale4 = this.effEnemyOcc.scale;
    if (scale4 != null)
      ((IReference) scale4).Release();
    SharedPInt effectId5 = this.effUnOcc.effectId;
    if (effectId5 != null)
      ((IReference) effectId5).Release();
    SharedPVector3 offset5 = this.effUnOcc.offset;
    if (offset5 != null)
      ((IReference) offset5).Release();
    SharedPVector3 scale5 = this.effUnOcc.scale;
    if (scale5 == null)
      return;
    ((IReference) scale5).Release();
  }

  private void TryModifyStayTime()
  {
    if (this.modifyStayTime == null)
      return;
    this.curProgress += this.modifyStayTime.GetValue();
    if (this.TimeMs != null)
    {
      if ((double) this.curProgress > (double) this.TimeMs.Value)
        this.curProgress = (float) this.TimeMs.Value;
      else if ((double) this.curProgress < (double) -this.TimeMs.Value)
        this.curProgress = (float) -this.TimeMs.Value;
    }
    this.modifyStayTime.SetValue(0.0f);
  }

  private void Tick()
  {
    if (this.complete)
      return;
    bool flag1 = false;
    float num1 = 0.0f;
    bool flag2 = this.enemiesInArea.Count > 0;
    if (this.playerInArea & flag2)
    {
      if ((double) this.curProgress < 0.0)
      {
        flag1 = true;
        num1 = -1f;
      }
      else if ((double) this.curProgress > 0.0)
      {
        flag1 = true;
        num1 = 1f;
      }
    }
    else if (this.playerInArea)
    {
      flag1 = true;
      num1 = 1f;
    }
    else if (flag2)
    {
      flag1 = true;
      num1 = -1f;
    }
    else if (!this.playerInArea && !flag2 && this.TimeMs != null)
    {
      float num2 = (float) this.TimeMs.Value * 0.75f;
      if (this.hasReachedPlayerComplete && (double) this.curProgress >= (double) num2)
      {
        flag1 = true;
        num1 = 1f;
      }
      else if (this.hasReachedEnemyComplete && (double) this.curProgress <= -(double) num2)
      {
        flag1 = true;
        num1 = -1f;
      }
    }
    if (flag1)
    {
      if (this.lastTickTimeStamp == 0L)
      {
        this.curProgress += num1 * 100f * GameGlobalManager.GlobalTimeScale;
        this.lastTickTimeStamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
      }
      else
      {
        long timeMilliseconds = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        long num3 = timeMilliseconds - this.lastTickTimeStamp;
        this.curProgress += num1 * (float) num3 * GameGlobalManager.GlobalTimeScale;
        this.lastTickTimeStamp = timeMilliseconds;
      }
      if (this.TimeMs != null)
      {
        if ((double) this.curProgress > (double) this.TimeMs.Value)
          this.curProgress = (float) this.TimeMs.Value;
        else if ((double) this.curProgress < (double) -this.TimeMs.Value)
          this.curProgress = (float) -this.TimeMs.Value;
      }
    }
    else
      this.lastTickTimeStamp = 0L;
    this.TryModifyStayTime();
    if ((double) Math.Abs(this.curProgress - this.lastBroadcastProgress) > 0.1)
    {
      Action dispatchProgressInfo = this.DispatchProgressInfo;
      if (dispatchProgressInfo != null)
        dispatchProgressInfo();
      this.UpdateEffects();
      if (this.TimeMs != null && this.m_Com?.m_Entity != null)
      {
        int num4 = (double) this.curProgress >= 0.0 ? ((double) this.curProgress <= 0.0 ? 0 : 1) : -1;
        if (num4 != this.lastProgressColorState)
        {
          Color color;
          switch (num4)
          {
            case -1:
              color = Color.red;
              break;
            case 1:
              color = Color.blue;
              break;
            default:
              color = Color.white;
              break;
          }
          Opsive.Shared.Events.EventHandler.ExecuteEvent<Color>((object) this.m_Com.m_Entity, "MapGuidDominatorChange", color);
          this.lastProgressColorState = num4;
        }
      }
      if (this.TimeMs != null && (double) this.lastProgressForEventCheck <= (double) -this.TimeMs.Value && (double) this.curProgress > (double) -this.TimeMs.Value && this.m_Com != null)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Com.m_Entity, "EventTrriger_PlayerTryArchwing");
      this.lastBroadcastProgress = this.curProgress;
      this.lastProgressForEventCheck = this.curProgress;
    }
    if (this.TimeMs == null)
      return;
    bool isPlayerComplete = (double) this.curProgress >= (double) this.TimeMs.Value;
    bool flag3 = (double) this.curProgress <= (double) -this.TimeMs.Value;
    bool flag4 = isPlayerComplete | flag3;
    if (isPlayerComplete)
      this.hasReachedPlayerComplete = true;
    if (flag3)
      this.hasReachedEnemyComplete = true;
    if (((flag4 != this.lastCompleteState ? 1 : 0) | (!flag4 || !this.lastCompleteState ? (false ? 1 : 0) : (isPlayerComplete != this.isPlayerCompleteState ? 1 : 0))) == 0)
      return;
    if (flag4)
    {
      this.StartCompleteEventDispatch(isPlayerComplete);
      this.isPlayerCompleteState = isPlayerComplete;
      if (this.m_Com != null)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Com.m_Entity, "MapGuidCaptureFinish", this.isPlayerCompleteState);
    }
    else
      this.StopCompleteEventDispatch();
    this.lastCompleteState = flag4;
  }

  private void UpdateEffects()
  {
    if ((UnityEngine.Object) this.m_Com?.m_EntityObj == (UnityEngine.Object) null)
      return;
    Vector3 position = this.m_Com.m_EntityObj.transform.position;
    Quaternion rotation = this.m_Com.m_EntityObj.transform.rotation;
    float num = 0.0f;
    if (this.TimeMs != null && this.TimeMs.Value > 0)
      num = (float) ((double) this.curProgress / (double) this.TimeMs.Value * 100.0);
    if ((double) num >= 100.0)
    {
      this.ShowEffect(this.effPlayerComplete, ref this.effPlayerCompleteInst, position, rotation, true);
      this.HideEffect(this.effEnemyComplete, ref this.effEnemyCompleteInst);
      this.HideEffect(this.effPlayerOcc, ref this.effPlayerOccInst);
      this.HideEffect(this.effEnemyOcc, ref this.effEnemyOccInst);
      this.HideEffect(this.effUnOcc, ref this.effUnOccInst);
    }
    else if ((double) num <= -100.0)
    {
      this.ShowEffect(this.effEnemyComplete, ref this.effEnemyCompleteInst, position, rotation, true);
      this.HideEffect(this.effPlayerComplete, ref this.effPlayerCompleteInst);
      this.HideEffect(this.effPlayerOcc, ref this.effPlayerOccInst);
      this.HideEffect(this.effEnemyOcc, ref this.effEnemyOccInst);
      this.HideEffect(this.effUnOcc, ref this.effUnOccInst);
    }
    else if ((double) num > 0.0)
    {
      this.ShowEffect(this.effPlayerOcc, ref this.effPlayerOccInst, position, rotation, true);
      this.HideEffect(this.effPlayerComplete, ref this.effPlayerCompleteInst);
      this.HideEffect(this.effEnemyComplete, ref this.effEnemyCompleteInst);
      this.HideEffect(this.effEnemyOcc, ref this.effEnemyOccInst);
      this.HideEffect(this.effUnOcc, ref this.effUnOccInst);
    }
    else if ((double) num < 0.0)
    {
      this.ShowEffect(this.effEnemyOcc, ref this.effEnemyOccInst, position, rotation, true);
      this.HideEffect(this.effPlayerComplete, ref this.effPlayerCompleteInst);
      this.HideEffect(this.effEnemyComplete, ref this.effEnemyCompleteInst);
      this.HideEffect(this.effPlayerOcc, ref this.effPlayerOccInst);
      this.HideEffect(this.effUnOcc, ref this.effUnOccInst);
    }
    else
    {
      this.ShowEffect(this.effUnOcc, ref this.effUnOccInst, position, rotation, true);
      this.HideEffect(this.effPlayerComplete, ref this.effPlayerCompleteInst);
      this.HideEffect(this.effEnemyComplete, ref this.effEnemyCompleteInst);
      this.HideEffect(this.effPlayerOcc, ref this.effPlayerOccInst);
      this.HideEffect(this.effEnemyOcc, ref this.effEnemyOccInst);
    }
  }

  private void ShowEffect(
    ImplTaskIntercept.Effect effect,
    ref CommonEntityData effectInst,
    Vector3 pos,
    Quaternion rot,
    bool active)
  {
    if (effectInst == null)
    {
      effectInst = this.m_Com.ShowCommonEntity(effect.effectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node1Effect =>
      {
        node1Effect.CachedTransform.position = pos + effect.offset.Value;
        node1Effect.transform.SetScale(effect.scale.Value, false);
        node1Effect.gameObject.CustomActive(active);
        node1Effect.CachedTransform.rotation = rot;
      }));
    }
    else
    {
      if (!((UnityEngine.Object) effectInst.BeObject != (UnityEngine.Object) null))
        return;
      effectInst.BeObject.CachedTransform.position = pos + effect.offset.Value;
      effectInst.BeObject.gameObject.CustomActive(active);
      effectInst.BeObject.CachedTransform.rotation = rot;
    }
  }

  private void HideEffect(ImplTaskIntercept.Effect effect, ref CommonEntityData effectInst)
  {
    if (effectInst == null || !((UnityEngine.Object) effectInst.BeObject != (UnityEngine.Object) null))
      return;
    effectInst.BeObject.gameObject.CustomActive(false);
  }

  private void StartCompleteEventDispatch(bool isPlayerComplete)
  {
    if (this.completeEventTimer.IsValid)
      Timing.KillCoroutines(this.completeEventTimer);
    if (this.CompleteEventDispatchIntervalMs == null || this.CompleteEventDispatchIntervalMs.Value <= 0 || this.TimeMs == null)
      return;
    this.completeEventTimer = Timing.CallPeriodically((float) int.MaxValue, (float) this.CompleteEventDispatchIntervalMs.Value / 1000f, (Action) (() =>
    {
      if (this.m_Com?.m_Entity == null || this.TimeMs == null)
        return;
      if ((double) this.curProgress >= (double) this.TimeMs.Value)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Com.m_Entity, "EventTrriger_PlayerArchwingComplete");
      }
      else
      {
        if ((double) this.curProgress > (double) -this.TimeMs.Value)
          return;
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Com.m_Entity, "EventTrriger_EnemyArchwingComplete");
      }
    }), (GameObject) null, MEC.Segment.LateUpdate);
  }

  private void StopCompleteEventDispatch()
  {
    if (!this.completeEventTimer.IsValid)
      return;
    Timing.KillCoroutines(this.completeEventTimer);
  }

  public void OnAwake(int uid) => this.SafeSetReferenceID(uid);

  public bool OnEnter(TaskInteractionComponent com)
  {
    this.m_Com = com;
    this.complete = false;
    this.curProgress = 0.0f;
    this.playerInArea = false;
    this.enemiesInArea.Clear();
    this.enemyDeathHandlers.Clear();
    this.lastProgressForEventCheck = 0.0f;
    this.lastProgressColorState = 0;
    this.lastCompleteState = false;
    this.isPlayerCompleteState = false;
    this.hasReachedPlayerComplete = false;
    this.hasReachedEnemyComplete = false;
    this.StopCompleteEventDispatch();
    this.trigger?.OnEnter();
    this.mapUiGuid?.OnEnter();
    if (this._destroyHandler == null)
      this._destroyHandler = (ITextDestroyHandler) new TextDestroyHandler();
    this._destroyHandler.RegisterDestroyEvents(this.destroyType, this.m_Com.m_Entity, this.m_Com.m_EntityGO);
    this._destroyHandler.OnAnyTriggerEvent += new Action(this.ComponentDisable);
    this.lastTickTimeStamp = 0L;
    this.DispatchProgressInfo = (Action) (() =>
    {
      if (this.TimeMs == null || com?.m_Entity == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<float, int>((object) com.m_Entity, "MapGuidProgressUpdate", MathF.Abs(this.curProgress), this.TimeMs.Value);
    });
    this.DispatchEnterOccupyAreaInfo = (Action<bool>) (b =>
    {
      if (this.mapUiGuid != null)
      {
        UIArrowGuid uiGuid = this.mapUiGuid._uiGuid;
        int num1 = b ? 1 : 0;
        SharedPVector2 offsetArrow = this.OffsetArrow;
        Vector2 vector2 = offsetArrow != null ? offsetArrow.Value : Vector2.zero;
        SharedPFloat offsetArrowLerpSpeed = this.OffsetArrowLerpSpeed;
        double num2 = offsetArrowLerpSpeed != null ? (double) offsetArrowLerpSpeed.Value : 0.0;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, Vector2, float>((object) uiGuid, "PlayerEnterOccupyArea", num1 != 0, vector2, (float) num2);
      }
      if (this.mapUiGuid == null)
        return;
      if (b)
        Singleton<UIGuidManager>.instance.HideAllGuidExcept(this.mapUiGuid._uiGuid, (HideArrowReason) new HideArrowReasonByOccupyArea()
        {
          EntityExcelId = com.m_Entity.ExcelID
        });
      else
        Singleton<UIGuidManager>.instance.ShowArrowByCond((Func<UIArrowGuid, bool>) (arrow => arrow != this.mapUiGuid._uiGuid && arrow._hideReason is HideArrowReasonByOccupyArea hideReason2 && hideReason2.EntityExcelId == com.m_Entity.ExcelID));
    });
    this.onDone = (Action) (() => { });
    if (this.effUnOccInst == null)
      this.effUnOccInst = com.ShowCommonEntity(this.effUnOcc.effectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node1Effect =>
      {
        node1Effect.CachedTransform.position = com.m_EntityObj.transform.position + this.effUnOcc.offset.Value;
        node1Effect.transform.SetScale(this.effUnOcc.scale.Value, false);
        node1Effect.gameObject.CustomActive(true);
        node1Effect.CachedTransform.rotation = com.m_EntityObj.transform.rotation;
      }));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) com.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) com.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Collider>((object) com.m_EntityGO, "OnEntityTriggerEnter", new Action<Collider>(this.OnEntityTriggerEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Collider>((object) com.m_EntityGO, "OnEntityTriggerExit", new Action<Collider>(this.OnEntityTriggerExit));
    Timing.KillCoroutines(this.timer);
    this.timer = Timing.CallPeriodically((float) int.MaxValue, 0.1f, new Action(this.Tick), (GameObject) null, MEC.Segment.LateUpdate);
    return true;
  }

  public bool OnExit(TaskInteractionComponent com)
  {
    this.ComponentDisable();
    this.m_Com = (TaskInteractionComponent) null;
    return true;
  }

  private void ComponentDisable()
  {
    if (this.complete)
      return;
    this.complete = true;
    Timing.KillCoroutines(this.timer);
    this.StopCompleteEventDispatch();
    this.onDone = (Action) null;
    Singleton<UIGuidManager>.instance.ShowArrowByCond((Func<UIArrowGuid, bool>) (arrow => arrow != this.mapUiGuid._uiGuid && arrow._hideReason is HideArrowReasonByOccupyArea hideReason && hideReason.EntityExcelId == this.m_Com.m_Entity.ExcelID));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_Com.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_Com.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider>((object) this.m_Com.m_EntityGO, "OnEntityTriggerEnter", new Action<Collider>(this.OnEntityTriggerEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider>((object) this.m_Com.m_EntityGO, "OnEntityTriggerExit", new Action<Collider>(this.OnEntityTriggerExit));
    this.HideAllEffects();
    foreach (KeyValuePair<BeUnit, Action> enemyDeathHandler in this.enemyDeathHandlers)
    {
      if (enemyDeathHandler.Key != null)
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) enemyDeathHandler.Key, "OnDeath", enemyDeathHandler.Value);
    }
    this.enemyDeathHandlers.Clear();
    this.enemiesInArea.Clear();
    this.trigger?.OnExit();
    this.mapUiGuid?.OnExit();
    this.RemoveEvent();
  }

  private void RemoveEvent()
  {
    if (this._destroyHandler == null)
      return;
    this._destroyHandler.UnregisterDestroyEvents(this.destroyType, this.m_Com.m_Entity, this.m_Com.m_EntityGO);
    this._destroyHandler.OnAnyTriggerEvent -= new Action(this.ComponentDisable);
    this._destroyHandler = (ITextDestroyHandler) null;
  }

  private void HideAllEffects()
  {
    if (this.effPlayerCompleteInst != null && (UnityEngine.Object) this.effPlayerCompleteInst.BeObject != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity((BaseObject) this.effPlayerCompleteInst.BeObject);
      this.effPlayerCompleteInst = (CommonEntityData) null;
    }
    if (this.effEnemyCompleteInst != null && (UnityEngine.Object) this.effEnemyCompleteInst.BeObject != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity((BaseObject) this.effEnemyCompleteInst.BeObject);
      this.effEnemyCompleteInst = (CommonEntityData) null;
    }
    if (this.effPlayerOccInst != null && (UnityEngine.Object) this.effPlayerOccInst.BeObject != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity((BaseObject) this.effPlayerOccInst.BeObject);
      this.effPlayerOccInst = (CommonEntityData) null;
    }
    if (this.effEnemyOccInst != null && (UnityEngine.Object) this.effEnemyOccInst.BeObject != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity((BaseObject) this.effEnemyOccInst.BeObject);
      this.effEnemyOccInst = (CommonEntityData) null;
    }
    if (this.effUnOccInst == null || !((UnityEngine.Object) this.effUnOccInst.BeObject != (UnityEngine.Object) null))
      return;
    EntityExtension.HideCommonEntity((BaseObject) this.effUnOccInst.BeObject);
    this.effUnOccInst = (CommonEntityData) null;
  }

  private void OnCharacterEnter(CharacterObject characterObject)
  {
    this.playerInArea = true;
    this.lastTickTimeStamp = 0L;
    this.UpdateEffects();
    this.DispatchEnterOccupyAreaInfo(true);
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    this.playerInArea = false;
    this.lastTickTimeStamp = 0L;
    this.UpdateEffects();
    this.DispatchEnterOccupyAreaInfo(false);
  }

  private void OnEntityTriggerEnter(Collider other)
  {
    BeObject objectByCollider = other.TryGetBeObjectByCollider();
    if ((UnityEngine.Object) objectByCollider == (UnityEngine.Object) null || objectByCollider.beUnit == null)
      return;
    BeUnit beUnit = objectByCollider.beUnit;
    if (beUnit is CharacterUnit || beUnit.IsDead || beUnit.isDestroyed || !(beUnit is EnemyUnit) || !this.enemiesInArea.Add(beUnit))
      return;
    Action action = (Action) (() => this.OnEnemyDeath(beUnit));
    this.enemyDeathHandlers[beUnit] = action;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) beUnit, "OnDeath", action);
    this.lastTickTimeStamp = 0L;
    this.UpdateEffects();
  }

  private void OnEntityTriggerExit(Collider other)
  {
    BeObject objectByCollider = other.TryGetBeObjectByCollider();
    if ((UnityEngine.Object) objectByCollider == (UnityEngine.Object) null || objectByCollider.beUnit == null)
      return;
    BeUnit beUnit = objectByCollider.beUnit;
    switch (beUnit)
    {
      case EnemyUnit _:
        if (!this.enemiesInArea.Remove(beUnit))
          break;
        Action action;
        if (this.enemyDeathHandlers.TryGetValue(beUnit, out action))
        {
          Opsive.Shared.Events.EventHandler.UnregisterEvent((object) beUnit, "OnDeath", action);
          this.enemyDeathHandlers.Remove(beUnit);
        }
        this.lastTickTimeStamp = 0L;
        this.UpdateEffects();
        break;
    }
  }

  private void OnEnemyDeath(BeUnit beUnit)
  {
    if (!this.enemiesInArea.Remove(beUnit))
      return;
    Action action;
    if (this.enemyDeathHandlers.TryGetValue(beUnit, out action))
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) beUnit, "OnDeath", action);
      this.enemyDeathHandlers.Remove(beUnit);
    }
    this.lastTickTimeStamp = 0L;
    this.UpdateEffects();
  }

  [Serializable]
  public struct Effect
  {
    public SharedPInt effectId;
    public SharedPVector3 offset;
    public SharedPVector3 scale;
  }
}
