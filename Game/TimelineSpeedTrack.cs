// Decompiled with JetBrains decompiler
// Type: TimelineSpeedTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackClipType(typeof (TimelineSpeedPlayable))]
public class TimelineSpeedTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<TimelineSpeedBehaviour> playable = ScriptPlayable<TimelineSpeedBehaviour>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<TimelineSpeedBehaviour>>(playable, inputCount);
    return (Playable) playable;
  }
}
