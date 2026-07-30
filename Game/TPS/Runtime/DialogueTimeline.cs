// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DialogueTimeline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

public class DialogueTimeline : StoryTimelineBase
{
  private int _index;
  private List<TimelineAsset> _timelineAssets;

  public DialogueTimeline(
    TimelineSht timelineSht,
    Action onLoadTimelineCb = null,
    Action onStopTimelineCb = null)
    : base(timelineSht, onLoadTimelineCb, onStopTimelineCb)
  {
    this._index = 0;
    this._timelineAssets = new List<TimelineAsset>();
  }

  protected override void CheckTimelineAsset()
  {
    base.CheckTimelineAsset();
    if (!(bool) (UnityEngine.Object) this._timelineAsset)
      return;
    this._timelineAssets.Add(this._timelineAsset);
  }

  protected override void UnloadAssets()
  {
    if (this._timelineAssets != null && this._timelineAssets.Count > 0)
    {
      foreach (TimelineAsset timelineAsset in this._timelineAssets)
      {
        if (!((UnityEngine.Object) timelineAsset).IsNull())
          ResourceManager.UnloadAsset((object) timelineAsset);
      }
      this._timelineAssets.Clear();
    }
    UniRx.Async.UniTaskExtensions.Forget(ResourceManager.AsyncRelease());
  }

  protected override void ResetData()
  {
    base.ResetData();
    this._timelineAssets?.Clear();
    this._timelineAssets = (List<TimelineAsset>) null;
  }

  protected override void OnPlayBefore()
  {
    TimelineManager.SetCinemachineBrainEnabled(true);
    this.PlayableDirector.time = 0.0;
    this.PlayableDirector.paused += new Action<PlayableDirector>((this).OnPause);
    Action timelineBeforeCallBack = this.OnPlayTimelineBeforeCallBack;
    if (timelineBeforeCallBack != null)
      timelineBeforeCallBack();
    bool flag = this.TimelineSht.LinkTimeline.Length - 1 == this._index;
    this.PlayableDirector.extrapolationMode = flag ? DirectorWrapMode.None : DirectorWrapMode.Hold;
    if (!flag)
      return;
    this.PlayableDirector.stopped += new Action<PlayableDirector>((this).OnStop);
  }

  protected override bool TryGetAssetResPath(out string assetResPath)
  {
    assetResPath = string.Empty;
    if (this._index >= this.TimelineSht.LinkTimeline.Length || this.TimelineSht.LinkTimeline[this._index] == 0)
      return false;
    assetResPath = AssetPathUtility.GetTimelineFullPath(this.TimelineSht.LinkTimeline[this._index]);
    return !assetResPath.StringIsNull();
  }

  protected override void CameraMoveEvent()
  {
    ++this._index;
    if (this._index >= this.TimelineSht.LinkTimeline.Length - 1)
    {
      this._index = this.TimelineSht.LinkTimeline.Length - 1;
      this.PlayableDirector.extrapolationMode = DirectorWrapMode.None;
      LogManager.LogError($"[DialogueTimeline]=>播放Dialogue类型Timeline，当前Index={this._index + 1}，已超出配置数量{this.TimelineSht.LinkTimeline.Length}");
    }
    if ((UnityEngine.Object) this.PlayableDirector == (UnityEngine.Object) null)
    {
      this.OnLoadFailed("[DialogueTimeline]播放Dialogue类型Timeline失败，立刻退出");
    }
    else
    {
      this.PlayableDirector.Pause();
      this.CheckTimelineAsset();
    }
  }

  protected override void DialogueExitEvent(DialogueType type)
  {
    this._index = this.TimelineSht.LinkTimeline.Length - 1;
    if ((UnityEngine.Object) this.PlayableDirector == (UnityEngine.Object) null)
    {
      this.OnLoadFailed("[DialogueTimeline]播放Dialogue类型Timeline失败，立刻退出");
    }
    else
    {
      this.PlayableDirector.Pause();
      this.CheckTimelineAsset();
    }
  }
}
