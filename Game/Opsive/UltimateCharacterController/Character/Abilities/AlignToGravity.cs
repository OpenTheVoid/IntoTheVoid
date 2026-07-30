// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.AlignToGravity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

public abstract class AlignToGravity : Ability
{
  [Tooltip("Specifies the speed that the character can rotate to align to the ground.")]
  [SerializeField]
  protected float m_RotationSpeed = 10f;
  [Tooltip("The direction of gravit that should be set when the ability stops. Set to Vector3.zero to disable.")]
  [SerializeField]
  protected Vector3 m_StopGravityDirection = Vector3.zero;
  protected bool m_Stopping;
  private bool m_StoppingFromUpdate;
  private float m_Epsilon = 1f - Mathf.Epsilon;
  private ScheduledEventBase m_AlignToGravityReset;

  public float RotationSpeed
  {
    get => this.m_RotationSpeed;
    set => this.m_RotationSpeed = value;
  }

  public Vector3 StopGravityDirection
  {
    get => this.m_StopGravityDirection;
    set => this.m_StopGravityDirection = value;
  }

  public override bool Enabled
  {
    get => base.Enabled;
    set
    {
      this.m_Enabled = value;
      if (this.m_Enabled || !this.IsActive)
        return;
      this.StopAbility();
    }
  }

  public override bool IsConcurrent => true;

  public override bool CanStayActivatedOnDeath => true;

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if (this.m_AlignToGravityReset != null)
      SchedulerBase.Cancel(this.m_AlignToGravityReset);
    this.m_CharacterLocomotion.AlignToGravity = true;
    this.m_Stopping = false;
    this.m_StoppingFromUpdate = false;
  }

  protected void Rotate(Vector3 targetNormal)
  {
    Quaternion quaternion1 = Quaternion.Euler(this.m_CharacterLocomotion.DeltaRotation);
    Quaternion quaternion2 = this.m_Transform.rotation * quaternion1;
    Vector3 forward = quaternion2 * Vector3.forward - Vector3.Dot(quaternion2 * Vector3.forward, targetNormal) * targetNormal;
    if ((double) forward.sqrMagnitude <= 9.9999997473787516E-05)
      return;
    Quaternion quaternion3;
    if ((UnityEngine.Object) this.m_CharacterLocomotion.Platform == (UnityEngine.Object) null && !this.m_Stopping)
    {
      float t = this.m_RotationSpeed * this.m_CharacterLocomotion.TimeScale * Time.timeScale * Time.deltaTime;
      quaternion3 = Quaternion.Slerp(quaternion2, Quaternion.LookRotation(forward, targetNormal), t);
    }
    else
      quaternion3 = Quaternion.LookRotation(forward, targetNormal);
    this.m_CharacterLocomotion.DeltaRotation = (quaternion1 * (Quaternion.Inverse(quaternion2) * quaternion3)).eulerAngles;
  }

  public override void LateUpdate()
  {
    base.LateUpdate();
    if (!this.m_Stopping)
      return;
    this.m_StoppingFromUpdate = true;
    this.StopAbility();
    this.m_StoppingFromUpdate = false;
  }

  public override void WillTryStopAbility()
  {
    base.WillTryStopAbility();
    if ((double) this.m_StopGravityDirection.sqrMagnitude > 0.0)
      this.m_CharacterLocomotion.GravityDirection = this.m_StopGravityDirection.normalized;
    this.m_Stopping = true;
    this.m_CharacterLocomotion.SmoothGravityYawDelta = false;
  }

  public override bool CanStopAbility()
  {
    return this.m_StoppingFromUpdate && ((double) this.m_StopGravityDirection.sqrMagnitude == 0.0 || (double) Vector3.Dot(this.m_Transform.rotation * Vector3.up, -this.m_StopGravityDirection) >= (double) this.m_Epsilon);
  }

  protected void ResetAlignToGravity()
  {
    if ((double) this.m_StopGravityDirection.sqrMagnitude > 0.0)
      this.m_CharacterLocomotion.GravityDirection = this.m_StopGravityDirection.normalized;
    this.m_AlignToGravityReset = SchedulerBase.Schedule(Time.deltaTime * 2f, new Action(this.DoAlignToGravityReset));
  }

  private void DoAlignToGravityReset()
  {
    this.m_CharacterLocomotion.AlignToGravity = false;
    this.m_AlignToGravityReset = (ScheduledEventBase) null;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_CharacterLocomotion.SmoothGravityYawDelta = true;
  }
}
