// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StoryTimelineBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public abstract class StoryTimelineBase(
  TimelineSht timelineSht,
  Action onLoadTimelineCb = null,
  Action onStopTimelineCb = null) : CommonTimeline(timelineSht, onLoadTimelineCb, onStopTimelineCb)
{
  public override void EnterTimeline()
  {
    Singleton<TimelineManager>.GetInstance().RegisterDialogueCameraMoveFun(new TimelineManager.TimelineDelegateEvent(this.CameraMoveEvent));
    Singleton<TimelineManager>.GetInstance().RegisterDialogueCameraMoveEndFun(new TimelineManager.TimelineWithDialogueTypeDelegateEvent(this.DialogueExitEvent));
    base.EnterTimeline();
  }

  protected override void ExitTimeline()
  {
    TimelineManager.SetCinemachineBrainEnabled(false);
    Singleton<TimelineManager>.GetInstance().UnregisterDialogueCameraMoveFun(new TimelineManager.TimelineDelegateEvent(this.CameraMoveEvent));
    Singleton<TimelineManager>.GetInstance().UnregisterDialogueCameraMoveEndFun(new TimelineManager.TimelineWithDialogueTypeDelegateEvent(this.DialogueExitEvent));
    base.ExitTimeline();
  }

  protected abstract void CameraMoveEvent();

  protected abstract void DialogueExitEvent(DialogueType type);
}
