// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.SphericalGravityZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class SphericalGravityZone : GravityZone
{
  [Tooltip("The amount of influence that the gravity force has. An x value of 0 represents the further point away from the sphere (at the distance of the radius), while an x value of 1 represents the cloest point (the center of the sphere). The y value represents the amount of force that should be applied at that distance (0-1).")]
  [SerializeField]
  protected AnimationCurve m_Influence = AnimationCurve.EaseInOut(0.0f, 0.0f, 1f, 1f);
  [Tooltip("The value to multiply the influence by. A larger value can be used for larger spheres.")]
  [SerializeField]
  protected float m_InfluenceMultiplier = 1f;
  private Transform m_Transform;
  private SphereCollider m_SphereCollider;

  private void Awake()
  {
    this.m_Transform = this.transform;
    this.m_SphereCollider = this.GetComponent<SphereCollider>();
  }

  public override Vector3 DetermineGravityDirection(Vector3 position)
  {
    Vector3 vector3 = position - this.m_Transform.position;
    float num = this.m_Influence.Evaluate((float) (1.0 - (double) vector3.magnitude / ((double) this.m_SphereCollider.radius * (double) MathUtility.ColliderRadiusMultiplier((Collider) this.m_SphereCollider)))) * this.m_InfluenceMultiplier;
    return vector3.normalized * num;
  }
}
