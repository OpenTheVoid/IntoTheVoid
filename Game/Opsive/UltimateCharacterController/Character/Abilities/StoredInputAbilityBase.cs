// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.StoredInputAbilityBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

public abstract class StoredInputAbilityBase : Ability
{
  [Tooltip("The number of inputs to store when determining if the ability can start.")]
  [SerializeField]
  protected int m_MaxInputCount = 10;
  protected Vector2[] m_Inputs;
  protected int m_InputCount;
  protected int m_InputIndex = -1;
  protected int m_LastCanStartFrame = -1;
  private bool m_AccumulateInputs = true;

  public int MaxInputCount => this.m_MaxInputCount;

  protected abstract bool UseRawInput { get; }

  protected abstract bool RequireInput { get; }

  public override void Awake()
  {
    base.Awake();
    this.m_Inputs = new Vector2[this.m_MaxInputCount];
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnStoredInputAbilityResetStoredInputs", new Action(this.ResetStoredInputs));
  }

  public override void InactiveUpdate()
  {
    base.InactiveUpdate();
    if (!this.m_AccumulateInputs)
    {
      this.m_AccumulateInputs = true;
    }
    else
    {
      if (!this.m_CharacterLocomotion.Grounded)
        return;
      if (!this.m_CharacterLocomotion.Moving)
      {
        if (this.m_InputCount <= 0)
          return;
        --this.m_InputCount;
      }
      else
      {
        this.m_InputIndex = (this.m_InputIndex + 1) % this.m_MaxInputCount;
        this.m_Inputs[this.m_InputIndex] = this.UseRawInput ? this.m_CharacterLocomotion.RawInputVector : this.m_CharacterLocomotion.InputVector;
        if (this.m_InputIndex != this.m_InputCount)
          return;
        ++this.m_InputCount;
      }
    }
  }

  public override bool CanStartAbility()
  {
    if (this.m_LastCanStartFrame == Time.frameCount)
      return false;
    this.m_LastCanStartFrame = Time.frameCount;
    return base.CanStartAbility() && this.m_CharacterLocomotion.Grounded && (!this.RequireInput || this.m_InputCount != 0);
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_AccumulateInputs = false;
    this.ResetStoredInputs();
  }

  protected override void AbilityStopped(bool force) => this.AbilityStopped(force, true);

  protected void AbilityStopped(bool force, bool resetStoredInputs)
  {
    base.AbilityStopped(force);
    if (!resetStoredInputs)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnStoredInputAbilityResetStoredInputs");
  }

  private void OnGrounded(bool grounded)
  {
    if (grounded)
      return;
    this.ResetStoredInputs();
  }

  private void OnImmediateTransformChange(bool snapAnimator)
  {
    this.m_AccumulateInputs = false;
    this.ResetStoredInputs();
  }

  protected void ResetStoredInputs()
  {
    this.m_InputIndex = -1;
    this.m_InputCount = 0;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnStoredInputAbilityResetStoredInputs", new Action(this.ResetStoredInputs));
  }
}
