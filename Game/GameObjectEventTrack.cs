// Decompiled with JetBrains decompiler
// Type: GameObjectEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(1f, 0.98f, 0.8f)]
[TrackClipType(typeof (GameObjectEventPlayable))]
[TrackBindingType(typeof (GameObject))]
public class GameObjectEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<GameObjectEventBehaviour> playable = ScriptPlayable<GameObjectEventBehaviour>.Create(graph, inputCount);
    PlayableExtensions.SetInputCount<ScriptPlayable<GameObjectEventBehaviour>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
    {
      if (clip.asset is GameObjectEventPlayable asset)
        asset.track = this;
    }
    return (Playable) playable;
  }
}
