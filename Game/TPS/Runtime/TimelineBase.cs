// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TimelineBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using Opsive.Shared.Events;
using System;
using System.Collections;
using TPS.RunTime.Quest;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public abstract class TimelineBase
{
  protected LensSettings _lens;
  protected CommonEntityObject CommonEntityObject;
  protected Action OnLoadTimelineCallBack;
  protected Action OnPlayTimelineBeforeCallBack;
  protected Action OnStopTimelineCallBack;
  protected PlayableDirector PlayableDirector;
  public int ResID;

  protected TimelineBase(int resID, Action onLoadTimelineCb = null, Action onStopTimelineCb = null)
  {
    this.ResID = resID;
    this.OnLoadTimelineCallBack = onLoadTimelineCb;
    this.OnStopTimelineCallBack = onStopTimelineCb;
  }

  public bool IsPlaying { get; protected set; }

  public virtual void EnterTimeline()
  {
    this.IsPlaying = true;
    this._lens = LensSettings.FromCamera(Singleton<CameraManager>.instance.MainCamera);
    TimelineManager.SetCinemachineBrainEnabled(false);
    TimelineManager.LoadTimelinePrefab(this.ResID, new Action<CommonEntityObject>(this.CheckTimelinePrefab));
  }

  public virtual void StopTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.PlayableDirector)
      return;
    this.PlayableDirector.Stop();
  }

  public virtual void PauseTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.PlayableDirector)
      return;
    this.PlayableDirector.Pause();
  }

  public virtual void ResumeTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.PlayableDirector)
      return;
    this.PlayableDirector.Play();
  }

  public virtual void ForceExitTimeline()
  {
    if ((bool) (UnityEngine.Object) this.PlayableDirector)
      this.PlayableDirector.Pause();
    if (!this.CommonEntityObject.IsNull() && this.CommonEntityObject.isActiveAndEnabled)
      EntityExtension.HideEntityWithLoading(this.CommonEntityObject.Id);
    TimelineManager.TimelineResume();
    Singleton<TimelineManager>.GetInstance().ReleaseTimelineWindow();
    this.ResetData();
    this.ExecuteStopEvent();
  }

  protected virtual void CheckTimelinePrefab(CommonEntityObject entity)
  {
    Action timelineCallBack = this.OnLoadTimelineCallBack;
    if (timelineCallBack != null)
      timelineCallBack();
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
    {
      this.OnLoadFailed($"[OnLoadFailed]=>加载Timeline预制体失败 ResID={this.ResID}");
    }
    else
    {
      this.CommonEntityObject = entity;
      this.PlayableDirector = entity.GetComponentInChildren<PlayableDirector>();
      if ((UnityEngine.Object) this.PlayableDirector == (UnityEngine.Object) null)
      {
        this.OnLoadFailed("[OnLoadFailed]=>未找到Timeline预制体中的PlayableDirector组件");
      }
      else
      {
        this.PlayableDirector.playOnAwake = false;
        ((Behaviour) this.PlayableDirector).enabled = true;
        TimelineManager.SetBattleVirtualCameraData(this.CommonEntityObject.transform.Find("VC_Battle"));
        this.CheckTimelineAsset();
      }
    }
  }

  protected virtual void CheckTimelineAsset()
  {
    if ((UnityEngine.Object) this.PlayableDirector.playableAsset == (UnityEngine.Object) null)
      this.OnLoadFailed("[OnLoadFailed]=>未找到PlayableAsset资源");
    else
      this.UpdateTimelineAsset();
  }

  protected virtual void UpdateTimelineAsset() => this.Play();

  protected virtual void Play()
  {
    this.OnPlayBefore();
    this.PlayableDirector.Play();
  }

  protected virtual void ExitTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.CommonEntityObject)
      return;
    EntityExtension.HideEntityWithLoading(this.CommonEntityObject.Id);
  }

  protected virtual void ResetData()
  {
    this.IsPlaying = false;
    this.PlayableDirector = (PlayableDirector) null;
    this.OnLoadTimelineCallBack = (Action) null;
    this.OnStopTimelineCallBack = (Action) null;
    this.OnPlayTimelineBeforeCallBack = (Action) null;
  }

  protected virtual void ExecuteStopEvent()
  {
    QuestEvent.CutsceneEnd(this.ResID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", this.ResID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("PlayLevelTimeline", this.ResID, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", this.ResID, 0, 0, 0, 0);
  }

  protected virtual void OnLoadFailed(string msg)
  {
    LogManager.LogError(msg);
    this.ExitTimeline();
    Action timelineCallBack = this.OnStopTimelineCallBack;
    if (timelineCallBack != null)
      timelineCallBack();
    this.ResetData();
    this.ExecuteStopEvent();
  }

  protected virtual void OnPlayBefore()
  {
    this.PlayableDirector.time = 0.0;
    this.PlayableDirector.paused += new Action<PlayableDirector>(this.OnPause);
    this.PlayableDirector.stopped += new Action<PlayableDirector>(this.OnStop);
    Action timelineBeforeCallBack = this.OnPlayTimelineBeforeCallBack;
    if (timelineBeforeCallBack == null)
      return;
    timelineBeforeCallBack();
  }

  protected virtual void OnPause(PlayableDirector playable)
  {
  }

  protected virtual void OnStop(PlayableDirector playable)
  {
    this.ExitTimeline();
    Action timelineCallBack = this.OnStopTimelineCallBack;
    if (timelineCallBack != null)
      timelineCallBack();
    this.ResetData();
    this.ExecuteStopEvent();
    playable.stopped -= new Action<PlayableDirector>(this.OnStop);
  }

  private IEnumerator RevertMainCamera()
  {
    yield return (object) new WaitForEndOfFrame();
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if ((bool) (UnityEngine.Object) mainCamera)
    {
      mainCamera.gateFit = this._lens.GateFit;
      mainCamera.lensShift = this._lens.LensShift;
      mainCamera.sensorSize = (this._lens).SensorSize;
      mainCamera.fieldOfView = this._lens.FieldOfView;
      mainCamera.farClipPlane = this._lens.FarClipPlane;
      mainCamera.orthographic = (this._lens).Orthographic;
      mainCamera.nearClipPlane = this._lens.NearClipPlane;
      mainCamera.orthographicSize = this._lens.OrthographicSize;
      mainCamera.usePhysicalProperties = (this._lens).IsPhysicalCamera;
    }
  }

  public virtual void RegisterPlayTimelineBeforeEvent(Action action)
  {
    this.OnPlayTimelineBeforeCallBack += action;
  }
}
