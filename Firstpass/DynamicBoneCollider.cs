// Decompiled with JetBrains decompiler
// Type: DynamicBoneCollider
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[AddComponentMenu("Dynamic Bone/Dynamic Bone Collider")]
public class DynamicBoneCollider : DynamicBoneColliderBase
{
  [Tooltip("The radius of the sphere or capsule.")]
  public float m_Radius = 0.5f;
  [Tooltip("The height of the capsule.")]
  public float m_Height;
  [Tooltip("The other radius of the capsule.")]
  public float m_Radius2;
  private float m_ScaledRadius;
  private float m_ScaledRadius2;
  private Vector3 m_C0;
  private Vector3 m_C1;
  private float m_C01Distance;
  private int m_CollideType;

  private void OnValidate()
  {
    this.m_Radius = Mathf.Max(this.m_Radius, 0.0f);
    this.m_Height = Mathf.Max(this.m_Height, 0.0f);
    this.m_Radius2 = Mathf.Max(this.m_Radius2, 0.0f);
  }

  public override void Prepare()
  {
    float num1 = Mathf.Abs(this.transform.lossyScale.x);
    float num2 = this.m_Height * 0.5f;
    if ((double) this.m_Radius2 <= 0.0 || (double) Mathf.Abs(this.m_Radius - this.m_Radius2) < 0.0099999997764825821)
    {
      this.m_ScaledRadius = this.m_Radius * num1;
      float num3 = num2 - this.m_Radius;
      if ((double) num3 <= 0.0)
      {
        this.m_C0 = this.transform.TransformPoint(this.m_Center);
        if (this.m_Bound == DynamicBoneColliderBase.Bound.Outside)
          this.m_CollideType = 0;
        else
          this.m_CollideType = 1;
      }
      else
      {
        Vector3 center1 = this.m_Center;
        Vector3 center2 = this.m_Center;
        switch (this.m_Direction)
        {
          case DynamicBoneColliderBase.Direction.X:
            center1.x += num3;
            center2.x -= num3;
            break;
          case DynamicBoneColliderBase.Direction.Y:
            center1.y += num3;
            center2.y -= num3;
            break;
          case DynamicBoneColliderBase.Direction.Z:
            center1.z += num3;
            center2.z -= num3;
            break;
        }
        this.m_C0 = this.transform.TransformPoint(center1);
        this.m_C1 = this.transform.TransformPoint(center2);
        this.m_C01Distance = (this.m_C1 - this.m_C0).magnitude;
        if (this.m_Bound == DynamicBoneColliderBase.Bound.Outside)
          this.m_CollideType = 2;
        else
          this.m_CollideType = 3;
      }
    }
    else
    {
      float num4 = Mathf.Max(this.m_Radius, this.m_Radius2);
      if ((double) num2 - (double) num4 <= 0.0)
      {
        this.m_ScaledRadius = num4 * num1;
        this.m_C0 = this.transform.TransformPoint(this.m_Center);
        if (this.m_Bound == DynamicBoneColliderBase.Bound.Outside)
          this.m_CollideType = 0;
        else
          this.m_CollideType = 1;
      }
      else
      {
        this.m_ScaledRadius = this.m_Radius * num1;
        this.m_ScaledRadius2 = this.m_Radius2 * num1;
        float num5 = num2 - this.m_Radius;
        float num6 = num2 - this.m_Radius2;
        Vector3 center3 = this.m_Center;
        Vector3 center4 = this.m_Center;
        switch (this.m_Direction)
        {
          case DynamicBoneColliderBase.Direction.X:
            center3.x += num5;
            center4.x -= num6;
            break;
          case DynamicBoneColliderBase.Direction.Y:
            center3.y += num5;
            center4.y -= num6;
            break;
          case DynamicBoneColliderBase.Direction.Z:
            center3.z += num5;
            center4.z -= num6;
            break;
        }
        this.m_C0 = this.transform.TransformPoint(center3);
        this.m_C1 = this.transform.TransformPoint(center4);
        this.m_C01Distance = (this.m_C1 - this.m_C0).magnitude;
        if (this.m_Bound == DynamicBoneColliderBase.Bound.Outside)
          this.m_CollideType = 4;
        else
          this.m_CollideType = 5;
      }
    }
  }

  public override bool Collide(ref Vector3 particlePosition, float particleRadius)
  {
    switch (this.m_CollideType)
    {
      case 0:
        return DynamicBoneCollider.OutsideSphere(ref particlePosition, particleRadius, this.m_C0, this.m_ScaledRadius);
      case 1:
        return DynamicBoneCollider.InsideSphere(ref particlePosition, particleRadius, this.m_C0, this.m_ScaledRadius);
      case 2:
        return DynamicBoneCollider.OutsideCapsule(ref particlePosition, particleRadius, this.m_C0, this.m_C1, this.m_ScaledRadius, this.m_C01Distance);
      case 3:
        return DynamicBoneCollider.InsideCapsule(ref particlePosition, particleRadius, this.m_C0, this.m_C1, this.m_ScaledRadius, this.m_C01Distance);
      case 4:
        return DynamicBoneCollider.OutsideCapsule2(ref particlePosition, particleRadius, this.m_C0, this.m_C1, this.m_ScaledRadius, this.m_ScaledRadius2, this.m_C01Distance);
      case 5:
        return DynamicBoneCollider.InsideCapsule2(ref particlePosition, particleRadius, this.m_C0, this.m_C1, this.m_ScaledRadius, this.m_ScaledRadius2, this.m_C01Distance);
      default:
        return false;
    }
  }

  private static bool OutsideSphere(
    ref Vector3 particlePosition,
    float particleRadius,
    Vector3 sphereCenter,
    float sphereRadius)
  {
    float num1 = sphereRadius + particleRadius;
    float num2 = num1 * num1;
    Vector3 vector3 = particlePosition - sphereCenter;
    float sqrMagnitude = vector3.sqrMagnitude;
    if ((double) sqrMagnitude <= 0.0 || (double) sqrMagnitude >= (double) num2)
      return false;
    float num3 = Mathf.Sqrt(sqrMagnitude);
    particlePosition = sphereCenter + vector3 * (num1 / num3);
    return true;
  }

  private static bool InsideSphere(
    ref Vector3 particlePosition,
    float particleRadius,
    Vector3 sphereCenter,
    float sphereRadius)
  {
    float num1 = sphereRadius - particleRadius;
    float num2 = num1 * num1;
    Vector3 vector3 = particlePosition - sphereCenter;
    float sqrMagnitude = vector3.sqrMagnitude;
    if ((double) sqrMagnitude <= (double) num2)
      return false;
    float num3 = Mathf.Sqrt(sqrMagnitude);
    particlePosition = sphereCenter + vector3 * (num1 / num3);
    return true;
  }

  private static bool OutsideCapsule(
    ref Vector3 particlePosition,
    float particleRadius,
    Vector3 capsuleP0,
    Vector3 capsuleP1,
    float capsuleRadius,
    float dirlen)
  {
    float num1 = capsuleRadius + particleRadius;
    float num2 = num1 * num1;
    Vector3 rhs = capsuleP1 - capsuleP0;
    Vector3 lhs = particlePosition - capsuleP0;
    float num3 = Vector3.Dot(lhs, rhs);
    if ((double) num3 <= 0.0)
    {
      float sqrMagnitude = lhs.sqrMagnitude;
      if ((double) sqrMagnitude > 0.0 && (double) sqrMagnitude < (double) num2)
      {
        float num4 = Mathf.Sqrt(sqrMagnitude);
        particlePosition = capsuleP0 + lhs * (num1 / num4);
        return true;
      }
    }
    else
    {
      float num5 = dirlen * dirlen;
      if ((double) num3 >= (double) num5)
      {
        Vector3 vector3 = particlePosition - capsuleP1;
        float sqrMagnitude = vector3.sqrMagnitude;
        if ((double) sqrMagnitude > 0.0 && (double) sqrMagnitude < (double) num2)
        {
          float num6 = Mathf.Sqrt(sqrMagnitude);
          particlePosition = capsuleP1 + vector3 * (num1 / num6);
          return true;
        }
      }
      else
      {
        Vector3 vector3 = lhs - rhs * (num3 / num5);
        float sqrMagnitude = vector3.sqrMagnitude;
        if ((double) sqrMagnitude > 0.0 && (double) sqrMagnitude < (double) num2)
        {
          float num7 = Mathf.Sqrt(sqrMagnitude);
          particlePosition += vector3 * ((num1 - num7) / num7);
          return true;
        }
      }
    }
    return false;
  }

  private static bool InsideCapsule(
    ref Vector3 particlePosition,
    float particleRadius,
    Vector3 capsuleP0,
    Vector3 capsuleP1,
    float capsuleRadius,
    float dirlen)
  {
    float num1 = capsuleRadius - particleRadius;
    float num2 = num1 * num1;
    Vector3 rhs = capsuleP1 - capsuleP0;
    Vector3 lhs = particlePosition - capsuleP0;
    float num3 = Vector3.Dot(lhs, rhs);
    if ((double) num3 <= 0.0)
    {
      float sqrMagnitude = lhs.sqrMagnitude;
      if ((double) sqrMagnitude > (double) num2)
      {
        float num4 = Mathf.Sqrt(sqrMagnitude);
        particlePosition = capsuleP0 + lhs * (num1 / num4);
        return true;
      }
    }
    else
    {
      float num5 = dirlen * dirlen;
      if ((double) num3 >= (double) num5)
      {
        Vector3 vector3 = particlePosition - capsuleP1;
        float sqrMagnitude = vector3.sqrMagnitude;
        if ((double) sqrMagnitude > (double) num2)
        {
          float num6 = Mathf.Sqrt(sqrMagnitude);
          particlePosition = capsuleP1 + vector3 * (num1 / num6);
          return true;
        }
      }
      else
      {
        Vector3 vector3 = lhs - rhs * (num3 / num5);
        float sqrMagnitude = vector3.sqrMagnitude;
        if ((double) sqrMagnitude > (double) num2)
        {
          float num7 = Mathf.Sqrt(sqrMagnitude);
          particlePosition += vector3 * ((num1 - num7) / num7);
          return true;
        }
      }
    }
    return false;
  }

  private static bool OutsideCapsule2(
    ref Vector3 particlePosition,
    float particleRadius,
    Vector3 capsuleP0,
    Vector3 capsuleP1,
    float capsuleRadius0,
    float capsuleRadius1,
    float dirlen)
  {
    Vector3 rhs = capsuleP1 - capsuleP0;
    Vector3 lhs = particlePosition - capsuleP0;
    float num1 = Vector3.Dot(lhs, rhs);
    if ((double) num1 <= 0.0)
    {
      float num2 = capsuleRadius0 + particleRadius;
      float num3 = num2 * num2;
      float sqrMagnitude = lhs.sqrMagnitude;
      if ((double) sqrMagnitude > 0.0 && (double) sqrMagnitude < (double) num3)
      {
        float num4 = Mathf.Sqrt(sqrMagnitude);
        particlePosition = capsuleP0 + lhs * (num2 / num4);
        return true;
      }
    }
    else
    {
      float num5 = dirlen * dirlen;
      if ((double) num1 >= (double) num5)
      {
        float num6 = capsuleRadius1 + particleRadius;
        float num7 = num6 * num6;
        Vector3 vector3 = particlePosition - capsuleP1;
        float sqrMagnitude = vector3.sqrMagnitude;
        if ((double) sqrMagnitude > 0.0 && (double) sqrMagnitude < (double) num7)
        {
          float num8 = Mathf.Sqrt(sqrMagnitude);
          particlePosition = capsuleP1 + vector3 * (num6 / num8);
          return true;
        }
      }
      else
      {
        Vector3 vector3 = lhs - rhs * (num1 / num5);
        float sqrMagnitude = vector3.sqrMagnitude;
        float num9 = Vector3.Dot(lhs, rhs / dirlen);
        float num10 = Mathf.Lerp(capsuleRadius0, capsuleRadius1, num9 / dirlen) + particleRadius;
        float num11 = num10 * num10;
        if ((double) sqrMagnitude > 0.0 && (double) sqrMagnitude < (double) num11)
        {
          float num12 = Mathf.Sqrt(sqrMagnitude);
          particlePosition += vector3 * ((num10 - num12) / num12);
          return true;
        }
      }
    }
    return false;
  }

  private static bool InsideCapsule2(
    ref Vector3 particlePosition,
    float particleRadius,
    Vector3 capsuleP0,
    Vector3 capsuleP1,
    float capsuleRadius0,
    float capsuleRadius1,
    float dirlen)
  {
    Vector3 rhs = capsuleP1 - capsuleP0;
    Vector3 lhs = particlePosition - capsuleP0;
    float num1 = Vector3.Dot(lhs, rhs);
    if ((double) num1 <= 0.0)
    {
      float num2 = capsuleRadius0 - particleRadius;
      float num3 = num2 * num2;
      float sqrMagnitude = lhs.sqrMagnitude;
      if ((double) sqrMagnitude > (double) num3)
      {
        float num4 = Mathf.Sqrt(sqrMagnitude);
        particlePosition = capsuleP0 + lhs * (num2 / num4);
        return true;
      }
    }
    else
    {
      float num5 = dirlen * dirlen;
      if ((double) num1 >= (double) num5)
      {
        float num6 = capsuleRadius1 - particleRadius;
        float num7 = num6 * num6;
        Vector3 vector3 = particlePosition - capsuleP1;
        float sqrMagnitude = vector3.sqrMagnitude;
        if ((double) sqrMagnitude > (double) num7)
        {
          float num8 = Mathf.Sqrt(sqrMagnitude);
          particlePosition = capsuleP1 + vector3 * (num6 / num8);
          return true;
        }
      }
      else
      {
        Vector3 vector3 = lhs - rhs * (num1 / num5);
        float sqrMagnitude = vector3.sqrMagnitude;
        float num9 = Vector3.Dot(lhs, rhs / dirlen);
        float num10 = Mathf.Lerp(capsuleRadius0, capsuleRadius1, num9 / dirlen) - particleRadius;
        float num11 = num10 * num10;
        if ((double) sqrMagnitude > (double) num11)
        {
          float num12 = Mathf.Sqrt(sqrMagnitude);
          particlePosition += vector3 * ((num10 - num12) / num12);
          return true;
        }
      }
    }
    return false;
  }

  private void OnDrawGizmosSelected()
  {
    if (!this.enabled)
      return;
    this.Prepare();
    Gizmos.color = this.m_Bound != DynamicBoneColliderBase.Bound.Outside ? Color.magenta : Color.yellow;
    switch (this.m_CollideType)
    {
      case 0:
      case 1:
        Gizmos.DrawWireSphere(this.m_C0, this.m_ScaledRadius);
        break;
      case 2:
      case 3:
        DynamicBoneCollider.DrawCapsule(this.m_C0, this.m_C1, this.m_ScaledRadius, this.m_ScaledRadius);
        break;
      case 4:
      case 5:
        DynamicBoneCollider.DrawCapsule(this.m_C0, this.m_C1, this.m_ScaledRadius, this.m_ScaledRadius2);
        break;
    }
  }

  private static void DrawCapsule(Vector3 c0, Vector3 c1, float radius0, float radius1)
  {
    Gizmos.DrawLine(c0, c1);
    Gizmos.DrawWireSphere(c0, radius0);
    Gizmos.DrawWireSphere(c1, radius1);
  }
}
