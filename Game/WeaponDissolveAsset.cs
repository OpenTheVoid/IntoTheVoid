// Decompiled with JetBrains decompiler
// Type: WeaponDissolveAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[Serializable]
public class WeaponDissolveAsset : PlayableAsset
{
  public int dissolveIndex;
  public DissolveInteractionType dissolveType;
  [NonSerialized]
  public TimelineClip owningClip;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
  {
    ScriptPlayable<WeaponDissolveBehavior> playable = ScriptPlayable<WeaponDissolveBehavior>.Create(graph);
    WeaponDissolveBehavior behaviour = playable.GetBehaviour();
    behaviour.dissolveIndex = this.dissolveIndex;
    behaviour.duration = (float) this.owningClip.duration;
    behaviour.dissolveType = this.dissolveType;
    return (Playable) playable;
  }
}
