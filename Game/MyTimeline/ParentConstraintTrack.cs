// Decompiled with JetBrains decompiler
// Type: MyTimeline.ParentConstraintTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[TrackColor(0.4f, 0.7f, 0.9f)]
[TrackClipType(typeof (ParentConstraintClip))]
[TrackBindingType(typeof (ParentConstraint))]
public class ParentConstraintTrack : TrackAsset
{
  public string objectReferencePath;

  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    return (Playable) ScriptPlayable<ParentConstraintMixerBehaviour>.Create(graph, inputCount);
  }
}
