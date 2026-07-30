// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.AlignToGravityZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
public class AlignToGravityZone : AlignToGravity
{
  private GravityZone[] m_GravityZones;
  private int m_GravityZoneCount;

  public void RegisterGravityZone(GravityZone gravityZone)
  {
    if (this.m_GravityZones == null)
      this.m_GravityZones = new GravityZone[1];
    else if (this.m_GravityZones.Length == this.m_GravityZoneCount)
      Array.Resize<GravityZone>(ref this.m_GravityZones, this.m_GravityZoneCount + 1);
    this.m_GravityZones[this.m_GravityZoneCount] = gravityZone;
    ++this.m_GravityZoneCount;
    if (this.IsActive)
      return;
    this.StartAbility();
  }

  public void UnregisterGravityZone(GravityZone gravityZone)
  {
    for (int index1 = 0; index1 < this.m_GravityZoneCount; ++index1)
    {
      if (!((UnityEngine.Object) this.m_GravityZones[index1] != (UnityEngine.Object) gravityZone))
      {
        for (int index2 = index1; index2 < this.m_GravityZoneCount - 1; ++index2)
          this.m_GravityZones[index2] = this.m_GravityZones[index2 + 1];
        --this.m_GravityZoneCount;
        this.m_GravityZones[this.m_GravityZoneCount] = (GravityZone) null;
        break;
      }
    }
    if (this.m_GravityZoneCount != 0)
      return;
    this.StopAbility();
  }

  public override void UpdateRotation()
  {
    Vector3 targetNormal = this.m_Stopping ? ((double) this.m_StopGravityDirection.sqrMagnitude > 0.0 ? -this.m_StopGravityDirection : -this.m_CharacterLocomotion.GravityDirection) : Vector3.zero;
    if (!this.m_Stopping)
    {
      Vector3 position = this.m_Transform.position;
      for (int index = 0; index < this.m_GravityZoneCount; ++index)
      {
        if (this.m_CharacterLocomotion.Grounded)
        {
          Vector3 gravityDirection = this.m_GravityZones[index].DetermineGravityDirection(position);
          if ((double) gravityDirection.sqrMagnitude > (double) targetNormal.sqrMagnitude)
            targetNormal = gravityDirection;
        }
        else
          targetNormal += this.m_GravityZones[index].DetermineGravityDirection(position);
      }
      if ((double) targetNormal.sqrMagnitude == 0.0)
        return;
      targetNormal.Normalize();
      this.m_CharacterLocomotion.GravityDirection = -targetNormal;
    }
    this.Rotate(targetNormal);
  }

  public override void WillTryStopAbility()
  {
    if (this.m_GravityZoneCount > 0)
      return;
    base.WillTryStopAbility();
  }

  public override bool CanStopAbility() => base.CanStopAbility() && this.m_GravityZoneCount == 0;

  public override bool CanForceStopAbility()
  {
    return base.CanForceStopAbility() && this.m_GravityZoneCount == 0;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_CharacterLocomotion.IsAbilityTypeActive<AlignToGround>())
      return;
    this.ResetAlignToGravity();
  }
}
