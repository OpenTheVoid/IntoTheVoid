// Decompiled with JetBrains decompiler
// Type: CameraControlTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.328f, 0.238f, 0.832f)]
[TrackClipType(typeof (CameraControlPlayable))]
public class CameraControlTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<CameraControlBehaviour> playable = ScriptPlayable<CameraControlBehaviour>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<CameraControlBehaviour>>(playable, inputCount);
    return (Playable) playable;
  }
}
