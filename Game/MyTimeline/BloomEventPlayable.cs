// Decompiled with JetBrains decompiler
// Type: MyTimeline.BloomEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[Serializable]
public sealed class BloomEventPlayable : PlayableAsset, ITimelineClipAsset
{
  public BloomEventBehaviour template = new BloomEventBehaviour();

  public ClipCaps clipCaps => (ClipCaps) 16 /*0x10*/;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    return (Playable) ScriptPlayable<BloomEventBehaviour>.Create(graph, this.template);
  }
}
