// Decompiled with JetBrains decompiler
// Type: AnimatorEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class AnimatorEventPlayable : PlayableAsset
{
  private AnimatorEventBehaviour _animatorEventBehaviour;
  public AnimatorEventTrackType type;
  public string paramName;
  [DisplayCondition("type", AnimatorEventTrackType.IntType, ConditionType.Equal, DisplayType.Hidden, null)]
  public int paramIntValue;
  [DisplayCondition("type", AnimatorEventTrackType.BoolType, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool paramBoolValue;
  [DisplayCondition("type", AnimatorEventTrackType.FloatType, ConditionType.Equal, DisplayType.Hidden, null)]
  public float paramFloatValue;
  [NonSerialized]
  public AnimatorEventTrack track;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<AnimatorEventBehaviour> playable = ScriptPlayable<AnimatorEventBehaviour>.Create(graph);
    AnimatorEventBehaviour behaviour = playable.GetBehaviour();
    this._animatorEventBehaviour = behaviour;
    behaviour.Animator = this.GetAnimator(graph, this.track);
    behaviour.Type = this.type;
    behaviour.ParamName = this.paramName;
    behaviour.ParamIntValue = this.paramIntValue;
    behaviour.ParamBoolValue = this.paramBoolValue;
    behaviour.ParamFloatValue = this.paramFloatValue;
    return (Playable) playable;
  }

  private Animator GetAnimator(PlayableGraph graph, AnimatorEventTrack animatorEventTrack)
  {
    if (!graph.IsValid())
      return (Animator) null;
    PlayableDirector resolver = graph.GetResolver() as PlayableDirector;
    if ((UnityEngine.Object) resolver == (UnityEngine.Object) null || (UnityEngine.Object) animatorEventTrack == (UnityEngine.Object) null)
      return (Animator) null;
    return resolver.GetGenericBinding((UnityEngine.Object) animatorEventTrack) is Animator genericBinding ? genericBinding : (Animator) null;
  }
}
