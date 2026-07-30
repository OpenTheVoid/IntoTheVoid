// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.RestrictRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Automatic)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
public class RestrictRotation : Ability
{
  [Tooltip("The number of degrees that the character can rotate between.")]
  [SerializeField]
  protected float m_Restriction = 45f;
  [Tooltip("Any offset that should be applied to the local y rotation.")]
  [SerializeField]
  protected float m_Offset;
  [Tooltip("Should the local y rotation of the look source be applied to the rotation?")]
  [SerializeField]
  protected bool m_RelativeLookSourceRotation;
  [Tooltip("Any offset that should be applied to the look source y rotation.")]
  [SerializeField]
  protected float m_LookSourceOffset;
  private ILookSource m_LookSource;

  public float Restriction
  {
    get => this.m_Restriction;
    set => this.m_Restriction = value;
  }

  public float Offset
  {
    get => this.m_Offset;
    set => this.m_Offset = value;
  }

  public bool RelativeLookSourceRotation
  {
    get => this.m_RelativeLookSourceRotation;
    set => this.m_RelativeLookSourceRotation = value;
  }

  public float LookSourceOffset
  {
    get => this.m_LookSourceOffset;
    set => this.m_LookSourceOffset = value;
  }

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  public override void ApplyRotation()
  {
    Quaternion rotation = this.m_Transform.rotation * Quaternion.Euler(this.m_CharacterLocomotion.DeltaRotation);
    Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up), rotation).eulerAngles;
    float offset = this.m_Offset;
    if (this.m_RelativeLookSourceRotation)
    {
      Quaternion quaternion = MathUtility.InverseTransformQuaternion(Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up), this.m_LookSource.Transform.rotation);
      offset += quaternion.eulerAngles.y + this.m_LookSourceOffset;
    }
    eulerAngles.y = MathUtility.ClampAngle(Mathf.Round((eulerAngles.y - offset) / this.m_Restriction) * this.m_Restriction) + offset;
    this.m_CharacterLocomotion.Torque = Quaternion.Slerp(this.m_Transform.rotation, MathUtility.TransformQuaternion(Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up), Quaternion.Euler(eulerAngles)), this.m_CharacterLocomotion.MotorRotationSpeed * Time.deltaTime) * Quaternion.Inverse(this.m_Transform.rotation);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }
}
