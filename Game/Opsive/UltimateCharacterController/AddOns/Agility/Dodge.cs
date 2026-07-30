// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Dodge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultAbilityIndex(101)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Jump")]
public class Dodge : Ability
{
  [Tooltip("Should the ability start when the movement input is pressed, released, and then pressed again?")]
  [SerializeField]
  protected bool m_DoubleMovementStart;
  [Tooltip("The double movement history will timeout after the specified number of seconds.")]
  [SerializeField]
  protected float m_DoubleMovementTimeout = 0.2f;
  [Tooltip("Does the character need to be aiming in order to dodge?")]
  [SerializeField]
  protected bool m_RequireAim = true;
  [Tooltip("Does the character need to have a target in order to dodge? The Aim Assist component is required if this value is true.")]
  [SerializeField]
  protected bool m_RequireTarget = true;
  [Tooltip("The direction that the ability should dodge if the character isn't moving.")]
  [SerializeField]
  protected Dodge.Direction m_NoVelocityDirection = Dodge.Direction.None;
  private AimAssist m_AimAssist;
  private Vector2[] m_InactiveInput = new Vector2[2];
  private float m_InactiveInputTime = -1f;
  private bool m_Aiming;
  private Dodge.Direction m_Direction;

  public bool DoubleMovementStart
  {
    get => this.m_DoubleMovementStart;
    set => this.m_DoubleMovementStart = value;
  }

  public float DoubleMovementTimeout
  {
    get => this.m_DoubleMovementTimeout;
    set => this.m_DoubleMovementTimeout = value;
  }

  public bool RequireAim
  {
    get => this.m_RequireAim;
    set => this.m_RequireAim = value;
  }

  public bool RequireTarget
  {
    get => this.m_RequireTarget;
    set => this.m_RequireTarget = value;
  }

  public Dodge.Direction NoVelocityDirection
  {
    get => this.m_NoVelocityDirection;
    set => this.m_NoVelocityDirection = value;
  }

  public override int AbilityIntData => (int) this.m_Direction;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorDodgeComplete", new Action(this.OnComplete));
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    if (!this.m_DoubleMovementStart || this.m_StartType == Ability.AbilityStartType.Automatic)
      return;
    Debug.LogWarning((object) "Warning: The start type on the Dodge ability should be set to Automatic if Double Movement Start is enabled.");
    this.m_StartType = Ability.AbilityStartType.Automatic;
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    if (lookSource != null)
      this.m_AimAssist = GameObjectExtensions.GetCachedComponent<AimAssist>(lookSource.GameObject);
    else
      this.m_AimAssist = (AimAssist) null;
  }

  public override void InactiveUpdate()
  {
    if (!this.m_DoubleMovementStart)
      return;
    if (!this.m_CharacterLocomotion.Grounded || this.m_RequireAim && !this.m_Aiming || this.m_RequireTarget && (UnityEngine.Object) this.m_AimAssist != (UnityEngine.Object) null && !this.m_AimAssist.HasTarget())
    {
      this.m_InactiveInputTime = -1f;
    }
    else
    {
      double sqrMagnitude1 = (double) this.m_InactiveInput[0].sqrMagnitude;
      float sqrMagnitude2 = this.m_InactiveInput[1].sqrMagnitude;
      if (sqrMagnitude1 > 0.0 && (double) sqrMagnitude2 == 0.0)
      {
        if ((double) this.m_InactiveInputTime + (double) this.m_DoubleMovementTimeout >= (double) Time.time)
          return;
        this.m_InactiveInput[0] = Vector2.zero;
        this.m_InactiveInputTime = -1f;
      }
      else
      {
        if ((double) sqrMagnitude2 <= 0.0 && (double) this.m_CharacterLocomotion.RawInputVector.sqrMagnitude <= 0.0)
          return;
        this.m_InactiveInput[0] = this.m_InactiveInput[1];
        this.m_InactiveInput[1] = this.m_CharacterLocomotion.RawInputVector;
        this.m_InactiveInputTime = Time.time;
      }
    }
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || !this.m_CharacterLocomotion.Grounded || this.m_RequireAim && !this.m_Aiming || this.m_RequireTarget && (UnityEngine.Object) this.m_AimAssist != (UnityEngine.Object) null && !this.m_AimAssist.HasTarget())
      return false;
    Vector3 locomotionVelocity = this.m_CharacterLocomotion.LocalLocomotionVelocity with
    {
      y = 0.0f
    };
    return (this.m_NoVelocityDirection != Dodge.Direction.None || (double) locomotionVelocity.sqrMagnitude != 0.0) && (!this.m_DoubleMovementStart || (double) this.m_InactiveInput[0].sqrMagnitude != 0.0 && (double) this.m_InactiveInput[1].sqrMagnitude <= 0.0 && !(this.m_InactiveInput[0] != this.m_CharacterLocomotion.RawInputVector));
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    Vector3 locomotionVelocity = this.m_CharacterLocomotion.LocalLocomotionVelocity;
    this.m_CharacterLocomotion.AddForce(this.m_CharacterLocomotion.LocalLocomotionVelocity.normalized * 50f);
    if ((double) locomotionVelocity.sqrMagnitude == 0.0)
    {
      this.m_Direction = this.m_NoVelocityDirection;
    }
    else
    {
      Vector2 vector2 = this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true) ? this.m_CharacterLocomotion.InputVector : this.m_CharacterLocomotion.RawInputVector;
      if ((double) Mathf.Abs(vector2.x) >= (double) Mathf.Abs(vector2.y))
      {
        if ((double) vector2.x < 0.0)
          this.m_Direction = Dodge.Direction.Left;
        else
          this.m_Direction = Dodge.Direction.Right;
      }
      else if ((double) vector2.y > 0.0)
        this.m_Direction = Dodge.Direction.Forward;
      else
        this.m_Direction = Dodge.Direction.Backward;
    }
  }

  public override void Update()
  {
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
  }

  private void OnComplete() => this.StopAbility();

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_InactiveInput[0] = this.m_InactiveInput[1] = Vector2.zero;
    this.m_InactiveInputTime = -1f;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorDodgeComplete", new Action(this.OnComplete));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }

  public enum Direction
  {
    Left,
    Right,
    Forward,
    Backward,
    None,
  }
}
