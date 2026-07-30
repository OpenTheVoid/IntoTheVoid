// Decompiled with JetBrains decompiler
// Type: ImplTaskStayTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Quest;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
public class ImplTaskStayTime : 
  ITaskInteractionLogic,
  IDynamicReference,
  IDynamicCopy<ITaskInteractionLogic>,
  IReference
{
  public SharedPInt TimeMs;
  public SharedPVector2 OffsetArrow;
  [FormerlySerializedAs("OffsetArrowLerpTime")]
  public SharedPFloat OffsetArrowLerpSpeed;
  private float curStayTime;
  private bool pause = true;
  private float lastBroadcastStayTime;
  private Action onDone;
  public SharedPFloat modifyStayTime;
  public TriggerAndRegisterTriggerEventComponent trigger;
  public MapUIGuidComponent mapUiGuid;
  public ImplTaskStayTime.Effect effOcc;
  public ImplTaskStayTime.Effect effUnOcc;
  private long lastTickTimeStamp;
  private bool complete;
  private Action DispatchProgressInfo;
  private Action<bool> DispatchEnterOccupyAreaInfo;
  private TaskInteractionComponent m_Com;
  private CoroutineHandle timer;
  private const float TICK_TIME = 100f;
  private CommonEntityData effOccInst;
  private CommonEntityData effUnOccInst;

  public void SafeSetReferenceID(int uid)
  {
    this.TimeMs?.SafeSetReferenceID(uid);
    this.OffsetArrow?.SafeSetReferenceID(uid);
    this.modifyStayTime?.SafeSetReferenceID(uid);
    this.OffsetArrowLerpSpeed?.SafeSetReferenceID(uid);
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
    ImplTaskStayTime implTaskStayTime = ReferencePool.Acquire<ImplTaskStayTime>();
    implTaskStayTime.TimeMs = this.TimeMs?.Copy();
    implTaskStayTime.OffsetArrow = this.OffsetArrow?.Copy();
    implTaskStayTime.modifyStayTime = this.modifyStayTime?.Copy();
    implTaskStayTime.OffsetArrowLerpSpeed = this.OffsetArrowLerpSpeed?.Copy();
    implTaskStayTime.trigger = (TriggerAndRegisterTriggerEventComponent) this.trigger?.Copy();
    implTaskStayTime.mapUiGuid = (MapUIGuidComponent) this.mapUiGuid?.Copy();
    implTaskStayTime.effOcc.effectId = this.effOcc.effectId?.Copy();
    implTaskStayTime.effOcc.offset = this.effOcc.offset?.Copy();
    implTaskStayTime.effOcc.scale = this.effOcc.scale?.Copy();
    implTaskStayTime.effUnOcc.effectId = this.effUnOcc.effectId?.Copy();
    implTaskStayTime.effUnOcc.offset = this.effUnOcc.offset?.Copy();
    implTaskStayTime.effUnOcc.scale = this.effUnOcc.scale?.Copy();
    return (ITaskInteractionLogic) implTaskStayTime;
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
    TriggerAndRegisterTriggerEventComponent trigger = this.trigger;
    if (trigger != null)
      ((IReference) trigger).Release();
    MapUIGuidComponent mapUiGuid = this.mapUiGuid;
    if (mapUiGuid != null)
      ((IReference) mapUiGuid).Release();
    SharedPInt effectId1 = this.effOcc.effectId;
    if (effectId1 != null)
      ((IReference) effectId1).Release();
    SharedPVector3 offset1 = this.effOcc.offset;
    if (offset1 != null)
      ((IReference) offset1).Release();
    SharedPVector3 scale1 = this.effOcc.scale;
    if (scale1 != null)
      ((IReference) scale1).Release();
    SharedPInt effectId2 = this.effUnOcc.effectId;
    if (effectId2 != null)
      ((IReference) effectId2).Release();
    SharedPVector3 offset2 = this.effUnOcc.offset;
    if (offset2 != null)
      ((IReference) offset2).Release();
    SharedPVector3 scale2 = this.effUnOcc.scale;
    if (scale2 == null)
      return;
    ((IReference) scale2).Release();
  }

  private void UpdateServerOccupyProgress(int srvOccupyTime)
  {
    srvOccupyTime = Math.Abs(srvOccupyTime);
    this.curStayTime = (float) srvOccupyTime;
    Action dispatchProgressInfo = this.DispatchProgressInfo;
    if (dispatchProgressInfo == null)
      return;
    dispatchProgressInfo();
  }

  private void TryModifyStayTime()
  {
    if (this.modifyStayTime == null)
      return;
    this.curStayTime += this.modifyStayTime.GetValue();
    if ((double) this.curStayTime < 0.0)
      this.curStayTime = 0.0f;
    this.modifyStayTime.SetValue(0.0f);
  }

  private void Tick()
  {
    if (this.complete)
      return;
    if (!this.pause)
    {
      if (this.lastTickTimeStamp == 0L)
      {
        this.curStayTime += 100f * GameGlobalManager.GlobalTimeScale;
        this.lastTickTimeStamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
      }
      else
      {
        long timeMilliseconds = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        this.curStayTime += (float) (timeMilliseconds - this.lastTickTimeStamp) * GameGlobalManager.GlobalTimeScale;
        this.lastTickTimeStamp = timeMilliseconds;
      }
    }
    this.TryModifyStayTime();
    if ((double) Math.Abs(this.curStayTime - this.lastBroadcastStayTime) > 0.1)
    {
      Action dispatchProgressInfo = this.DispatchProgressInfo;
      if (dispatchProgressInfo != null)
        dispatchProgressInfo();
      this.lastBroadcastStayTime = this.curStayTime;
    }
    if (this.TimeMs != null && (double) this.curStayTime < (double) this.TimeMs.Value)
      return;
    Timing.KillCoroutines(this.timer);
    this.complete = true;
    if (this.effOccInst != null && (bool) (UnityEngine.Object) this.effOccInst.BeObject)
      this.effOccInst.BeObject.CustomActive(false);
    if (this.effUnOccInst != null && (bool) (UnityEngine.Object) this.effUnOccInst.BeObject)
      this.effUnOccInst.BeObject.CustomActive(false);
    Action onDone = this.onDone;
    if (onDone == null)
      return;
    onDone();
  }

  public void OnAwake(int uid) => this.SafeSetReferenceID(uid);

  public bool OnEnter(TaskInteractionComponent com)
  {
    this.m_Com = com;
    this.complete = false;
    this.curStayTime = 0.0f;
    this.trigger?.OnEnter();
    this.mapUiGuid?.OnEnter();
    this.pause = true;
    this.lastTickTimeStamp = 0L;
    this.DispatchProgressInfo = (Action) (() =>
    {
      if (this.TimeMs == null || com?.m_Entity == null)
        return;
      QuestEvent.CaptureCompletePercentage(com.m_Entity.ExcelID, (int) math.floor((float) ((double) this.curStayTime / (double) this.TimeMs.Value * 100.0)));
      Opsive.Shared.Events.EventHandler.ExecuteEvent<float, int>((object) com.m_Entity, "MapGuidProgressUpdate", this.curStayTime, this.TimeMs.Value);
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
    this.onDone = (Action) (() =>
    {
      if (com?.m_Entity == null)
        return;
      QuestEvent.CaptureComplete(com.m_Entity.ExcelID);
      QuestEvent.CaptureCompletePercentage(com.m_Entity.ExcelID, 100);
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity, "OnCaptureCompleted");
    });
    if (this.effUnOccInst == null)
      this.effUnOccInst = this.m_Com.ShowCommonEntity(this.effUnOcc.effectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node1Effect =>
      {
        node1Effect.CachedTransform.position = com.m_EntityObj.transform.position + this.effUnOcc.offset.Value;
        node1Effect.transform.SetScale(this.effUnOcc.scale.Value, false);
        node1Effect.gameObject.CustomActive(true);
        node1Effect.CachedTransform.rotation = com.m_EntityObj.transform.rotation;
      }));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) com.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) com.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Timing.KillCoroutines(this.timer);
    this.timer = Timing.CallPeriodically((float) int.MaxValue, 0.1f, new Action(this.Tick), (GameObject) null, MEC.Segment.LateUpdate);
    return true;
  }

  public bool OnExit(TaskInteractionComponent com)
  {
    Timing.KillCoroutines(this.timer);
    this.onDone = (Action) null;
    Singleton<UIGuidManager>.instance.ShowArrowByCond((Func<UIArrowGuid, bool>) (arrow => arrow != this.mapUiGuid._uiGuid && arrow._hideReason is HideArrowReasonByOccupyArea hideReason && hideReason.EntityExcelId == com.m_Entity.ExcelID));
    if (!this.complete)
      QuestEvent.CaptureFailed(com.m_Entity.ExcelID);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) com.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) com.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    if (this.effOccInst != null && (UnityEngine.Object) this.effOccInst.BeObject != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity((BaseObject) this.effOccInst.BeObject);
    if (this.effUnOccInst != null && (UnityEngine.Object) this.effUnOccInst.BeObject != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity((BaseObject) this.effUnOccInst.BeObject);
    this.effOccInst = (CommonEntityData) null;
    this.effUnOccInst = (CommonEntityData) null;
    this.trigger?.OnExit();
    this.mapUiGuid?.OnExit();
    this.m_Com = (TaskInteractionComponent) null;
    return true;
  }

  private void OnCharacterEnter(CharacterObject characterObject)
  {
    if (this.complete)
      return;
    this.pause = false;
    this.DispatchEnterOccupyAreaInfo(true);
    Vector3 entityPos = this.m_Com.m_EntityObj.transform.position;
    Quaternion entityRot = this.m_Com.m_EntityObj.transform.rotation;
    if (this.effOccInst == null)
      this.effOccInst = this.m_Com.ShowCommonEntity(this.effOcc.effectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node1Effect =>
      {
        node1Effect.CachedTransform.position = entityPos + this.effOcc.offset.Value;
        node1Effect.transform.SetScale(this.effOcc.scale.Value, false);
        node1Effect.gameObject.CustomActive(true);
        node1Effect.CachedTransform.rotation = entityRot;
      }));
    else if ((bool) (UnityEngine.Object) this.effOccInst.BeObject)
    {
      this.effOccInst.BeObject.CachedTransform.position = entityPos + this.effOcc.offset.Value;
      this.effOccInst.BeObject.gameObject.CustomActive(true);
      this.effOccInst.BeObject.CachedTransform.rotation = entityRot;
    }
    if (this.effUnOccInst == null || !(bool) (UnityEngine.Object) this.effUnOccInst.BeObject)
      return;
    this.effUnOccInst.BeObject.gameObject.CustomActive(false);
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    this.pause = true;
    this.lastTickTimeStamp = 0L;
    if (this.complete)
      return;
    this.DispatchEnterOccupyAreaInfo(false);
    Vector3 entityPos = this.m_Com.m_EntityObj.transform.position;
    Quaternion entityRot = this.m_Com.m_EntityObj.transform.rotation;
    if (this.effUnOccInst == null)
      this.effUnOccInst = this.m_Com.ShowCommonEntity(this.effUnOcc.effectId.Value, (TPSFramework.CreateBeObjectSuccessCallback) (node1Effect =>
      {
        node1Effect.CachedTransform.position = entityPos + this.effUnOcc.offset.Value;
        node1Effect.transform.SetScale(this.effUnOcc.scale.Value, false);
        node1Effect.gameObject.CustomActive(true);
        node1Effect.CachedTransform.rotation = entityRot;
      }));
    else if ((bool) (UnityEngine.Object) this.effUnOccInst.BeObject)
    {
      this.effUnOccInst.BeObject.CachedTransform.position = entityPos + this.effUnOcc.offset.Value;
      this.effUnOccInst.BeObject.gameObject.CustomActive(true);
      this.effUnOccInst.BeObject.CachedTransform.rotation = entityRot;
    }
    if (this.effOccInst == null || !(bool) (UnityEngine.Object) this.effOccInst.BeObject)
      return;
    this.effOccInst.BeObject.gameObject.CustomActive(false);
  }

  [Serializable]
  public struct Effect
  {
    public SharedPInt effectId;
    public SharedPVector3 offset;
    public SharedPVector3 scale;
  }
}
