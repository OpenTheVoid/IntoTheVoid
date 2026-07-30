// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.Items.ItemPullbackCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.Items;

public class ItemPullbackCollider : StateBehavior
{
  [Tooltip("The offset to apply to the transform relative to the starting local position.")]
  [SerializeField]
  protected Vector3 m_LocalPositionOffset;
  [Tooltip("The offset to apply to the radius to the starting radius.")]
  [SerializeField]
  protected float m_RadiusOffset;
  private Transform m_Transform;
  private Collider m_Collider;
  private Vector3 m_LocalPosition;
  private float m_Radius;

  public Vector3 LocalPositionOffset
  {
    get => this.m_LocalPositionOffset;
    set => this.m_LocalPositionOffset = value;
  }

  public float RadiusOffset
  {
    get => this.m_RadiusOffset;
    set => this.m_RadiusOffset = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_Collider = this.GetComponent<Collider>();
    if (!(this.m_Collider is CapsuleCollider) && !(this.m_Collider is SphereCollider))
    {
      Debug.LogWarning((object) "Warning: The ItemPullbackCollider only supports capsule and sphere colliders.");
      this.enabled = false;
    }
    else
    {
      this.m_Transform = this.transform;
      this.m_LocalPosition = this.m_Transform.localPosition;
      if (this.m_Collider is CapsuleCollider)
        this.m_Radius = (this.m_Collider as CapsuleCollider).radius;
      else
        this.m_Radius = (this.m_Collider as SphereCollider).radius;
    }
  }

  public override void StateChange()
  {
    this.m_Transform.localPosition = this.m_LocalPosition + this.m_LocalPositionOffset;
    if (this.m_Collider is CapsuleCollider)
      (this.m_Collider as CapsuleCollider).radius = this.m_Radius + this.m_RadiusOffset;
    else
      (this.m_Collider as SphereCollider).radius = this.m_Radius + this.m_RadiusOffset;
  }
}
