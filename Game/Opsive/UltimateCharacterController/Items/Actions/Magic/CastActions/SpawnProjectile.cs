// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.SpawnProjectile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class SpawnProjectile : CastAction
{
  [Tooltip("The projectile that should be spawned.")]
  [SerializeField]
  protected GameObject m_ProjectilePrefab;
  [Tooltip("The positional offset that the projectile should be spawned.")]
  [SerializeField]
  protected Vector3 m_PositionOffset;
  [Tooltip("The rotational offset that the projectile should be spawned.")]
  [SerializeField]
  protected Vector3 m_RotationOffset;
  [Tooltip("The speed that the projectile should be initialized to.")]
  [SerializeField]
  protected float m_Speed = 1f;
  [Tooltip("Should the projecitle be parented to the origin?")]
  [SerializeField]
  protected bool m_ParentToOrigin;
  private UltimateCharacterLocomotion m_CharacterLocomotion;

  public GameObject ProjectilePrefab
  {
    get => this.m_ProjectilePrefab;
    set => this.m_ProjectilePrefab = value;
  }

  public Vector3 PositionOffset
  {
    get => this.m_PositionOffset;
    set => this.m_PositionOffset = value;
  }

  public Vector3 RotationOffset
  {
    get => this.m_RotationOffset;
    set => this.m_RotationOffset = value;
  }

  public float Speed
  {
    get => this.m_Speed;
    set => this.m_Speed = value;
  }

  public bool ParentToOrigin
  {
    get => this.m_ParentToOrigin;
    set => this.m_ParentToOrigin = value;
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    if ((UnityEngine.Object) this.m_ProjectilePrefab == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: A Projectile Prefab must be specified", (UnityEngine.Object) this.m_MagicItem);
    }
    else
    {
      Vector3 vector3 = origin.TransformPoint(this.m_PositionOffset);
      if (targetPosition != vector3)
        direction = (targetPosition - vector3).normalized;
      GameObject gameObject = ObjectPoolBase.Instantiate(this.m_ProjectilePrefab, vector3, Quaternion.LookRotation(direction, this.m_CharacterLocomotion.Up) * Quaternion.Euler(this.m_RotationOffset), this.m_ParentToOrigin ? origin : (Transform) null);
      MagicProjectile component1 = gameObject.GetComponent<MagicProjectile>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
        component1.Initialize(direction * this.m_Speed, Vector3.zero, this.m_GameObject, this.m_MagicItem, this.m_CastID);
      else
        Debug.LogWarning((object) $"Warning: The projectile {this.m_ProjectilePrefab.name} does not have the MagicProjectile component attached.");
      MagicParticle component2 = gameObject.GetComponent<MagicParticle>();
      if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
        return;
      component2.Initialize(this.m_MagicItem, this.m_CastID);
    }
  }
}
