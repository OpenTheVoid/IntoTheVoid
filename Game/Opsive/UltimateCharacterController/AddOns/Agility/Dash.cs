// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Dash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultAbilityIndex(201)]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Action")]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
public class Dash : Ability
{
  [Tooltip("Specifies the cast distance to ensure there is enough space for the character to roll.")]
  [SerializeField]
  protected float m_StartCastDistance = 2f;
  [Tooltip("Start the roll ability if the character falls from a height greater than the specified value. Set to -1 to disable the falling roll.")]
  [SerializeField]
  protected float m_RollFallHeight = 3.5f;
  private bool m_LandingRoll;
  private Dash.RollType m_RollType = Dash.RollType.Forward;
  private bool m_InFirstPersonPerspective;
  private RaycastHit m_RaycastHit;

  public float StartCastDistance
  {
    get => this.m_StartCastDistance;
    set => this.m_StartCastDistance = value;
  }

  public float RollFallHeight
  {
    get => this.m_RollFallHeight;
    set => this.m_RollFallHeight = value;
  }

  public override int AbilityIntData => (int) this.m_RollType;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorRollComplete", new Action(this.OnComplete));
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_CharacterLocomotion.Grounded;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_CharacterLocomotion.AddForce(this.m_CharacterLocomotion.transform.forward.normalized * 70f, 1);
    if (this.m_LandingRoll)
      this.m_RollType = Dash.RollType.Land;
    else if (((double) this.m_CharacterLocomotion.InputVector.sqrMagnitude <= 0.0 ? 0 : ((double) Mathf.Abs(this.m_CharacterLocomotion.InputVector.x) >= (double) Mathf.Abs(this.m_CharacterLocomotion.InputVector.y) ? 1 : 0)) != 0)
    {
      if ((double) this.m_CharacterLocomotion.InputVector.x < 0.0)
        this.m_RollType = Dash.RollType.Left;
      else
        this.m_RollType = Dash.RollType.Right;
    }
    else
      this.m_RollType = Dash.RollType.Forward;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    switch (startingAbility)
    {
      case Jump _:
      case StoredInputAbilityBase _:
        return true;
      default:
        return startingAbility is ItemAbility;
    }
  }

  public override void Update()
  {
  }

  private void OnComplete() => this.StopAbility();

  protected override void AbilityStopped(bool force) => base.AbilityStopped(force);

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorRollComplete", new Action(this.OnComplete));
  }

  private enum RollType
  {
    Left,
    Right,
    Forward,
    Land,
  }
}
