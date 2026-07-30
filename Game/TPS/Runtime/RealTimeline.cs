// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RealTimeline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TPS.Spawner;
using TPSFramework;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class RealTimeline : TimelineBase, ITimelineInterface
{
  private readonly bool _hideEntity;
  private Dictionary<int, BindingData> _bindingDataDic;
  private Dictionary<string, SpawnerPerformerGroup> _enemyUIDs;

  public RealTimeline(
    int resID,
    bool hideEntity = true,
    Action onLoadTimelineCb = null,
    Action onStopTimelineCb = null)
    : base(resID, onLoadTimelineCb, onStopTimelineCb)
  {
    this._hideEntity = hideEntity;
    this._bindingDataDic = new Dictionary<int, BindingData>();
    this._enemyUIDs = new Dictionary<string, SpawnerPerformerGroup>();
  }

  public Dictionary<int, BindingData> BindingDataDic
  {
    get => this._bindingDataDic ?? (this._bindingDataDic = new Dictionary<int, BindingData>());
  }

  protected override void UpdateTimelineAsset()
  {
    SpawnerPerformerGroup performerGroup = TimelineManager.GetPerformerGroup();
    foreach (PlayableBinding output in this.PlayableDirector.playableAsset.outputs)
    {
      TimelineManager.SetTrackBinding(this.PlayableDirector, output);
      if ((bool) (UnityEngine.Object) performerGroup)
      {
        Match match = Regex.Match(output.streamName, "^P_(.*)");
        if (match.Success && match.Groups.Count > 1)
        {
          string uid = match.Groups[1].Value;
          BeObject objectById = performerGroup.GetObjectById(uid);
          if ((bool) (UnityEngine.Object) objectById && objectById.beUnit != null)
          {
            this._enemyUIDs.TryAdd(uid, performerGroup);
            this._bindingDataDic.TryAdd(objectById.beUnit.UID, new BindingData()
            {
              Director = this.PlayableDirector,
              Binding = output
            });
            TimelineManager.SetEnemyBinding(this.PlayableDirector, output, uid, performerGroup);
          }
        }
      }
    }
    base.UpdateTimelineAsset();
  }

  protected override void ExitTimeline()
  {
    TimelineManager.SetEnemyAIActive(this._enemyUIDs);
    TimelineManager.SetCinemachineBrainEnabled(false);
    if ((bool) (UnityEngine.Object) this.CommonEntityObject && this._hideEntity)
      EntityExtension.HideEntityWithLoading(this.CommonEntityObject.Id);
    this.ExecuteStopEvent();
  }

  protected override void ResetData()
  {
    this._enemyUIDs?.Clear();
    this._bindingDataDic?.Clear();
    this._enemyUIDs = (Dictionary<string, SpawnerPerformerGroup>) null;
    this._bindingDataDic = (Dictionary<int, BindingData>) null;
    base.ResetData();
  }
}
