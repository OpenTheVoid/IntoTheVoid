// Decompiled with JetBrains decompiler
// Type: ImplTaskDigging
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Quest;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class ImplTaskDigging : 
  ITaskInteractionLogic,
  IDynamicReference,
  IDynamicCopy<ITaskInteractionLogic>,
  IReference
{
  public SharedPInt TimeMs;
  public SharedPBool Pause;
  public SharedPFloat SpeedMulti;
  public SharedPFloat ModifyCurDigTime;
  private bool prePause;
  private float curDigginTime;
  private Action onDone;
  private Action onPause;
  private Action onResume;
  private long lastTickTimeStamp;
  public MapUIGuidComponent mapUiGuid;
  private bool complete;
  private Action DispatchProgressInfo;
  private TaskInteractionComponent m_Com;
  private CoroutineHandle timer;
  private const float TICK_TIME = 100f;

  public void SafeSetReferenceID(int uid)
  {
    this.TimeMs?.SafeSetReferenceID(uid);
    this.Pause?.SafeSetReferenceID(uid);
    this.SpeedMulti?.SafeSetReferenceID(uid);
    this.ModifyCurDigTime?.SafeSetReferenceID(uid);
    if (this.mapUiGuid == null)
      return;
    this.mapUiGuid.UID = uid;
    this.mapUiGuid?.OnAwake(uid);
  }

  public ITaskInteractionLogic Copy()
  {
    ImplTaskDigging implTaskDigging = ReferencePool.Acquire<ImplTaskDigging>();
    implTaskDigging.TimeMs = this.TimeMs?.Copy();
    implTaskDigging.mapUiGuid = (MapUIGuidComponent) this.mapUiGuid?.Copy();
    implTaskDigging.Pause = this.Pause?.Copy();
    implTaskDigging.SpeedMulti = this.SpeedMulti?.Copy();
    implTaskDigging.ModifyCurDigTime = this.ModifyCurDigTime?.Copy();
    return (ITaskInteractionLogic) implTaskDigging;
  }

  public void Clear()
  {
    SharedPInt timeMs = this.TimeMs;
    if (timeMs != null)
      ((IReference) timeMs).Release();
    MapUIGuidComponent mapUiGuid = this.mapUiGuid;
    if (mapUiGuid != null)
      ((IReference) mapUiGuid).Release();
    SharedPBool pause = this.Pause;
    if (pause != null)
      ((IReference) pause).Release();
    SharedPFloat speedMulti = this.SpeedMulti;
    if (speedMulti != null)
      ((IReference) speedMulti).Release();
    SharedPFloat modifyCurDigTime = this.ModifyCurDigTime;
    if (modifyCurDigTime == null)
      return;
    ((IReference) modifyCurDigTime).Release();
  }

  private void TryModifyCurDiggingTime()
  {
    if (this.ModifyCurDigTime == null || (double) this.ModifyCurDigTime.GetValue() == 0.0)
      return;
    this.curDigginTime += this.ModifyCurDigTime.GetValue();
    if ((double) this.curDigginTime < 0.0)
      this.curDigginTime = 0.0f;
    this.ModifyCurDigTime.SetValue(0.0f);
    this.OnDiggingTimeChange();
  }

  private void OnDiggingTimeChange()
  {
    Action dispatchProgressInfo = this.DispatchProgressInfo;
    if (dispatchProgressInfo != null)
      dispatchProgressInfo();
    if (this.TimeMs != null && (double) this.curDigginTime < (double) this.TimeMs.Value)
      return;
    Timing.KillCoroutines(this.timer);
    this.complete = true;
    Action onDone = this.onDone;
    if (onDone == null)
      return;
    onDone();
  }

  private void Tick()
  {
    this.TryModifyCurDiggingTime();
    SharedPBool pause = this.Pause;
    if ((pause != null ? (pause.Value ? 1 : 0) : 0) != 0)
    {
      if (this.prePause)
        return;
      Action onPause = this.onPause;
      if (onPause != null)
        onPause();
      this.prePause = true;
    }
    else
    {
      if (this.prePause)
      {
        Action onResume = this.onResume;
        if (onResume != null)
          onResume();
        this.prePause = false;
      }
      SharedPFloat speedMulti = this.SpeedMulti;
      float num = speedMulti != null ? speedMulti.Value : 1f;
      if (this.lastTickTimeStamp == 0L)
      {
        this.curDigginTime += 100f * GameGlobalManager.GlobalTimeScale * num;
        this.lastTickTimeStamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
      }
      else
      {
        long timeMilliseconds = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        this.curDigginTime += (float) (timeMilliseconds - this.lastTickTimeStamp) * GameGlobalManager.GlobalTimeScale * num;
        this.lastTickTimeStamp = timeMilliseconds;
      }
      this.OnDiggingTimeChange();
    }
  }

  public void OnAwake(int uid) => this.SafeSetReferenceID(uid);

  public bool OnEnter(TaskInteractionComponent com)
  {
    this.m_Com = com;
    this.complete = false;
    this.curDigginTime = 0.0f;
    this.mapUiGuid?.OnEnter();
    SharedPBool pause1 = this.Pause;
    this.prePause = pause1 != null && pause1.Value;
    this.lastTickTimeStamp = 0L;
    this.DispatchProgressInfo = (Action) (() =>
    {
      if (this.TimeMs == null)
        return;
      QuestEvent.DiggingCompletePercentage(com.m_Entity.ExcelID, (int) math.floor((float) ((double) this.curDigginTime / (double) this.TimeMs.Value * 100.0)));
      Opsive.Shared.Events.EventHandler.ExecuteEvent<float, int>((object) com.m_Entity, "MapGuidProgressUpdate", this.curDigginTime, this.TimeMs.Value);
      if (com.m_Entity.linkInteractiveUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<float, int>((object) com.m_Entity.linkInteractiveUnit, "MapGuidProgressUpdate", this.curDigginTime, this.TimeMs.Value);
    });
    this.onDone = (Action) (() =>
    {
      this.onDone = (Action) (() => { });
      QuestEvent.DiggingComplete(com.m_Entity.ExcelID);
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity, "OnDiggingComplete");
    });
    this.onPause = (Action) (() =>
    {
      this.lastTickTimeStamp = 0L;
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity, "OnDigginPause");
      if (com.m_Entity.linkInteractiveUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity.linkInteractiveUnit, "OnDigginPause");
    });
    this.onResume = (Action) (() =>
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity, "OnDiggingResume");
      if (com.m_Entity.linkInteractiveUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity.linkInteractiveUnit, "OnDiggingResume");
    });
    Timing.KillCoroutines(this.timer);
    this.timer = Timing.CallPeriodically((float) int.MaxValue, 0.1f, new Action(this.Tick), (GameObject) null, MEC.Segment.LateUpdate);
    if (com.m_Entity.linkInteractiveUnit != null)
    {
      SharedPBool pause2 = this.Pause;
      if ((pause2 != null ? (pause2.Value ? 1 : 0) : 0) != 0)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity.linkInteractiveUnit, "OnDigginPause");
      else
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity.linkInteractiveUnit, "OnDiggingResume");
    }
    return true;
  }

  public bool OnExit(TaskInteractionComponent com)
  {
    Timing.KillCoroutines(this.timer);
    this.onDone = (Action) null;
    this.onPause = (Action) null;
    this.onResume = (Action) null;
    int num = this.complete ? 1 : 0;
    this.mapUiGuid?.OnExit();
    return true;
  }
}
