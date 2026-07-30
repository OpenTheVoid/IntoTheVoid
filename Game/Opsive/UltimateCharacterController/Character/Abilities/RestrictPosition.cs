// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.RestrictPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Automatic)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
public class RestrictPosition : Ability
{
  [Tooltip("Specifies how to restrict the character's position.")]
  [HideInInspector]
  [SerializeField]
  protected RestrictPosition.RestrictionType m_Restriction = RestrictPosition.RestrictionType.RestrictXZ;
  [Tooltip("If restricting the X axis, specifies the minimum local X position the character can move to.")]
  [HideInInspector]
  [SerializeField]
  protected float m_MinXPosition;
  [Tooltip("If restricting the X axis, specifies the maximum local X position the character can move to.")]
  [HideInInspector]
  [SerializeField]
  protected float m_MaxXPosition;
  [Tooltip("If restricting the Z axis, specifies the minimum local Z position the character can move to.")]
  [HideInInspector]
  [SerializeField]
  protected float m_MinZPosition;
  [Tooltip("If restricting the Z axis, specifies the maximum local Z position the character can move to.")]
  [HideInInspector]
  [SerializeField]
  protected float m_MaxZPosition;

  public RestrictPosition.RestrictionType Restiction
  {
    get => this.m_Restriction;
    set => this.m_Restriction = value;
  }

  public float MinXPosition
  {
    get => this.m_MinXPosition;
    set => this.m_MinXPosition = value;
  }

  public float MaxXPosition
  {
    get => this.m_MaxXPosition;
    set => this.m_MaxXPosition = value;
  }

  public float MinZPosition
  {
    get => this.m_MinZPosition;
    set => this.m_MinZPosition = value;
  }

  public float MaxZPosition
  {
    get => this.m_MaxZPosition;
    set => this.m_MaxZPosition = value;
  }

  public override bool IsConcurrent => true;

  public override void ApplyPosition()
  {
    Vector3 targetPosition = this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection;
    if (!this.RestrictedPosition(ref targetPosition))
      return;
    this.m_CharacterLocomotion.MoveDirection = targetPosition - this.m_Transform.position;
  }

  public bool RestrictedPosition(ref Vector3 targetPosition)
  {
    bool flag = false;
    if (this.m_Restriction != RestrictPosition.RestrictionType.RestrictZ)
    {
      if ((double) targetPosition.x < (double) this.m_MinXPosition)
      {
        targetPosition.x = this.m_MinXPosition;
        flag = true;
      }
      else if ((double) targetPosition.x > (double) this.m_MaxXPosition)
      {
        targetPosition.x = this.m_MaxXPosition;
        flag = true;
      }
    }
    if (this.m_Restriction != RestrictPosition.RestrictionType.RestrictX)
    {
      if ((double) targetPosition.z < (double) this.m_MinZPosition)
      {
        targetPosition.z = this.m_MinZPosition;
        flag = true;
      }
      else if ((double) targetPosition.z > (double) this.m_MaxZPosition)
      {
        targetPosition.z = this.m_MaxZPosition;
        flag = true;
      }
    }
    return flag;
  }

  public enum RestrictionType
  {
    RestrictX,
    RestrictZ,
    RestrictXZ,
  }
}
