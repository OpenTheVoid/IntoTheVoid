// Decompiled with JetBrains decompiler
// Type: EffectEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class EffectEventPlayable : PlayableAsset
{
  [HideInInspector]
  public CharacterObject characterObject;
  public EffectParentType effectParentType;
  public int effectID;
  [DisplayCondition("effectParentType", EffectParentType.Character, ConditionType.Equal, DisplayType.Hidden, null)]
  public TPSData.PointType point;
  [DisplayCondition("effectParentType", EffectParentType.Character, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool effectFollow;
  public bool isLocalRot;
  public Vector3 effectRot;
  public Vector3 effectPos;
  public float speed = 1f;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<EffectEventBehaviour> playable = ScriptPlayable<EffectEventBehaviour>.Create(graph);
    EffectEventBehaviour behaviour = playable.GetBehaviour();
    behaviour.EffectParentType = this.effectParentType;
    behaviour.EffectID = this.effectID;
    behaviour.EffectFollow = this.effectFollow;
    behaviour.Point = this.point;
    behaviour.IsLocalRot = this.isLocalRot;
    behaviour.EffectRot = this.effectRot;
    behaviour.EffectPos = this.effectPos;
    behaviour.Speed = this.speed;
    return (Playable) playable;
  }
}
