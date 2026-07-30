// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.FollowPseudo3DPath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
public class FollowPseudo3DPath : Ability
{
  private Pseudo3D m_Pseudo3DMovementType;
  private int m_PathIndex;
  private float m_Offset;

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<MovementType, bool>((object) this.m_GameObject, "OnCharacterChangeMovementType", new Action<MovementType, bool>(this.OnCharacterChangeMovementType));
  }

  private void OnCharacterChangeMovementType(MovementType movementType, bool active)
  {
    if (!(movementType is Pseudo3D))
      return;
    if (!this.IsActive & active)
    {
      if (!((UnityEngine.Object) (movementType as Pseudo3D).Path != (UnityEngine.Object) null))
        return;
      this.StartAbility();
    }
    else
    {
      if (!this.IsActive || active)
        return;
      this.StopAbility();
    }
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_CharacterLocomotion.ActiveMovementType is Pseudo3D && (UnityEngine.Object) (this.m_CharacterLocomotion.ActiveMovementType as Pseudo3D).Path != (UnityEngine.Object) null;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_Pseudo3DMovementType = this.m_CharacterLocomotion.ActiveMovementType as Pseudo3D;
    this.m_Offset = MathUtility.InverseTransformPoint(this.m_Transform.position, Quaternion.LookRotation(this.m_Pseudo3DMovementType.Path.GetTangent(this.m_Transform.position, ref this.m_PathIndex)), this.m_Pseudo3DMovementType.Path.GetClosestPoint(this.m_Transform.position, ref this.m_PathIndex)).x;
  }

  public override void Update()
  {
    if (!((UnityEngine.Object) this.m_Pseudo3DMovementType.Path == (UnityEngine.Object) null))
      return;
    this.StopAbility();
  }

  public override void UpdatePosition()
  {
    Vector3 vector3 = this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection;
    Vector3 closestPoint = this.m_Pseudo3DMovementType.Path.GetClosestPoint(vector3, ref this.m_PathIndex);
    Quaternion rotation = Quaternion.LookRotation(this.m_Pseudo3DMovementType.Path.GetTangent(vector3, ref this.m_PathIndex));
    if (this.m_Pseudo3DMovementType.AllowDepthMovement && (double) this.m_CharacterLocomotion.RawInputVector.y != 0.0)
      this.m_Offset -= MathUtility.InverseTransformDirection(this.m_CharacterLocomotion.MotorThrottle, rotation).x;
    float x = MathUtility.InverseTransformPoint(vector3, rotation, closestPoint).x;
    this.m_CharacterLocomotion.MoveDirection = MathUtility.TransformPoint(vector3, rotation, Vector3.right * (x - this.m_Offset)) - this.m_Transform.position;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<MovementType, bool>((object) this.m_GameObject, "OnCharacterChangeMovementType", new Action<MovementType, bool>(this.OnCharacterChangeMovementType));
  }
}
