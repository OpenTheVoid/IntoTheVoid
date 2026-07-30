// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.Hitbox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

[Serializable]
public class Hitbox
{
  [Tooltip("The collider used for collisions in the hitbox.")]
  [SerializeField]
  public Collider m_Collider;
  [Tooltip("The amount to multiply the damage amount by when the hitbox collides with an object.")]
  [SerializeField]
  protected float m_DamageMultiplier = 1f;

  public Collider Collider => this.m_Collider;

  public float DamageMultiplier => this.m_DamageMultiplier;

  public Hitbox()
  {
  }

  public Hitbox(Collider collider) => this.m_Collider = collider;
}
