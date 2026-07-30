// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.StateTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class StateTrigger : MonoBehaviour
{
  [Tooltip("The name of the state to activate/deactivate.")]
  [SerializeField]
  protected string m_StateName;
  [Tooltip("The delay before the state should be enabled.")]
  [SerializeField]
  protected float m_Delay;
  [Tooltip("The amount of time the state should be enabled for.")]
  [SerializeField]
  protected float m_Duration;
  [Tooltip("The LayerMask that the trigger can set the state of.")]
  [SerializeField]
  protected LayerMask m_LayerMask = (LayerMask) (1 << LayerManager.Character);
  [Tooltip("Should the state change only be applied to the character?")]
  [SerializeField]
  protected bool m_RequireCharacter = true;
  [Tooltip("Does the state require the character changing transforms?")]
  [SerializeField]
  protected bool m_CharacterTransformChange;
  [Tooltip("A set of AudioClips that can be played when the state is activated.")]
  [SerializeField]
  protected AudioClipSet m_ActivateAudioClipSet = new AudioClipSet();
  private ScheduledEventBase m_ActivateStateEvent;
  private List<GameObject> m_DeathDeactivations;

  public AudioClipSet ActivateAudioClipSet
  {
    get => this.m_ActivateAudioClipSet;
    set => this.m_ActivateAudioClipSet = value;
  }

  private void Awake()
  {
    if (!string.IsNullOrEmpty(this.m_StateName))
      return;
    this.enabled = false;
  }

  private void OnTriggerEnter(Collider other)
  {
    StateBehavior componentInParent;
    if (!MathUtility.InLayerMask(other.gameObject.layer, (int) this.m_LayerMask) || (!this.m_RequireCharacter || !((UnityEngine.Object) (componentInParent = (StateBehavior) other.GetComponentInParent<UltimateCharacterLocomotion>()) != (UnityEngine.Object) null)) && (this.m_RequireCharacter || !((UnityEngine.Object) (componentInParent = other.GetComponentInParent<StateBehavior>()) != (UnityEngine.Object) null)))
      return;
    this.m_ActivateStateEvent = SchedulerBase.Schedule<GameObject, bool>(this.m_Delay, new Action<GameObject, bool>(this.ChangeState), componentInParent.gameObject, true);
    this.m_ActivateAudioClipSet.PlayAudioClip((GameObject) null);
  }

  private void ChangeState(GameObject gameObject, bool activate)
  {
    StateManager.SetState(gameObject, this.m_StateName, activate);
    if (this.m_CharacterTransformChange)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) gameObject, "OnCharacterImmediateTransformChange", true);
    this.m_ActivateStateEvent = (ScheduledEventBase) null;
    int index;
    if (this.m_DeathDeactivations != null && (index = this.m_DeathDeactivations.IndexOf(gameObject)) > 0)
    {
      this.m_DeathDeactivations.RemoveAt(index);
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) gameObject, "OnRespawn", new Action(this.OnRespawn));
    }
    if (!activate || (double) this.m_Duration <= 0.0)
      return;
    SchedulerBase.Schedule<GameObject, bool>(this.m_Duration, new Action<GameObject, bool>(this.ChangeState), gameObject, false);
  }

  private void OnTriggerExit(Collider other)
  {
    StateBehavior componentInParent;
    if ((double) this.m_Duration > 0.0 || !MathUtility.InLayerMask(other.gameObject.layer, (int) this.m_LayerMask) || (!this.m_RequireCharacter || !((UnityEngine.Object) (componentInParent = (StateBehavior) other.GetComponentInParent<UltimateCharacterLocomotion>()) != (UnityEngine.Object) null)) && (this.m_RequireCharacter || !((UnityEngine.Object) (componentInParent = other.GetComponentInParent<StateBehavior>()) != (UnityEngine.Object) null)))
      return;
    if (this.m_ActivateStateEvent != null && this.m_ActivateStateEvent.Active)
    {
      SchedulerBase.Cancel(this.m_ActivateStateEvent);
      this.m_ActivateStateEvent = (ScheduledEventBase) null;
    }
    else
    {
      Health cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Health>(other.gameObject);
      if ((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null && !cachedParentComponent.IsAlive())
      {
        if (this.m_DeathDeactivations == null)
          this.m_DeathDeactivations = new List<GameObject>();
        if (this.m_DeathDeactivations.Contains(componentInParent.gameObject))
          return;
        this.m_DeathDeactivations.Add(componentInParent.gameObject);
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) componentInParent.gameObject, "OnRespawn", new Action(this.OnRespawn));
      }
      else
      {
        StateManager.SetState(componentInParent.gameObject, this.m_StateName, false);
        if (!this.m_CharacterTransformChange)
          return;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) componentInParent.gameObject, "OnCharacterImmediateTransformChange", true);
      }
    }
  }

  private void OnRespawn()
  {
    for (int index = this.m_DeathDeactivations.Count - 1; index > -1; --index)
    {
      StateManager.SetState(this.m_DeathDeactivations[index].gameObject, this.m_StateName, false);
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_DeathDeactivations[index].gameObject, nameof (OnRespawn), new Action(this.OnRespawn));
    }
    this.m_DeathDeactivations.Clear();
  }
}
