// Decompiled with JetBrains decompiler
// Type: CharacterEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class CharacterEventPlayable : PlayableAsset
{
  public bool isCharacter;
  [DisplayCondition("isCharacter", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public CharacterObject characterObject;
  [DisplayCondition("isCharacter", false, ConditionType.Equal, DisplayType.Hidden, null)]
  public BeObject beObject;
  [Header("控制角色显隐")]
  public bool setVisible = true;
  public bool isVisible = true;
  [Header("控制角色位置与旋转")]
  public bool setPosAndRot;
  public Vector3 finalPosition = Vector3.zero;
  public Quaternion finalRotation = Quaternion.identity;
  [Header("控制AI")]
  public bool activeAI;
  private CharacterEventBehaviour _characterEventBehaviour;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<CharacterEventBehaviour> playable = ScriptPlayable<CharacterEventBehaviour>.Create(graph);
    CharacterEventBehaviour behaviour = playable.GetBehaviour();
    this._characterEventBehaviour = behaviour;
    behaviour.characterObject = this.characterObject;
    behaviour.beObject = this.beObject;
    behaviour.isCharacter = this.isCharacter;
    behaviour.setVisible = this.setVisible;
    behaviour.isVisible = this.isVisible;
    behaviour.setPosAndRot = this.setPosAndRot;
    behaviour.finalPosition = this.finalPosition;
    behaviour.finalRotation = this.finalRotation;
    behaviour.activeAI = this.activeAI;
    return (Playable) playable;
  }

  public void ResetBehaviourData()
  {
    if (this._characterEventBehaviour == null)
      return;
    this._characterEventBehaviour.characterObject = this.characterObject;
    this._characterEventBehaviour.beObject = this.beObject;
    this._characterEventBehaviour.isCharacter = this.isCharacter;
    this._characterEventBehaviour.setVisible = this.setVisible;
    this._characterEventBehaviour.isVisible = this.isVisible;
    this._characterEventBehaviour.setPosAndRot = this.setPosAndRot;
    this._characterEventBehaviour.finalPosition = this.finalPosition;
    this._characterEventBehaviour.finalRotation = this.finalRotation;
    this._characterEventBehaviour.activeAI = this.activeAI;
  }
}
