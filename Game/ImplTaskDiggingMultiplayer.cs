// Decompiled with JetBrains decompiler
// Type: ImplTaskDiggingMultiplayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Quest;
using Unity.Mathematics;

#nullable disable
public class ImplTaskDiggingMultiplayer : 
  ITaskInteractionLogic,
  IDynamicReference,
  IDynamicCopy<ITaskInteractionLogic>,
  IReference
{
  public SharedPInt TimeMs;
  public SharedPBool Pause;
  public SharedPFloat SpeedMulti;
  public SharedPFloat ModifyCurDigTime;
  public MapUIGuidComponent mapUiGuid;
  private bool prePause;
  private float curDigginTime;
  private Action onDone;
  private Action onPause;
  private Action onResume;
  private long lastTickTimeStamp;
  private bool complete;
  private Action DispatchProgressInfo;
  private TaskInteractionComponent m_Com;
  private const float TICK_TIME = 100f;

  public void SafeSetReferenceID(int uid)
  {
    this.TimeMs?.SafeSetReferenceID(uid);
    this.Pause?.SafeSetReferenceID(uid);
    this.SpeedMulti?.SafeSetReferenceID(uid);
    if (this.mapUiGuid == null)
      return;
    this.mapUiGuid.UID = uid;
    this.mapUiGuid?.OnAwake(uid);
  }

  public ITaskInteractionLogic Copy()
  {
    ImplTaskDiggingMultiplayer diggingMultiplayer = ReferencePool.Acquire<ImplTaskDiggingMultiplayer>();
    diggingMultiplayer.TimeMs = this.TimeMs?.Copy();
    diggingMultiplayer.mapUiGuid = (MapUIGuidComponent) this.mapUiGuid?.Copy();
    diggingMultiplayer.Pause = this.Pause?.Copy();
    diggingMultiplayer.SpeedMulti = this.SpeedMulti?.Copy();
    return (ITaskInteractionLogic) diggingMultiplayer;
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
    if (speedMulti == null)
      return;
    ((IReference) speedMulti).Release();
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
    if (com.m_Entity.linkInteractiveUnit != null)
    {
      SharedPBool pause2 = this.Pause;
      if ((pause2 != null ? (pause2.Value ? 1 : 0) : 0) != 0)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity.linkInteractiveUnit, "OnDigginPause");
      else
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) com.m_Entity.linkInteractiveUnit, "OnDiggingResume");
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int>((object) com.m_Entity.ExcelID, "MultiplayerTaskDiggineEvent", new Action<int, int, int>(this.OnMultiplayerTaskEvent));
    return true;
  }

  public void OnMultiplayerTaskEvent(int arg0, int entityExcelId, int curDiggingTime)
  {
    if (arg0 == 1)
    {
      Action onResume = this.onResume;
      if (onResume != null)
        onResume();
    }
    if (arg0 == 2)
    {
      Action onPause = this.onPause;
      if (onPause != null)
        onPause();
    }
    if (arg0 == 3)
    {
      Action onDone = this.onDone;
      if (onDone != null)
        onDone();
    }
    if (curDiggingTime <= 0)
      return;
    this.curDigginTime = (float) curDiggingTime;
    this.DispatchProgressInfo();
  }

  public bool OnExit(TaskInteractionComponent com)
  {
    this.onDone = (Action) null;
    this.onPause = (Action) null;
    this.onResume = (Action) null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int>((object) com.m_Entity.ExcelID, "MultiplayerTaskDiggineEvent", new Action<int, int, int>(this.OnMultiplayerTaskEvent));
    this.mapUiGuid?.OnExit();
    return true;
  }
}
