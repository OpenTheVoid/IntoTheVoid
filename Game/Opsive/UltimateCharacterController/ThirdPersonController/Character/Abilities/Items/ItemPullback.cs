// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.Items.ItemPullback
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.Items;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
public class ItemPullback : ItemAbility
{
  [Tooltip("The collider used to detect when the character is near an object and should pull back the items.")]
  [SerializeField]
  protected Collider m_Collider;
  [Tooltip("The layers that the collider can collide with.")]
  [SerializeField]
  protected LayerMask m_CollisionLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect | 1 << LayerManager.Water);
  [Tooltip("The maximum number of collisions that should be detected by the collider.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 5;
  private Transform m_ColliderTransform;
  private Collider[] m_HitColliders;

  public Collider Collider
  {
    get => this.m_Collider;
    set => this.m_Collider = value;
  }

  public LayerMask CollisionLayers
  {
    get => this.m_CollisionLayers;
    set => this.m_CollisionLayers = value;
  }

  public override void Awake()
  {
    base.Awake();
    if ((UnityEngine.Object) this.m_Collider == (UnityEngine.Object) null || !(this.m_Collider is CapsuleCollider) && !(this.m_Collider is SphereCollider))
    {
      Debug.LogError((object) "Error: Only Capsule and Sphere Colliders are supported by the Item Pullback ability.");
      this.m_Collider = (Collider) null;
      this.Enabled = false;
    }
    else
    {
      this.m_HitColliders = new Collider[this.m_MaxCollisionCount];
      this.m_ColliderTransform = this.m_Collider.transform;
      this.m_Collider.gameObject.SetActive(false);
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCameraWillChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    }
  }

  public override bool CanStartAbility() => this.HasCollision();

  private bool HasCollision()
  {
    int num;
    if (this.m_Collider is CapsuleCollider)
    {
      CapsuleCollider collider = this.m_Collider as CapsuleCollider;
      if ((double) collider.radius == 0.0)
        return false;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(collider, this.m_ColliderTransform.position, this.m_ColliderTransform.rotation, out firstEndCap, out secondEndCap);
      num = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_HitColliders, (int) this.m_CollisionLayers, QueryTriggerInteraction.Ignore);
    }
    else
    {
      SphereCollider collider = this.m_Collider as SphereCollider;
      if ((double) collider.radius == 0.0)
        return false;
      num = Physics.OverlapSphereNonAlloc(this.m_ColliderTransform.position, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_HitColliders, (int) this.m_CollisionLayers, QueryTriggerInteraction.Ignore);
    }
    for (int index = 0; index < num; ++index)
    {
      if (!this.m_HitColliders[index].transform.IsChildOf(this.m_Transform) && !((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<Projectile>(this.m_HitColliders[index].gameObject) != (UnityEngine.Object) null))
        return true;
    }
    return false;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return this.CanStopAbility(startingAbility);
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return this.CanStopAbility(activeAbility);
  }

  private bool CanStopAbility(Ability ability)
  {
    switch (ability)
    {
      case Use _:
        return (ability as Use).UsesItemActionType(typeof (ShootableWeapon));
      case Reload _:
        return true;
      default:
        return false;
    }
  }

  public override bool CanStopAbility() => !this.HasCollision();

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.Enabled = !firstPersonPerspective;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCameraWillChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }
}
