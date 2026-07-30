// Decompiled with JetBrains decompiler
// Type: ImpulseInAir
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using UnityEngine;

#nullable disable
public class ImpulseInAir : Ability
{
  private Vector3 _airborneAcceleration;
  private int isImpulsed;

  public override void Awake()
  {
    this.isImpulsed = 0;
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnImpulseInAir", new Action(this.LockAirborneAcceleration));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_GameObject, "OnCharacterLand", new Action<float>(this.RestoreAirborneAcceleration));
  }

  private void RestoreAirborneAcceleration(float height)
  {
    if (this.isImpulsed <= 0)
      return;
    this.m_CharacterLocomotion.MotorAirborneAcceleration = this._airborneAcceleration;
    this.isImpulsed = 0;
  }

  private void LockAirborneAcceleration()
  {
    ++this.isImpulsed;
    this._airborneAcceleration = this.m_CharacterLocomotion.MotorAirborneAcceleration;
    this.m_CharacterLocomotion.MotorAirborneAcceleration = Vector3.zero;
  }
}
