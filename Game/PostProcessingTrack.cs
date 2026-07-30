// Decompiled with JetBrains decompiler
// Type: PostProcessingTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.485f, 0.0f, 0.485f)]
[TrackClipType(typeof (PostProcessingPlayable))]
public class PostProcessingTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<PostProcessingBehavior> playable = ScriptPlayable<PostProcessingBehavior>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<PostProcessingBehavior>>(playable, inputCount);
    return (Playable) playable;
  }
}
