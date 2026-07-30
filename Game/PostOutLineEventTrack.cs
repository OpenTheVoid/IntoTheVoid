// Decompiled with JetBrains decompiler
// Type: PostOutLineEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.485f, 0.1f, 0.117f)]
[TrackClipType(typeof (PostOutLineEventPlayable))]
public class PostOutLineEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<PostOutLineEventBehaviour> playable = ScriptPlayable<PostOutLineEventBehaviour>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<PostOutLineEventBehaviour>>(playable, inputCount);
    return (Playable) playable;
  }
}
