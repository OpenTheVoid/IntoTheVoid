// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.AnimatedInteractable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class AnimatedInteractable : MonoBehaviour, IInteractableTarget, IInteractableMessage
{
  [Tooltip("Can the interactable be interacted with only once?")]
  [SerializeField]
  protected bool m_SingleInteract;
  [Tooltip("The bool parameter name that should be changed when interacted with. Can be empty.")]
  [SerializeField]
  protected string m_BoolParameter;
  [Tooltip("The value to set the bool to when interacted with. Only used if the bool parameter is not empty.")]
  [SerializeField]
  protected bool m_BoolInteractValue = true;
  [Tooltip("The UI message that should be displayed when the bool is enabled.")]
  [SerializeField]
  protected string m_BoolEnabledMessage;
  [Tooltip("The UI message that should be displayed when the bool is disabled.")]
  [SerializeField]
  protected string m_BoolDisabledMessage;
  [Tooltip("Should the bool interact value be toggled after an interact?")]
  [SerializeField]
  protected bool m_ToggleBoolInteractValue = true;
  [Tooltip("The trigger parameter name that should be set when interacted with. Can be empty.")]
  [SerializeField]
  protected string m_TriggerParameter;
  [Tooltip("An array of audio clips that can be played when the interaction starts.")]
  [SerializeField]
  protected AudioClip[] m_InteractAudioClips;
  private GameObject m_GameObject;
  private Animator m_Animator;
  private AnimatedInteractable[] m_AnimatedInteractables;
  protected bool m_HasInteracted;
  private int m_BoolParameterHash;
  private int m_TriggerParameterHash;
  private int m_AudioClipIndex = -1;
  private bool m_ActiveBoolInteractable;

  public bool ActiveBoolInteractable => this.m_ActiveBoolInteractable;

  protected virtual void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Animator = this.GetComponent<Animator>();
    if (!string.IsNullOrEmpty(this.m_BoolParameter))
      this.m_BoolParameterHash = Animator.StringToHash(this.m_BoolParameter);
    if (!string.IsNullOrEmpty(this.m_TriggerParameter))
      this.m_TriggerParameterHash = Animator.StringToHash(this.m_TriggerParameter);
    AnimatedInteractable[] components = this.GetComponents<AnimatedInteractable>();
    if (components.Length <= 1)
      return;
    this.m_AnimatedInteractables = new AnimatedInteractable[components.Length - 1];
    int index1 = 0;
    for (int index2 = 0; index2 < components.Length; ++index2)
    {
      if (!((UnityEngine.Object) components[index2] == (UnityEngine.Object) this))
        this.m_AnimatedInteractables[index1] = components[index2];
    }
  }

  public bool CanInteract(GameObject character) => !this.m_HasInteracted || !this.m_SingleInteract;

  public void Interact(GameObject character) => throw new NotImplementedException();

  public void Interact(GameObject character, int selectIndex)
  {
    this.InteractionLogic(character, selectIndex);
  }

  protected virtual void InteractionLogic(GameObject character, int selectIndex)
  {
    if (this.m_BoolParameterHash != 0)
    {
      if (this.m_AnimatedInteractables != null)
      {
        for (int index = 0; index < this.m_AnimatedInteractables.Length; ++index)
        {
          if (this.m_AnimatedInteractables[index].ActiveBoolInteractable)
          {
            this.m_AnimatedInteractables[index].Interact(character, selectIndex);
            return;
          }
        }
      }
      this.m_Animator.SetBool(this.m_BoolParameterHash, this.m_BoolInteractValue);
      if (this.m_ToggleBoolInteractValue)
      {
        this.m_BoolInteractValue = !this.m_BoolInteractValue;
        this.m_ActiveBoolInteractable = !this.m_ActiveBoolInteractable;
      }
    }
    if (this.m_TriggerParameterHash != 0)
      this.m_Animator.SetTrigger(this.m_TriggerParameterHash);
    if (this.m_InteractAudioClips.Length != 0)
    {
      this.m_AudioClipIndex = (this.m_AudioClipIndex + 1) % this.m_InteractAudioClips.Length;
      AudioManager.Play(this.m_GameObject, this.m_InteractAudioClips[this.m_AudioClipIndex]);
    }
    this.m_HasInteracted = true;
  }

  public void ResetInteract()
  {
    this.m_HasInteracted = false;
    this.m_AudioClipIndex = -1;
    this.m_Animator.Rebind();
  }

  public string AbilityMessage()
  {
    if (this.m_BoolParameterHash == 0)
      return string.Empty;
    if (this.m_AnimatedInteractables != null)
    {
      for (int index = 0; index < this.m_AnimatedInteractables.Length; ++index)
      {
        if (this.m_AnimatedInteractables[index].ActiveBoolInteractable)
          return this.m_AnimatedInteractables[index].AbilityMessage();
      }
    }
    return !this.m_BoolInteractValue ? this.m_BoolDisabledMessage : this.m_BoolEnabledMessage;
  }
}
