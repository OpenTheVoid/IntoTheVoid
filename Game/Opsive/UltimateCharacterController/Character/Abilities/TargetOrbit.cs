// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.TargetOrbit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Automatic)]
[DefaultStopType(Ability.AbilityStopType.Automatic)]
public class TargetOrbit : Ability
{
  [Tooltip("Should the ability use the aim assist target?")]
  [SerializeField]
  protected bool m_UseAimAssistTarget;
  [Tooltip("Specifies the target transform if the aim assist target is not used.")]
  [SerializeField]
  protected Transform m_Target;
  private AimAssist m_AimAssist;

  public bool UseAimAssistTarget
  {
    get => this.m_UseAimAssistTarget;
    set => this.m_UseAimAssistTarget = value;
  }

  public override bool IsConcurrent => true;

  private Transform Target
  {
    get
    {
      return !this.m_UseAimAssistTarget || !((UnityEngine.Object) this.m_AimAssist != (UnityEngine.Object) null) || !this.m_AimAssist.HasTarget() ? this.m_Target : this.m_AimAssist.Target;
    }
  }

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    if (lookSource == null)
      this.m_AimAssist = (AimAssist) null;
    else
      this.m_AimAssist = GameObjectExtensions.GetCachedComponent<AimAssist>(lookSource.GameObject);
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && (UnityEngine.Object) this.Target != (UnityEngine.Object) null;
  }

  public override void ApplyPosition()
  {
    if ((double) Mathf.Abs(this.m_CharacterLocomotion.InputVector.y) > 9.9999997473787516E-05 || (double) this.m_CharacterLocomotion.RawInputVector.sqrMagnitude == 0.0)
      return;
    Quaternion rotation = Quaternion.LookRotation((this.Target.position - (this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection)).normalized, this.m_CharacterLocomotion.Up);
    this.m_CharacterLocomotion.MoveDirection = MathUtility.TransformDirection(MathUtility.InverseTransformDirection(this.m_CharacterLocomotion.MoveDirection, rotation) with
    {
      z = 0.0f
    }, rotation);
  }

  public override bool CanStopAbility() => (UnityEngine.Object) this.Target == (UnityEngine.Object) null;

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }
}
