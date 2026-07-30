// Decompiled with JetBrains decompiler
// Type: DynamicBonePlaneCollider
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[AddComponentMenu("Dynamic Bone/Dynamic Bone Plane Collider")]
public class DynamicBonePlaneCollider : DynamicBoneColliderBase
{
  private Plane m_Plane;

  private void OnValidate()
  {
  }

  public override void Prepare()
  {
    Vector3 inNormal = Vector3.up;
    switch (this.m_Direction)
    {
      case DynamicBoneColliderBase.Direction.X:
        inNormal = this.transform.right;
        break;
      case DynamicBoneColliderBase.Direction.Y:
        inNormal = this.transform.up;
        break;
      case DynamicBoneColliderBase.Direction.Z:
        inNormal = this.transform.forward;
        break;
    }
    Vector3 inPoint = this.transform.TransformPoint(this.m_Center);
    this.m_Plane.SetNormalAndPosition(inNormal, inPoint);
  }

  public override bool Collide(ref Vector3 particlePosition, float particleRadius)
  {
    float distanceToPoint = this.m_Plane.GetDistanceToPoint(particlePosition);
    if (this.m_Bound == DynamicBoneColliderBase.Bound.Outside)
    {
      if ((double) distanceToPoint < 0.0)
      {
        particlePosition -= this.m_Plane.normal * distanceToPoint;
        return true;
      }
    }
    else if ((double) distanceToPoint > 0.0)
    {
      particlePosition -= this.m_Plane.normal * distanceToPoint;
      return true;
    }
    return false;
  }

  private void OnDrawGizmosSelected()
  {
    if (!this.enabled)
      return;
    this.Prepare();
    Gizmos.color = this.m_Bound != DynamicBoneColliderBase.Bound.Outside ? Color.magenta : Color.yellow;
    Vector3 from = this.transform.TransformPoint(this.m_Center);
    Gizmos.DrawLine(from, from + this.m_Plane.normal);
  }
}
