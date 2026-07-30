// Decompiled with JetBrains decompiler
// Type: ControlAnimationPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[Serializable]
public class ControlAnimationPlayable : PlayableAsset, ITimelineClipAsset
{
  [Header("陪跑资源设置")]
  public int resID;
  [Header("生成位置, 相对主Timeline位置,默认重合")]
  public Vector3 spawnOffset = Vector3.zero;

  public ClipCaps clipCaps => (ClipCaps) 0;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<ControlAnimationBehaviour> playable = ScriptPlayable<ControlAnimationBehaviour>.Create(graph);
    ControlAnimationBehaviour behaviour = playable.GetBehaviour();
    behaviour.resID = this.resID;
    behaviour.spawnOffset = this.spawnOffset;
    behaviour.owner = owner;
    return (Playable) playable;
  }
}
