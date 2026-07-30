// Decompiled with JetBrains decompiler
// Type: BeObjectEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class BeObjectEventPlayable : PlayableAsset
{
  private BeObjectEventBehaviour _beObjectEventBehaviour;
  public bool isCharacter;
  [Header("是否控制角色显隐")]
  public bool setVisible;
  [DisplayCondition("setVisible", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool visible;
  [Header("是否控制角色位置与旋转")]
  public bool setPosAndRot;
  [DisplayCondition("setPosAndRot", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool setOriginalPosAndRot;
  [DisplayCondition("setPosAndRot", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public Vector3 position = Vector3.zero;
  [DisplayCondition("setPosAndRot", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public Quaternion rotation = Quaternion.identity;
  [Header("是否控制缩放")]
  public bool setScale;
  [DisplayCondition("setScale", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool setOriginalScale;
  [DisplayCondition("setScale", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public Vector3 scale = Vector3.one;
  [Header("是否控制AI")]
  public bool setAI;
  [DisplayCondition("setAI", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool activeAI;
  [Header("是否控制LOD")]
  public bool setLOD;
  [DisplayCondition("setLOD", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool activeLOD;
  [Header("是否解绑其他轨道上的对象")]
  public bool disband;
  [NonSerialized]
  public BeObjectEventTrack track;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<BeObjectEventBehaviour> playable = ScriptPlayable<BeObjectEventBehaviour>.Create(graph);
    BeObjectEventBehaviour behaviour = playable.GetBehaviour();
    this._beObjectEventBehaviour = behaviour;
    behaviour.Track = this.track;
    behaviour.IsCharacter = this.isCharacter;
    behaviour.SetVisible = this.setVisible;
    behaviour.Visible = this.visible;
    behaviour.SetPosAndRot = this.setPosAndRot;
    behaviour.Position = this.position;
    behaviour.Rotation = this.rotation;
    behaviour.SetAI = this.setAI;
    behaviour.ActiveAI = this.activeAI;
    behaviour.Disband = this.disband;
    behaviour.SetOriginalPosAndRot = this.setOriginalPosAndRot;
    behaviour.SetScale = this.setScale;
    behaviour.SetOriginalScale = this.setOriginalScale;
    behaviour.Scale = this.scale;
    behaviour.SetLOD = this.setLOD;
    behaviour.ActiveLOD = this.activeLOD;
    behaviour.PlayableDirector = owner.transform.GetComponentInChildren<PlayableDirector>();
    return (Playable) playable;
  }
}
