// Decompiled with JetBrains decompiler
// Type: TimelineSpeedBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class TimelineSpeedBehaviour : PlayableBehaviour
{
  public int ClickSpeed;
  public float HoldSpeed;
  public float HoldTime;
  public int IconID;
  public Vector2 IconPos;
  public float InvertSpeed;
  public float LastTime;
  public QTEType QteType;
  public int ReduceSpeed;
  public SkillType SkillType;
  public float TimeScale;
  public bool ShowLimit;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.IconID == 0)
      return;
    Playable rootPlayable = PlayableExtensions.GetGraph<Playable>(playable).GetRootPlayable(0);
    if (PlayableExtensions.GetSpeed<Playable>(rootPlayable) < 0.0)
    {
      PlayableExtensions.SetSpeed<Playable>(rootPlayable, 0.0);
    }
    else
    {
      PlayableExtensions.SetSpeed<Playable>(rootPlayable, (double) this.TimeScale);
      this.OpenQTEWindow(rootPlayable, this, (Action) (() => PlayableExtensions.SetSpeed<Playable>(rootPlayable, (double) this.TimeScale)));
    }
  }

  public override void OnGraphStop(Playable playable)
  {
    if (this.IconID == 0)
      return;
    PlayableGraph graph = PlayableExtensions.GetGraph<Playable>(playable);
    if (!graph.IsValid())
      return;
    Playable rootPlayable = graph.GetRootPlayable(0);
    if (!PlayableExtensions.IsValid<Playable>(rootPlayable))
      return;
    PlayableExtensions.SetSpeed<Playable>(rootPlayable, 1.0);
  }

  private void OpenQTEWindow(
    Playable playable,
    TimelineSpeedBehaviour timelineSpeedBehaviour,
    Action onLoadSuccess = null)
  {
    GlobalEvent.DispatchEvent("TimelineQTEStart", (object) playable, (object) timelineSpeedBehaviour, (object) onLoadSuccess);
  }
}
