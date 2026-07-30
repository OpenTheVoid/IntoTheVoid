// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.AnimatorAudioStates.AnimatorAudioStateSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.StateSystem;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.AnimatorAudioStates;

[Preserve]
public abstract class AnimatorAudioStateSelector
{
  protected Item m_Item;
  protected GameObject m_Character;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected AnimatorAudioStateSet.AnimatorAudioState[] m_States;

  public virtual void Initialize(
    GameObject gameObject,
    UltimateCharacterLocomotion characterLocomotion,
    Item item,
    AnimatorAudioStateSet.AnimatorAudioState[] states)
  {
    this.m_Item = item;
    this.m_Character = characterLocomotion.gameObject;
    this.m_CharacterLocomotion = characterLocomotion;
    this.m_States = states;
  }

  public virtual void StartStopStateSelection(bool start)
  {
    int stateIndex = this.GetStateIndex();
    if (stateIndex == -1 || stateIndex >= this.m_States.Length)
      return;
    string stateName = this.m_States[stateIndex].StateName;
    if (string.IsNullOrEmpty(stateName))
      return;
    StateManager.SetState(this.m_Character, stateName, start);
  }

  public virtual int GetStateIndex() => -1;

  public virtual bool NextState() => true;

  protected bool IsStateValid(int index)
  {
    if (!this.m_States[index].AllowDuringMovement && this.m_CharacterLocomotion.Moving)
      return false;
    return !this.m_States[index].RequireGrounded || this.m_CharacterLocomotion.Grounded;
  }

  public virtual int GetAdditionalItemSubstateIndex() => 0;

  public virtual void OnDestroy()
  {
  }
}
