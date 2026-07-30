// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.AlignToGround
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

public class AlignToGround : AlignToGravity
{
  [Tooltip("The distance from the ground that the character should align itself to.")]
  [SerializeField]
  protected float m_Distance = 4f;
  [Tooltip("The depth offset when checking the ground normal.")]
  [SerializeField]
  protected float m_DepthOffset = 0.05f;
  [Tooltip("Should the direction from the align to ground depth offset be normalized? This is useful for generic characters whose length is long.")]
  [SerializeField]
  protected bool m_NormalizeDirection;
  private RaycastHit[] m_CombinedRaycastHits;
  private Dictionary<RaycastHit, int> m_ColliderIndexMap;
  private UnityEngineUtility.RaycastHitComparer m_RaycastHitComparer = new UnityEngineUtility.RaycastHitComparer();

  public float Distance
  {
    get => this.m_Distance;
    set => this.m_Distance = value;
  }

  public float DepthOffset
  {
    get => this.m_DepthOffset;
    set => this.m_DepthOffset = value;
  }

  public bool NormalizeDirection
  {
    get => this.m_NormalizeDirection;
    set => this.m_NormalizeDirection = value;
  }

  public override void UpdateRotation()
  {
    bool flag1 = this.m_Stopping;
    Vector3 targetNormal = this.m_Stopping ? ((double) this.m_StopGravityDirection.sqrMagnitude > 0.0 ? -this.m_StopGravityDirection : -this.m_CharacterLocomotion.GravityDirection) : this.m_CharacterLocomotion.Up;
    if (!this.m_Stopping)
    {
      if ((double) this.m_DepthOffset != 0.0)
      {
        Vector3 vector3_1 = this.m_Transform.position;
        RaycastHit hitInfo;
        bool flag2;
        if (flag2 = Physics.Raycast(this.m_Transform.TransformPoint(0.0f, this.m_CharacterLocomotion.Radius, this.m_DepthOffset * Mathf.Sign(this.m_CharacterLocomotion.InputVector.y)), -this.m_CharacterLocomotion.Up, out hitInfo, this.m_Distance + this.m_CharacterLocomotion.Radius, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore))
        {
          vector3_1 = hitInfo.point;
          targetNormal = hitInfo.normal;
        }
        if (Physics.Raycast(this.m_Transform.TransformPoint(0.0f, this.m_CharacterLocomotion.Radius, this.m_DepthOffset * -Mathf.Sign(this.m_CharacterLocomotion.InputVector.y)), -this.m_CharacterLocomotion.Up, out hitInfo, this.m_Distance + this.m_CharacterLocomotion.Radius, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore))
        {
          if (flag2)
          {
            if (this.m_NormalizeDirection)
            {
              Vector3 point = hitInfo.point;
              Vector3 vector3_2 = vector3_1 - point;
              Vector3 normalized = vector3_2.normalized;
              vector3_2 = Vector3.Cross(normalized, Vector3.Cross(this.m_CharacterLocomotion.Up, normalized));
              targetNormal = vector3_2.normalized;
            }
            else
              targetNormal = (targetNormal + hitInfo.normal).normalized;
          }
          else
            targetNormal = hitInfo.normal;
        }
        this.m_CharacterLocomotion.GravityDirection = -targetNormal;
        flag1 = true;
      }
      else
      {
        int arrayCount = this.m_CharacterLocomotion.Cast(-this.m_CharacterLocomotion.Up * this.m_Distance, this.m_CharacterLocomotion.PlatformMovement + this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.ColliderSpacing, ref this.m_CombinedRaycastHits, ref this.m_ColliderIndexMap);
        for (int k = 0; k < arrayCount; ++k)
        {
          RaycastHit key = QuickSelect.SmallestK<RaycastHit>(this.m_CombinedRaycastHits, arrayCount, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
          if (MathUtility.IsUnderCollider(this.m_Transform, this.m_CharacterLocomotion.ColliderCount > 1 ? this.m_CharacterLocomotion.Colliders[this.m_ColliderIndexMap[key]] : this.m_CharacterLocomotion.Colliders[0], key.point))
          {
            targetNormal = this.m_CharacterLocomotion.GravityDirection = -key.normal;
            flag1 = true;
            break;
          }
        }
      }
    }
    if (!flag1)
      return;
    this.Rotate(targetNormal);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.ResetAlignToGravity();
  }
}
