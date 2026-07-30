// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.ViewTypes.Transition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Camera.ViewTypes;

public class Transition : ViewType
{
  [Tooltip("The amount of time to transition from a third person to first person person. 0 will disable the transition.")]
  [SerializeField]
  protected float m_FirstToThirdTransitionDuration = 0.1f;
  [Tooltip("The starting offset when transition from a first person perspective to third person.")]
  [SerializeField]
  protected Vector3 m_StartFirstPersonCameraOffset = new Vector3(0.0f, 0.0f, -0.4f);
  [Tooltip("The amount of time to transition from a third person to first person perspective. 0 will disable the transition.")]
  [SerializeField]
  protected float m_ThirdToFirstTransitionDuration = 0.1f;
  [Tooltip("The ending offset when transition from a third person perspective  to first person.")]
  [SerializeField]
  protected Vector3 m_EndFirstPersonCameraOffset = new Vector3(0.0f, 0.0f, -0.4f);
  [Tooltip("The amount of time to transition from a third person to another third person perspective. 0 will disable the transition.")]
  [SerializeField]
  protected float m_ThirdToThirdTransitionDuration = 0.1f;
  private bool m_IsTransitioning;
  private ViewType m_TransitionFrom;
  private ViewType m_TransitionTo;
  private Quaternion m_StartRotation;
  private Vector3 m_StartPosition;
  private float m_TransitionDuration;
  private float m_CurrentTransition;
  private float m_StartTransition;
  private bool m_NotifyTransitionComplete;

  public float FirstToThirdTransitionDuration
  {
    get => this.m_FirstToThirdTransitionDuration;
    set => this.m_FirstToThirdTransitionDuration = value;
  }

  public Vector3 StartFirstPersonCameraOffset
  {
    get => this.m_StartFirstPersonCameraOffset;
    set => this.m_StartFirstPersonCameraOffset = value;
  }

  public float ThirdToFirstTransitionDuration
  {
    get => this.m_ThirdToFirstTransitionDuration;
    set => this.m_ThirdToFirstTransitionDuration = value;
  }

  public Vector3 EndFirstPersonCameraOffset
  {
    get => this.m_EndFirstPersonCameraOffset;
    set => this.m_EndFirstPersonCameraOffset = value;
  }

  public float ThirdToThirdTransitionDuration
  {
    get => this.m_ThirdToThirdTransitionDuration;
    set => this.m_ThirdToThirdTransitionDuration = value;
  }

  public override float Pitch => 0.0f;

  public override float Yaw => 0.0f;

  public override Quaternion CharacterRotation => Quaternion.identity;

  public override float LookDirectionDistance => this.m_TransitionTo.LookDirectionDistance;

  public override bool FirstPersonPerspective => false;

  public bool IsTransitioning => this.m_IsTransitioning;

  public bool StartTransition(ViewType fromViewType, ViewType toViewType)
  {
    bool personPerspective1 = fromViewType.FirstPersonPerspective;
    bool personPerspective2 = toViewType.FirstPersonPerspective;
    if (personPerspective1 && !personPerspective2)
    {
      if ((double) this.m_FirstToThirdTransitionDuration == 0.0)
        return false;
      this.m_TransitionDuration = this.m_FirstToThirdTransitionDuration;
    }
    else if (!personPerspective1 & personPerspective2)
    {
      if ((double) this.m_ThirdToFirstTransitionDuration == 0.0)
        return false;
      this.m_TransitionDuration = this.m_ThirdToFirstTransitionDuration;
    }
    else
    {
      if (personPerspective1 || personPerspective2 || (double) this.m_ThirdToThirdTransitionDuration == 0.0)
        return false;
      this.m_TransitionDuration = this.m_ThirdToThirdTransitionDuration;
    }
    this.m_TransitionFrom = fromViewType;
    this.m_TransitionTo = toViewType;
    this.m_StartPosition = !personPerspective1 || this.m_IsTransitioning ? this.m_Transform.position : this.m_Transform.TransformPoint(this.m_StartFirstPersonCameraOffset);
    this.m_StartRotation = this.m_Transform.rotation;
    this.m_CurrentTransition = 0.0f;
    this.m_StartTransition = Time.time;
    if (personPerspective1)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", this.m_TransitionTo.FirstPersonPerspective);
    this.m_IsTransitioning = true;
    return true;
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediatePosition)
  {
    if (this.m_NotifyTransitionComplete)
    {
      this.StopTransition(true);
      this.m_NotifyTransitionComplete = false;
      return this.m_TransitionTo.Rotate(horizontalMovement, verticalMovement, true);
    }
    this.m_CurrentTransition = Mathf.Lerp(0.0f, 1f, (float) (((double) Time.time - (double) this.m_StartTransition) / ((double) this.m_TransitionDuration / (double) this.m_CharacterLocomotion.TimeScale)));
    return Quaternion.Slerp(this.m_StartRotation, this.m_TransitionTo.Rotate(horizontalMovement, verticalMovement, true), this.m_CurrentTransition);
  }

  public override Vector3 Move(bool immediatePosition)
  {
    Vector3 worldPosition = this.m_TransitionTo.Move(true);
    if (this.m_TransitionTo.FirstPersonPerspective)
      worldPosition = MathUtility.TransformPoint(worldPosition, this.m_CameraController.Anchor.rotation, this.m_EndFirstPersonCameraOffset);
    if ((double) this.m_CurrentTransition == 1.0)
    {
      this.m_NotifyTransitionComplete = true;
      return worldPosition;
    }
    float t = immediatePosition ? 1f : this.m_CurrentTransition;
    worldPosition.x = Mathf.SmoothStep(this.m_StartPosition.x, worldPosition.x, t);
    worldPosition.y = Mathf.SmoothStep(this.m_StartPosition.y, worldPosition.y, t);
    worldPosition.z = Mathf.SmoothStep(this.m_StartPosition.z, worldPosition.z, t);
    return worldPosition;
  }

  public override Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil)
  {
    return this.m_TransitionTo.FirstPersonPerspective ? this.m_TransitionFrom.LookDirection(lookPosition, characterLookDirection, layerMask, useRecoil) : this.m_TransitionTo.LookDirection(lookPosition, characterLookDirection, layerMask, useRecoil);
  }

  public void StopTransition(bool success)
  {
    if (!this.m_IsTransitioning)
      return;
    this.m_IsTransitioning = false;
    if (!success || !this.m_TransitionTo.FirstPersonPerspective)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", this.m_TransitionTo.FirstPersonPerspective);
  }
}
