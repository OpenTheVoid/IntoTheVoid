// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.StopMovementAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
public class StopMovementAnimation : Ability
{
  [Tooltip("The distance that is checked to determine if there is a collision.")]
  [SerializeField]
  protected float m_CollisionCheckDistance = 0.1f;
  [Tooltip("The maximum Character Locomotion Wall Glide Curve value that the ability should start with. The higher the value to more the ability will ignore the Wall Glide Curve value.")]
  [SerializeField]
  protected float m_WallGlideCurveThreshold = 0.1f;
  private RaycastHit m_RaycastHit;
  private RestrictPosition m_RestrictPosition;

  public float CollisionCheckDistance
  {
    get => this.m_CollisionCheckDistance;
    set => this.m_CollisionCheckDistance = value;
  }

  public float WallGlideCurveThreshold
  {
    get => this.m_WallGlideCurveThreshold;
    set => this.m_WallGlideCurveThreshold = value;
  }

  public override void Start()
  {
    base.Start();
    this.m_RestrictPosition = this.m_CharacterLocomotion.GetAbility<RestrictPosition>();
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is StoredInputAbilityBase;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is StoredInputAbilityBase;
  }

  public override void InactiveUpdate()
  {
    if (!this.PredicatedCollision())
      return;
    this.m_CharacterLocomotion.InputVector = Vector2.zero;
    this.StartAbility();
  }

  private bool PredicatedCollision()
  {
    if ((double) this.m_CharacterLocomotion.InputVector.sqrMagnitude < (double) this.m_CharacterLocomotion.ColliderSpacingCubed)
      return false;
    for (int index = 0; index < this.m_CharacterLocomotion.ActiveAbilityCount; ++index)
    {
      if ((!this.m_CharacterLocomotion.ActiveAbilities[index].IsConcurrent || this.m_CharacterLocomotion.ActiveAbilities[index] is MoveTowards) && this.m_CharacterLocomotion.ActiveAbilities[index].Index < this.Index)
        return false;
    }
    Vector3 direction = this.m_Transform.TransformDirection(new Vector3(this.m_CharacterLocomotion.InputVector.x, 0.0f, this.m_CharacterLocomotion.InputVector.y)).normalized * this.m_CollisionCheckDistance;
    Vector3 targetPosition = this.m_Transform.position + direction;
    return this.m_RestrictPosition != null && this.m_RestrictPosition.IsActive && this.m_RestrictPosition.RestrictedPosition(ref targetPosition) || this.m_CharacterLocomotion.SingleCast(direction, Vector3.zero, (int) this.m_CharacterLayerManager.SolidObjectLayers, ref this.m_RaycastHit) && (!((Object) this.m_RaycastHit.rigidbody != (Object) null) || this.m_RaycastHit.rigidbody.isKinematic) && (double) Vector3.Angle(this.m_CharacterLocomotion.Up, this.m_RaycastHit.normal) > (double) this.m_CharacterLocomotion.SlopeLimit + (double) this.m_CharacterLocomotion.SlopeLimitSpacing && (double) this.m_CharacterLocomotion.WallGlideCurve.Evaluate(1f - Vector3.Dot(direction.normalized, -this.m_RaycastHit.normal)) <= (double) this.m_WallGlideCurveThreshold;
  }

  public override void Update()
  {
    if (!this.PredicatedCollision())
      this.StopAbility();
    else
      this.m_CharacterLocomotion.InputVector = (Vector2) Vector3.zero;
  }

  public override void ApplyPosition()
  {
    Vector3 direction = this.m_Transform.InverseTransformDirection(this.m_CharacterLocomotion.MoveDirection);
    direction.x = direction.z = 0.0f;
    this.m_CharacterLocomotion.MoveDirection = this.m_Transform.TransformDirection(direction);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnStoredInputAbilityResetStoredInputs");
  }
}
