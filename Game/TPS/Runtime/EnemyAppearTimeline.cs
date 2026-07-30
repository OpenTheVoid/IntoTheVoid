// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyAppearTimeline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TPS.Spawner;
using TPSData;
using UniRx;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

public class EnemyAppearTimeline : TimelineBase, ITimelineInterface
{
  private readonly int _waveID;
  private Dictionary<int, BindingData> _bindingDataDic;
  private Dictionary<string, SpawnerAppearEnemy> _enemyUIDs;
  private ISpawnerAppear _spawnerAppear;
  private int _uid;
  private TimelineSht _timelineSht;
  private TimelineAsset _timelineAsset;

  public EnemyAppearTimeline(
    TimelineSht timelineSht,
    int uid,
    int waveID,
    ISpawnerAppear spawner,
    Action onLoadTimelineCb = null,
    Action onStopTimelineCb = null)
    : base(timelineSht.LinkPrefab, onLoadTimelineCb, onStopTimelineCb)
  {
    this._timelineAsset = (TimelineAsset) null;
    this._timelineSht = timelineSht;
    this._uid = uid;
    this._waveID = waveID;
    this._spawnerAppear = spawner;
    this._bindingDataDic = new Dictionary<int, BindingData>();
    this._enemyUIDs = new Dictionary<string, SpawnerAppearEnemy>();
  }

  public Dictionary<int, BindingData> BindingDataDic
  {
    get => this._bindingDataDic ?? (this._bindingDataDic = new Dictionary<int, BindingData>());
  }

  protected override void CheckTimelineAsset()
  {
    bool timelineAssetLoaded = false;
    string assetResPath;
    if (!this.TryGetAssetResPath(out assetResPath))
    {
      this.OnLoadFailed($"[OnLoadFailed]=>加载TimelineAsset失败，TimelineShtID={this._timelineSht.ID}");
    }
    else
    {
      TimelineManager.LoadTimelineAsset(assetResPath, (Action<TimelineAsset>) (asset =>
      {
        this.PlayableDirector.playableAsset = (PlayableAsset) asset;
        this._timelineAsset = asset;
        timelineAssetLoaded = true;
      }), (Action) (() => this.OnLoadFailed("[OnLoadFailed]=>加载TimelineAsset失败，Path=" + assetResPath)));
      ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ => timelineAssetLoaded))), (Action<long>) (_ => base.CheckTimelineAsset()));
    }
  }

  protected override void UpdateTimelineAsset()
  {
    foreach (PlayableBinding output in this.PlayableDirector.playableAsset.outputs)
    {
      Match match = Regex.Match(output.streamName, "^P_(.*)");
      if (match.Success && match.Groups.Count > 1)
      {
        string configID = match.Groups[1].Value;
        BeObject appearObject = this._spawnerAppear.GetAppearObject(this._waveID, configID);
        if ((bool) (UnityEngine.Object) appearObject && appearObject.beUnit != null)
        {
          this._enemyUIDs.TryAdd(configID, new SpawnerAppearEnemy()
          {
            Appear = this._spawnerAppear,
            WaveID = this._waveID
          });
          this._bindingDataDic.TryAdd(appearObject.beUnit.UID, new BindingData()
          {
            Director = this.PlayableDirector,
            Binding = output
          });
          TimelineManager.SetAnimatorTrackBinding(this.PlayableDirector, output, appearObject);
          TimelineManager.SetCharacterEventPlayableBinding(this.PlayableDirector, output, appearObject);
          TimelineManager.SetBeObjectEventTrackBinding(this.PlayableDirector, output, appearObject);
        }
      }
    }
    base.UpdateTimelineAsset();
  }

  protected override void OnPlayBefore()
  {
    this.CommonEntityObject.transform.SetPositionAndRotation(this._spawnerAppear.GetAppearTimeLineObjectTargetPos(this._waveID), this._spawnerAppear.GetTimeLineLinkEntityRot(this._waveID));
    base.OnPlayBefore();
  }

  protected override void ExitTimeline()
  {
    this.UnloadAssets();
    TimelineManager.SetEnemyAIActive(this._enemyUIDs);
    base.ExitTimeline();
  }

  protected override void ResetData()
  {
    this._enemyUIDs?.Clear();
    this._bindingDataDic?.Clear();
    this._enemyUIDs = (Dictionary<string, SpawnerAppearEnemy>) null;
    this._spawnerAppear = (ISpawnerAppear) null;
    this._bindingDataDic = (Dictionary<int, BindingData>) null;
    base.ResetData();
  }

  private bool TryGetAssetResPath(out string assetResPath)
  {
    assetResPath = string.Empty;
    if (this._timelineSht.LinkTimeline[0] == 0)
      return false;
    assetResPath = AssetPathUtility.GetTimelineFullPath(this._timelineSht.LinkTimeline[0]);
    return !assetResPath.StringIsNull();
  }

  private void UnloadAssets()
  {
    if (!(bool) (UnityEngine.Object) this._timelineAsset)
      return;
    ResourceManager.UnloadAsset((object) this._timelineAsset);
    this._timelineAsset = (TimelineAsset) null;
  }
}
