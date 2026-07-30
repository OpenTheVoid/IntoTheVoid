// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Roll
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

[DefaultAbilityIndex(102)]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Action")]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
public class Roll : Ability
{
  private RaycastHit m_RaycastHit;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorRollComplete", new Action(this.OnComplete));
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_CharacterLocomotion.Grounded && (double) Vector3.Angle(this.m_CharacterLocomotion.Up, this.m_CharacterLocomotion.GroundRaycastHit.normal) <= (double) this.m_CharacterLocomotion.SlopeLimit;
  }

  protected override void AbilityStarted() => base.AbilityStarted();

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    switch (startingAbility)
    {
      case HeightChange _:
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

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorRollComplete", new Action(this.OnComplete));
  }
}
