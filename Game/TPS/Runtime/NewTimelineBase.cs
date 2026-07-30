// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NewTimelineBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Threading;
using TPS.RunTime.Quest;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public abstract class NewTimelineBase
{
  protected CommonEntityData EntityData;
  protected CommonEntityObject EntityObject;
  protected PlayableDirector Playable;
  protected Action OnLoadTimelineCb;
  protected Action OnPlayTimelineBeforeCb;
  protected Action OnStopTimelineCb;
  protected CancellationTokenSource LoadingCts;
  private TimelineState _happenedState;

  public int ResID { get; protected set; }

  public bool IsLoaded => (this.HappenedState & TimelineState.Loaded) != 0;

  public bool IsPlaying
  {
    get
    {
      return (this.HappenedState & TimelineState.Playing) != TimelineState.Null || (this.HappenedState & TimelineState.Ready) != 0;
    }
  }

  public TimelineState HappenedState
  {
    get => this._happenedState;
    protected set => this._happenedState = value;
  }

  protected NewTimelineBase(int resID, Action onLoadCb = null, Action onStopCb = null)
  {
    this.ResID = resID;
    this.OnLoadTimelineCb = onLoadCb;
    this.OnLoadTimelineCb += (Action) (() => this.OnLoadTimelineCb = (Action) null);
    this.OnStopTimelineCb = onStopCb;
    this.OnStopTimelineCb += (Action) (() => this.OnStopTimelineCb = (Action) null);
    this.LoadingCts = new CancellationTokenSource();
  }

  public void RegisterPlayTimelineBeforeEvent(Action onPlayBeforeCb)
  {
    this.OnPlayTimelineBeforeCb = onPlayBeforeCb;
    this.OnPlayTimelineBeforeCb += (Action) (() => this.OnPlayTimelineBeforeCb = (Action) null);
  }

  protected virtual void RegisterEvent()
  {
  }

  protected virtual void UnRegisterEvent()
  {
  }

  public virtual void EnterTimeline()
  {
    this.HappenedState |= TimelineState.Ready;
    TimelineManager.SetCinemachineBrainEnabled(false);
    this.RegisterEvent();
  }

  public virtual void StopTimeline()
  {
    try
    {
      if ((UnityEngine.Object) this.Playable != (UnityEngine.Object) null && ((Behaviour) this.Playable).isActiveAndEnabled)
        this.Playable.Stop();
      this.HappenedState |= TimelineState.Stopped;
      this.HappenedState &= ~TimelineState.Playing;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[NewTimelineBase]停止Timeline时发生错误: {ex.Message}\n{ex.StackTrace}");
      this.HappenedState |= TimelineState.Error;
    }
  }

  public virtual void PauseTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.Playable)
      return;
    this.Playable.Pause();
    this.HappenedState |= TimelineState.Paused;
    this.HappenedState &= ~TimelineState.Playing;
  }

  public virtual void ResumeTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.Playable)
      return;
    this.Playable.Play();
    this.HappenedState |= TimelineState.Playing;
  }

  public virtual void ForceExitTimeline()
  {
    try
    {
      if ((bool) (UnityEngine.Object) this.Playable)
        this.Playable.Pause();
      if (this.EntityObject.IsNull() || !this.EntityObject.isActiveAndEnabled)
        return;
      EntityExtension.HideEntityWithLoading(this.EntityObject.Id);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[NewTimelineBase]强制退出Timeline时发生错误: {ex.Message}\n{ex.StackTrace}");
      this.HappenedState |= TimelineState.Error;
    }
    finally
    {
      this.HappenedState |= TimelineState.Stopped;
      this.HappenedState &= ~TimelineState.Playing;
      this.LoadingCts?.Dispose();
      this.UnRegisterEvent();
    }
  }

  protected virtual void PlayTimeline()
  {
    this.OnPlayBefore();
    this.Playable.Play();
    this.HappenedState |= TimelineState.Playing;
  }

  protected virtual void ExitTimeline()
  {
    try
    {
      if (this.EntityObject.IsNull())
        return;
      EntityExtension.HideEntityWithLoading(this.EntityObject.Id);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[NewTimelineBase]退出Timeline时发生错误: {ex.Message}\n{ex.StackTrace}");
      this.HappenedState |= TimelineState.Error;
    }
    finally
    {
      this.HappenedState |= TimelineState.Stopped;
      this.HappenedState &= ~TimelineState.Playing;
      this.LoadingCts?.Dispose();
      this.UnRegisterEvent();
    }
  }

  protected virtual void ResetData()
  {
    this.EntityData = (CommonEntityData) null;
    this.EntityObject = (CommonEntityObject) null;
    this.Playable = (PlayableDirector) null;
    this.OnLoadTimelineCb = (Action) null;
    this.OnPlayTimelineBeforeCb = (Action) null;
    this.OnStopTimelineCb = (Action) null;
    this.LoadingCts?.Cancel();
    this.LoadingCts?.Dispose();
    this.LoadingCts = (CancellationTokenSource) null;
  }

  protected virtual void ExecuteStopEvent()
  {
    QuestEvent.CutsceneEnd(this.ResID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", this.ResID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("PlayLevelTimeline", this.ResID, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", this.ResID, 0, 0, 0, 0);
  }

  protected abstract void OnLoadSuccess();

  protected virtual void OnLoadFailed(string msg)
  {
    LogManager.LogError(msg);
    this.LoadingCts?.Cancel();
    this.HappenedState |= TimelineState.Error;
  }

  protected virtual void OnPlayBefore()
  {
    this.Playable.time = 0.0;
    this.Playable.paused += new Action<PlayableDirector>(this.OnPause);
    this.Playable.stopped += new Action<PlayableDirector>(this.OnStop);
    Action timelineBeforeCb = this.OnPlayTimelineBeforeCb;
    if (timelineBeforeCb == null)
      return;
    timelineBeforeCb();
  }

  protected virtual void OnPause(PlayableDirector playable)
  {
  }

  protected virtual void OnStop(PlayableDirector playable)
  {
    this.ExitTimeline();
    Action onStopTimelineCb = this.OnStopTimelineCb;
    if (onStopTimelineCb != null)
      onStopTimelineCb();
    this.ResetData();
    this.ExecuteStopEvent();
    playable.stopped -= new Action<PlayableDirector>(this.OnStop);
  }
}
