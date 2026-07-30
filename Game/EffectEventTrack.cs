// Decompiled with JetBrains decompiler
// Type: EffectEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.167f, 0.932f, 0.253f)]
[TrackClipType(typeof (EffectEventPlayable))]
public class EffectEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<EffectEventBehaviour> playable = ScriptPlayable<EffectEventBehaviour>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<EffectEventBehaviour>>(playable, inputCount);
    return (Playable) playable;
  }
}
