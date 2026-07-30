// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CommonTimeline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TPS.Spawner;
using TPSData;
using UniRx;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

public class CommonTimeline : TimelineBase, ITimelineInterface
{
  public readonly TimelineSht TimelineSht;
  protected AnimationClip _animationClip;
  protected bool _assetLoaded;
  protected bool _clipLoaded;
  private Dictionary<string, SpawnerPerformerGroup> _enemyUIDs;
  protected TimelineAsset _timelineAsset;
  private bool _IKEnabled;

  public CommonTimeline(TimelineSht timelineSht, Action onLoadTimelineCb = null, Action onStopTimelineCb = null)
    : base(timelineSht.LinkPrefab, onLoadTimelineCb, onStopTimelineCb)
  {
    this.TimelineSht = timelineSht;
  }

  public override void EnterTimeline()
  {
    this._IKEnabled = Singleton<CharacterManager>.instance.CharacterObj.AimIKEnabled;
    TimelineManager.LandLock = true;
    TimelineManager.TimelineBlock();
    TimelineManager.SetCharacterAimIKEnabled(false);
    base.EnterTimeline();
  }

  protected override void CheckTimelineAsset()
  {
    bool assetLoaded = false;
    bool clipLoaded = false;
    string assetResPath;
    if (!this.TryGetAssetResPath(out assetResPath))
    {
      this.OnLoadFailed($"[OnLoadFailed]=>加载TimelineAsset失败，TimelineShtID={this.TimelineSht.ID}");
    }
    else
    {
      TimelineManager.LoadTimelineAsset(assetResPath, (Action<TimelineAsset>) (asset =>
      {
        this.PlayableDirector.playableAsset = (PlayableAsset) asset;
        this._timelineAsset = asset;
        assetLoaded = true;
      }), (Action) (() => this.OnLoadFailed("[OnLoadFailed]=>加载TimelineAsset失败，Path=" + assetResPath)));
      string clipResPath;
      if (!this.TryGetClipResPath(out clipResPath))
        clipLoaded = true;
      else
        TimelineManager.LoadAnimationClip(clipResPath, (Action<AnimationClip>) (clip =>
        {
          this._animationClip = clip;
          clipLoaded = true;
        }), (Action) (() => this.OnLoadFailed("[OnLoadFailed]=>加载AnimationClip失败，Path=" + clipResPath)));
      ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ => assetLoaded & clipLoaded))), (Action<long>) (_ => this.UpdateTimelineAsset()));
    }
  }

  protected override void UpdateTimelineAsset()
  {
    SpawnerPerformerGroup performerGroup = TimelineManager.GetPerformerGroup();
    foreach (PlayableBinding output in this.PlayableDirector.playableAsset.outputs)
    {
      TimelineManager.SetTrackBinding(this.PlayableDirector, output);
      if (output.streamName == "Location Track" && (UnityEngine.Object) this._animationClip != (UnityEngine.Object) null)
        TimelineManager.SetLocationTrackBinding(this.PlayableDirector, output, this._animationClip);
      if ((bool) (UnityEngine.Object) performerGroup)
      {
        Match match = Regex.Match(output.streamName, "^P_(.*)");
        if (match.Success && match.Groups.Count > 1)
        {
          string uid = match.Groups[1].Value;
          this._enemyUIDs.TryAdd(uid, performerGroup);
          TimelineManager.SetEnemyBinding(this.PlayableDirector, output, uid, performerGroup);
        }
      }
    }
    base.UpdateTimelineAsset();
  }

  protected override void ExitTimeline()
  {
    TimelineManager.TimelineResume();
    TimelineManager.SetEnemyAIActive(this._enemyUIDs);
    Singleton<AudioManager>.instance.StopTimelineBGM();
    Singleton<CutSceneManager>.instance.RevertSkyBox();
    TimelineManager.SetCharacterAimIKEnabled(this._IKEnabled);
    Timing.CallDelayed(0.5f, (Action) (() => TimelineManager.LandLock = false));
    base.ExitTimeline();
    this.UnloadAssets();
  }

  protected override void ResetData()
  {
    this._enemyUIDs?.Clear();
    this._enemyUIDs = (Dictionary<string, SpawnerPerformerGroup>) null;
    base.ResetData();
  }

  protected override void OnPlayBefore()
  {
    TimelineManager.SetCinemachineBrainEnabled(true);
    base.OnPlayBefore();
  }

  private void ForceUnloadPlayableDirectors()
  {
    if ((bool) (UnityEngine.Object) this.PlayableDirector.playableAsset && this.PlayableDirector.playableAsset is TimelineAsset playableAsset)
    {
      foreach (TrackAsset outputTrack in playableAsset.GetOutputTracks())
      {
        this.PlayableDirector.SetGenericBinding((UnityEngine.Object) outputTrack, (UnityEngine.Object) null);
        if (outputTrack is AnimationTrack animationTrack)
        {
          foreach (TimelineClip clip in ((TrackAsset) animationTrack).GetClips())
          {
            if (clip.asset is AnimationPlayableAsset asset)
              asset.clip = (AnimationClip) null;
          }
        }
      }
      foreach (UnityEngine.Object rootTrack in playableAsset.GetRootTracks())
        this.PlayableDirector.SetGenericBinding(rootTrack, (UnityEngine.Object) null);
    }
    PlayableGraph playableGraph = this.PlayableDirector.playableGraph;
    if (playableGraph.IsValid())
    {
      playableGraph = this.PlayableDirector.playableGraph;
      playableGraph.Destroy();
    }
    this.PlayableDirector.playableAsset = (PlayableAsset) null;
    this.PlayableDirector.time = 0.0;
    this.PlayableDirector.initialTime = 0.0;
  }

  protected virtual void UnloadAssets()
  {
    if ((bool) (UnityEngine.Object) this._timelineAsset)
    {
      ResourceManager.UnloadAsset((object) this._timelineAsset);
      this._timelineAsset = (TimelineAsset) null;
    }
    if ((bool) (UnityEngine.Object) this._animationClip)
    {
      ResourceManager.UnloadAsset((object) this._animationClip);
      this._animationClip = (AnimationClip) null;
    }
    UniRx.Async.UniTaskExtensions.Forget(this.AsyncRelease());
  }

  private async UniTask AsyncRelease()
  {
    int num = await UniTask.DelayFrame(1);
    await ResourceManager.AsyncRelease();
  }

  protected virtual bool TryGetAssetResPath(out string assetResPath)
  {
    assetResPath = string.Empty;
    if (this.TimelineSht.LinkTimeline[0] == 0)
      return false;
    assetResPath = AssetPathUtility.GetTimelineFullPath(this.TimelineSht.LinkTimeline[0]);
    return !assetResPath.StringIsNull();
  }

  protected bool TryGetClipResPath(out string clipResPath)
  {
    clipResPath = string.Empty;
    if (this.TimelineSht.LocationTrack_Clip == 0)
      return false;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(this.TimelineSht.LocationTrack_Clip, ref empty);
    clipResPath = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.anim", empty);
    return true;
  }
}
