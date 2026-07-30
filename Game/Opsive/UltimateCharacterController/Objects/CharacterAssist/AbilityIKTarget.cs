// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.AbilityIKTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class AbilityIKTarget : MonoBehaviour
{
  [Tooltip("The IK limb that should be positioned.")]
  [SerializeField]
  protected CharacterIKBase.IKGoal m_Goal;
  [Tooltip("The amount of time that the ability should wait before setting the IK goal.")]
  [SerializeField]
  protected float m_Delay;
  [Tooltip("The time it takes for the limb to reach the target. A positive value is required.")]
  [SerializeField]
  protected float m_InterpolationDuration = 0.2f;
  [Tooltip("The amount of time after the IK goal is set that the limb should be in the IK location. This value should be greater than the interpolation duration.")]
  [SerializeField]
  protected float m_Duration = 1f;
  private Transform m_Transform;

  public CharacterIKBase.IKGoal Goal => this.m_Goal;

  public float Delay => this.m_Delay;

  public float InterpolationDuration => this.m_InterpolationDuration;

  public float Duration => this.m_Duration;

  public Transform Transform => this.m_Transform;

  private void Awake() => this.m_Transform = this.transform;
}
