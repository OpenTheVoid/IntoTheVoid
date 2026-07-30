// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StoryTimeline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class StoryTimeline(
  TimelineSht timelineSht,
  Action onLoadTimelineCb = null,
  Action onStopTimelineCb = null) : StoryTimelineBase(timelineSht, onLoadTimelineCb, onStopTimelineCb)
{
  private AnimatorEventController _animatorEventController;

  public TimelineController TimelineController { get; private set; }

  public override void EnterTimeline()
  {
    TimelineManager.SetTeamVisible(false);
    base.EnterTimeline();
  }

  protected override void OnPlayBefore()
  {
    this.TimelineController = this.CommonEntityObject.transform.GetComponentInChildren<TimelineController>();
    this._animatorEventController = this.CommonEntityObject.transform.GetComponentInChildren<AnimatorEventController>();
    this.PlayableDirector.extrapolationMode = DirectorWrapMode.Hold;
    base.OnPlayBefore();
  }

  protected override void ExitTimeline()
  {
    UniRx.Async.UniTaskExtensions.Forget(TimelineManager.AsyncSetTeamVisible(true));
    if ((bool) (UnityEngine.Object) this.TimelineController)
      this.TimelineController.Exit();
    if ((bool) (UnityEngine.Object) this._animatorEventController)
      this._animatorEventController.Exit();
    base.ExitTimeline();
  }

  protected override void CameraMoveEvent()
  {
    if ((bool) (UnityEngine.Object) this.TimelineController)
      this.TimelineController.SetSplitPause(false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("Dialogue_Tag_CameraShow", true);
  }

  protected override void DialogueExitEvent(DialogueType type)
  {
    if ((bool) (UnityEngine.Object) this.PlayableDirector && ((Behaviour) this.PlayableDirector).isActiveAndEnabled)
      this.PlayableDirector.extrapolationMode = DirectorWrapMode.None;
    if (!(bool) (UnityEngine.Object) this.TimelineController)
      return;
    this.TimelineController.SetLastSplit();
  }

  public override void ForceExitTimeline()
  {
    if (!(bool) (UnityEngine.Object) this.PlayableDirector)
      return;
    this.PlayableDirector.Stop();
  }
}
