// Decompiled with JetBrains decompiler
// Type: Exploder.Plane
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Exploder;

public class Plane
{
  private const float epsylon = 0.0001f;
  public Vector3 Normal;
  public float Distance;

  public Vector3 Pnt { get; private set; }

  public Plane(Vector3 a, Vector3 b, Vector3 c)
  {
    this.Normal = Vector3.Cross(b - a, c - a).normalized;
    this.Distance = Vector3.Dot(this.Normal, a);
    this.Pnt = a;
  }

  public Plane(Vector3 normal, Vector3 p) => this.Set(normal, p);

  public void Set(Vector3 normal, Vector3 p)
  {
    this.Normal = normal.normalized;
    this.Distance = Vector3.Dot(this.Normal, p);
    this.Pnt = p;
  }

  public Plane(Plane instance)
  {
    this.Normal = instance.Normal;
    this.Distance = instance.Distance;
    this.Pnt = instance.Pnt;
  }

  public Plane.PointClass ClassifyPoint(Vector3 p)
  {
    float num = Vector3.Dot(p, this.Normal) - this.Distance;
    if ((double) num < -9.9999997473787516E-05)
      return Plane.PointClass.Back;
    return (double) num <= 9.9999997473787516E-05 ? Plane.PointClass.Coplanar : Plane.PointClass.Front;
  }

  public bool GetSide(Vector3 n)
  {
    return (double) Vector3.Dot(n, this.Normal) - (double) this.Distance > 9.9999997473787516E-05;
  }

  public void Flip()
  {
    this.Normal = -this.Normal;
    this.Distance = -this.Distance;
  }

  public bool GetSideFix(ref Vector3 n)
  {
    float num1 = (float) ((double) n.x * (double) this.Normal.x + (double) n.y * (double) this.Normal.y + (double) n.z * (double) this.Normal.z) - this.Distance;
    float num2 = 1f;
    float num3 = num1;
    if ((double) num1 < 0.0)
    {
      num2 = -1f;
      num3 = -num1;
    }
    if ((double) num3 < 0.0010999999940395355)
    {
      n.x += this.Normal.x * (1f / 1000f) * num2;
      n.y += this.Normal.y * (1f / 1000f) * num2;
      n.z += this.Normal.z * (1f / 1000f) * num2;
      num1 = (float) ((double) n.x * (double) this.Normal.x + (double) n.y * (double) this.Normal.y + (double) n.z * (double) this.Normal.z) - this.Distance;
    }
    return (double) num1 > 9.9999997473787516E-05;
  }

  public bool SameSide(Vector3 a, Vector3 b) => throw new NotImplementedException();

  public bool IntersectSegment(Vector3 a, Vector3 b, out float t, ref Vector3 q)
  {
    float num1 = b.x - a.x;
    float num2 = b.y - a.y;
    float num3 = b.z - a.z;
    float num4 = (float) ((double) this.Normal.x * (double) a.x + (double) this.Normal.y * (double) a.y + (double) this.Normal.z * (double) a.z);
    float num5 = (float) ((double) this.Normal.x * (double) num1 + (double) this.Normal.y * (double) num2 + (double) this.Normal.z * (double) num3);
    t = (this.Distance - num4) / num5;
    if ((double) t >= -9.9999997473787516E-05 && (double) t <= 1.0001000165939331)
    {
      q.x = a.x + t * num1;
      q.y = a.y + t * num2;
      q.z = a.z + t * num3;
      return true;
    }
    q = Vector3.zero;
    return false;
  }

  public void InverseTransform(ExploderTransform transform)
  {
    Vector3 lhs = transform.InverseTransformDirection(this.Normal);
    Vector3 rhs = transform.InverseTransformPoint(this.Pnt);
    this.Normal = lhs;
    this.Distance = Vector3.Dot(lhs, rhs);
  }

  public Matrix4x4 GetPlaneMatrix()
  {
    Matrix4x4 planeMatrix = new Matrix4x4();
    Quaternion q = Quaternion.LookRotation(this.Normal);
    planeMatrix.SetTRS(this.Pnt, q, Vector3.one);
    return planeMatrix;
  }

  [Flags]
  public enum PointClass
  {
    Coplanar = 0,
    Front = 1,
    Back = 2,
    Intersection = Back | Front, // 0x00000003
  }
}
