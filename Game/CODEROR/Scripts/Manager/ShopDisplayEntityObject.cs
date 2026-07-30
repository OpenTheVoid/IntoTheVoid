// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.ShopDisplayEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.UI;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace CODEROR.Scripts.Manager;

public class ShopDisplayEntityObject : CommonEntityObject
{
  public TimelineBindingInfo timelineBindingInfo;
  public TimelineBindingManager TimelineBindingManager;
  private List<PlayableDirector> _playableDirectors = new List<PlayableDirector>();
  private Camera _renderCamera;
  private ShopDisplayDirtyFlags _instanceDirtyFlags;
  private ShopDisplayEntityData _shopEntityData;

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.OnInitSpecific(userData);
  }

  private void OnInitSpecific(object userData)
  {
    this.TimelineBindingManager = new TimelineBindingManager();
    this._renderCamera = this.gameObject.GetComponentInChildren<Camera>();
    this.timelineBindingInfo = this.gameObject.GetComponentInChildren<TimelineBindingInfo>();
    this._playableDirectors.AddRange((IEnumerable<PlayableDirector>) this.transform.GetComponentsInChildren<PlayableDirector>(true));
  }

  protected override void OnShowAfter(object userData)
  {
    if (!this.IsValidUserData(userData))
      return;
    ShopDisplayEntityData loadData = this.GetLoadData(userData);
    loadData.IsLoadingCancel = false;
    loadData.IsLoadingComplete = false;
    loadData.SetSpecificLoadData(this.timelineBindingInfo);
    this._shopEntityData = loadData;
    if (this.entityData != null && this.entityData != loadData)
      this.CheckCommonDirtyFlags(loadData);
    else
      this.SetInstanceDirtyFlag(ShopDisplayDirtyFlags.All);
    if ((bool) (UnityEngine.Object) this._renderCamera)
      this._renderCamera.enabled = false;
    this.entityData = (CommonEntityData) loadData;
    loadData.BeObject = (CommonEntityObject) this;
    CreateBeObjectSuccessCallback onShowEntity = loadData.OnShowEntity;
    if (onShowEntity != null)
      onShowEntity((CommonEntityObject) this);
    this.OnLoadEntityEnd(loadData);
  }

  private void OnLoadEntityEnd(ShopDisplayEntityData data) => this.LoadTimelineBinding(data);

  private void LoadTimelineBinding(ShopDisplayEntityData data)
  {
    this.TimelineBindingManager.Initialize(this);
    this.TimelineBindingManager.LoadResource(new Action(this.OnTimelineBindingLoadEnd), new Action<Exception>(this.OnTimelineBindingLoadFail), new Action(this.OnTimelineBindingLoadCancel));
  }

  private void OnTimelineBindingLoadEnd() => this._shopEntityData.IsLoadingComplete = true;

  private void OnTimelineBindingLoadFail(Exception ex)
  {
    LogManager.LogError($"Error loading TimelineBinding {ex.Message} \n {ex.StackTrace}");
    this.OnTimelineBindingLoadEnd();
  }

  private void OnTimelineBindingLoadCancel() => this._shopEntityData.IsLoadingCancel = true;

  protected internal override void OnRecycle()
  {
    this.ResetPlayableDirector();
    this.TimelineBindingManager?.Recycle();
    base.OnRecycle();
  }

  protected override void OnDestroy()
  {
    this.ResetPlayableDirector();
    if (this._playableDirectors != null)
    {
      this._playableDirectors.Clear();
      this._playableDirectors = (List<PlayableDirector>) null;
    }
    this.TimelineBindingManager?.Dispose();
    base.OnDestroy();
  }

  private void ForceUnloadPlayableDirectors()
  {
    foreach (PlayableDirector playableDirector in this._playableDirectors)
    {
      if (!((UnityEngine.Object) playableDirector == (UnityEngine.Object) null))
      {
        if (playableDirector.state == PlayState.Playing)
          playableDirector.Stop();
        if ((UnityEngine.Object) playableDirector.playableAsset != (UnityEngine.Object) null && playableDirector.playableAsset is TimelineAsset playableAsset)
        {
          foreach (TrackAsset outputTrack in playableAsset.GetOutputTracks())
          {
            playableDirector.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) null);
            if (outputTrack is AnimationTrack animationTrack)
            {
              foreach (TimelineClip clip in ((TrackAsset) animationTrack).GetClips())
              {
                if (clip.asset is AnimationPlayableAsset asset)
                  asset.clip = (AnimationClip) null;
              }
            }
          }
          foreach (TrackAsset rootTrack in playableAsset.GetRootTracks())
            playableDirector.SetGenericBinding((UnityEngine.Object) rootTrack, (UnityEngine.Object) null);
        }
        PlayableGraph playableGraph = playableDirector.playableGraph;
        if (playableGraph.IsValid())
        {
          playableGraph = playableDirector.playableGraph;
          playableGraph.Destroy();
        }
        playableDirector.playableAsset = (PlayableAsset) null;
        playableDirector.time = 0.0;
        playableDirector.initialTime = 0.0;
      }
    }
  }

  private bool IsValidUserData(object userData) => userData is ShopDisplayEntityData;

  private ShopDisplayEntityData GetLoadData(object userData) => userData as ShopDisplayEntityData;

  private void CheckCommonDirtyFlags(ShopDisplayEntityData newData)
  {
    if (newData == null)
      return;
    if (this.entityData is ShopDisplayEntityData entityData && (entityData.ResID != newData.ResID || entityData.ResPath != newData.ResPath))
      this.SetInstanceDirtyFlag(ShopDisplayDirtyFlags.ResourcePath);
    else entityData = default;
    if (entityData == null || this.IsTimelineDataEqual(entityData.TimelineBindingInfo, newData.TimelineBindingInfo))
      return;
    this.SetInstanceDirtyFlag(ShopDisplayDirtyFlags.TimelineInfo);
  }

  protected bool HasInstanceDirtyFlag(ShopDisplayDirtyFlags flag)
  {
    return (this._instanceDirtyFlags & flag) != 0;
  }

  protected void ClearInstanceDirtyFlag(ShopDisplayDirtyFlags flag)
  {
    this._instanceDirtyFlags &= ~flag;
  }

  private void SetInstanceDirtyFlag(ShopDisplayDirtyFlags flag) => this._instanceDirtyFlags |= flag;

  private bool IsTimelineDataEqual(TimelineBindingInfo oldData, TimelineBindingInfo newData)
  {
    if (!(bool) (UnityEngine.Object) oldData && !(bool) (UnityEngine.Object) newData)
      return true;
    if ((bool) (UnityEngine.Object) oldData)
    {
      int num = (bool) (UnityEngine.Object) newData ? 1 : 0;
    }
    return false;
  }

  public bool TimelineBindingIsLoaded()
  {
    if (!(bool) (UnityEngine.Object) this.timelineBindingInfo)
      return true;
    return this.TimelineBindingManager.IsLoaded && this.TimelineBindingManager.IsSuccess;
  }

  public void ResetPlayableDirector()
  {
    if (this._playableDirectors == null)
      return;
    if (this._playableDirectors.Count == 0)
      return;
    try
    {
      foreach (PlayableDirector playableDirector in this._playableDirectors)
      {
        foreach (EventInfo eventInfo in typeof (PlayableDirector).GetEvents())
        {
          string name = eventInfo.Name;
          if (name == "stopped" || name == "paused" || name == "played")
          {
            FieldInfo field = typeof (PlayableDirector).GetField(eventInfo.Name, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != (FieldInfo) null)
              field.SetValue((object) playableDirector, (object) null);
          }
        }
      }
    }
    catch (Exception ex)
    {
    }
  }
}
