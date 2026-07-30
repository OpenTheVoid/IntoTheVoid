// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.Combat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

[RecommendedMovementType(typeof (Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Combat))]
[RecommendedMovementType(typeof (FourLegged))]
[AddState("Zoom", "edafe89541fb59d4dba60703f5b1574a")]
public class Combat : ThirdPerson
{
  private bool m_RotateWithCharacter;

  public override void AttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    base.AttachCharacter(character);
    if (!((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    this.m_RotateWithCharacter = false;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediatePosition)
  {
    if (this.m_RotateWithCharacter)
      this.m_CharacterRotation = this.m_CharacterTransform.rotation;
    else
      this.m_Yaw += horizontalMovement;
    return base.Rotate(horizontalMovement, verticalMovement, immediatePosition);
  }

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (!(ability is MoveTowards))
      return;
    this.m_RotateWithCharacter = active;
    if (!this.m_RotateWithCharacter)
      return;
    this.m_Yaw = 0.0f;
  }
}
