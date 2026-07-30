// Decompiled with JetBrains decompiler
// Type: FIMSpace.FEngineering
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace FIMSpace;

public static class FEngineering
{
  private static Plane axis2DProjection;
  private static PhysicMaterial _slidingMat;
  private static PhysicMaterial _frictMat;
  private static PhysicsMaterial2D _slidingMat2D;
  private static PhysicsMaterial2D _frictMat2D;

  public static bool VIsZero(this Vector3 vec) => (double) vec.sqrMagnitude == 0.0;

  public static bool VIsSame(this Vector3 vec1, Vector3 vec2)
  {
    return (double) vec1.x == (double) vec2.x && (double) vec1.y == (double) vec2.y && (double) vec1.z == (double) vec2.z;
  }

  public static Vector3 TransformVector(
    this Quaternion parentRot,
    Vector3 parentLossyScale,
    Vector3 childLocalPos)
  {
    return parentRot * Vector3.Scale(childLocalPos, parentLossyScale);
  }

  public static Vector3 TransformInDirection(
    this Quaternion childRotation,
    Vector3 parentLossyScale,
    Vector3 childLocalPos)
  {
    return childRotation * Vector3.Scale(childLocalPos, new Vector3((double) parentLossyScale.x > 0.0 ? 1f : -1f, (double) parentLossyScale.y > 0.0 ? 1f : -1f, (double) parentLossyScale.y > 0.0 ? 1f : -1f));
  }

  public static Vector3 InverseTransformVector(
    this Quaternion tRotation,
    Vector3 tLossyScale,
    Vector3 worldPos)
  {
    worldPos = Quaternion.Inverse(tRotation) * worldPos;
    return new Vector3(worldPos.x / tLossyScale.x, worldPos.y / tLossyScale.y, worldPos.z / tLossyScale.z);
  }

  public static Vector3 VAxis2DLimit(
    this Transform parent,
    Vector3 parentPos,
    Vector3 childPos,
    int axis = 3)
  {
    switch (axis)
    {
      case 2:
        FEngineering.axis2DProjection.SetNormalAndPosition(parent.up, parentPos);
        break;
      case 3:
        FEngineering.axis2DProjection.SetNormalAndPosition(parent.forward, parentPos);
        break;
      default:
        FEngineering.axis2DProjection.SetNormalAndPosition(parent.right, parentPos);
        break;
    }
    return FEngineering.axis2DProjection.normal * FEngineering.axis2DProjection.GetDistanceToPoint(childPos);
  }

  public static Quaternion QToLocal(this Quaternion parentRotation, Quaternion worldRotation)
  {
    return Quaternion.Inverse(parentRotation) * worldRotation;
  }

  public static Quaternion QToWorld(this Quaternion parentRotation, Quaternion localRotation)
  {
    return parentRotation * localRotation;
  }

  public static Quaternion QRotateChild(
    this Quaternion offset,
    Quaternion parentRot,
    Quaternion childLocalRot)
  {
    return offset * parentRot * childLocalRot;
  }

  public static Quaternion ClampRotation(this Vector3 current, Vector3 bounds)
  {
    FEngineering.WrapVector(current);
    if ((double) current.x < -(double) bounds.x)
      current.x = -bounds.x;
    else if ((double) current.x > (double) bounds.x)
      current.x = bounds.x;
    if ((double) current.y < -(double) bounds.y)
      current.y = -bounds.y;
    else if ((double) current.y > (double) bounds.y)
      current.y = bounds.y;
    if ((double) current.z < -(double) bounds.z)
      current.z = -bounds.z;
    else if ((double) current.z > (double) bounds.z)
      current.z = bounds.z;
    return Quaternion.Euler(current);
  }

  public static Vector3 QToAngularVelocity(this Quaternion deltaRotation, bool fix = false)
  {
    float angle;
    Vector3 axis;
    deltaRotation.ToAngleAxis(out angle, out axis);
    if ((double) angle == 0.0)
      return Vector3.zero;
    float num = Mathf.DeltaAngle(0.0f, angle);
    Vector3 vector3 = axis * (num * ((float) Math.PI / 180f));
    if (fix)
      vector3 /= Time.fixedDeltaTime;
    return float.IsNaN(vector3.x) || float.IsNaN(vector3.y) || float.IsNaN(vector3.z) ? Vector3.zero : vector3;
  }

  public static Vector3 QToAngularVelocity(
    this Quaternion currentRotation,
    Quaternion targetRotation,
    bool fix = false)
  {
    return (targetRotation * Quaternion.Inverse(currentRotation)).QToAngularVelocity(fix);
  }

  public static bool QIsZero(this Quaternion rot)
  {
    return (double) rot.x == 0.0 && (double) rot.y == 0.0 && (double) rot.z == 0.0;
  }

  public static bool QIsSame(this Quaternion rot1, Quaternion rot2)
  {
    return (double) rot1.x == (double) rot2.x && (double) rot1.y == (double) rot2.y && (double) rot1.z == (double) rot2.z && (double) rot1.w == (double) rot2.w;
  }

  public static float WrapAngle(float angle)
  {
    angle %= 360f;
    return (double) angle > 180.0 ? angle - 360f : angle;
  }

  public static Vector3 WrapVector(Vector3 angles)
  {
    return new Vector3(FEngineering.WrapAngle(angles.x), FEngineering.WrapAngle(angles.y), FEngineering.WrapAngle(angles.z));
  }

  public static float UnwrapAngle(float angle)
  {
    if ((double) angle >= 0.0)
      return angle;
    angle = (float) (-(double) angle % 360.0);
    return 360f - angle;
  }

  public static Vector3 UnwrapVector(Vector3 angles)
  {
    return new Vector3(FEngineering.UnwrapAngle(angles.x), FEngineering.UnwrapAngle(angles.y), FEngineering.UnwrapAngle(angles.z));
  }

  public static Quaternion SmoothDampRotation(
    this Quaternion current,
    Quaternion target,
    ref Quaternion velocityRef,
    float duration,
    float delta)
  {
    return current.SmoothDampRotation(target, ref velocityRef, duration, float.PositiveInfinity, delta);
  }

  public static Quaternion SmoothDampRotation(
    this Quaternion current,
    Quaternion target,
    ref Quaternion velocityRef,
    float duration,
    float maxSpeed,
    float delta)
  {
    float num = (double) Quaternion.Dot(current, target) > 0.0 ? 1f : -1f;
    target.x *= num;
    target.y *= num;
    target.z *= num;
    target.w *= num;
    Vector4 normalized = new Vector4(Mathf.SmoothDamp(current.x, target.x, ref velocityRef.x, duration, maxSpeed, delta), Mathf.SmoothDamp(current.y, target.y, ref velocityRef.y, duration, maxSpeed, delta), Mathf.SmoothDamp(current.z, target.z, ref velocityRef.z, duration, maxSpeed, delta), Mathf.SmoothDamp(current.w, target.w, ref velocityRef.w, duration, maxSpeed, delta)).normalized;
    Vector4 vector4 = Vector4.Project(new Vector4(velocityRef.x, velocityRef.y, velocityRef.z, velocityRef.w), normalized);
    velocityRef.x -= vector4.x;
    velocityRef.y -= vector4.y;
    velocityRef.z -= vector4.z;
    velocityRef.w -= vector4.w;
    return new Quaternion(normalized.x, normalized.y, normalized.z, normalized.w);
  }

  public static bool SameDirection(this float a, float b)
  {
    if ((double) a > 0.0 && (double) b > 0.0)
      return true;
    return (double) a < 0.0 && (double) b < 0.0;
  }

  public static float PointDisperse01(int index, int baseV = 2)
  {
    float num1 = 0.0f;
    float num2 = 1f / (float) baseV;
    int num3 = index;
    while (num3 > 0)
    {
      num1 += num2 * (float) (num3 % baseV);
      num3 = Mathf.FloorToInt((float) (num3 / baseV));
      num2 /= (float) baseV;
    }
    return num1;
  }

  public static float PointDisperse(int index, int baseV = 2)
  {
    float num1 = 0.0f;
    float num2 = 1f / (float) baseV;
    int num3 = index;
    while (num3 > 0)
    {
      num1 += num2 * (float) (num3 % baseV);
      num3 = Mathf.FloorToInt((float) (num3 / baseV));
      num2 /= (float) baseV;
    }
    return num1 - 0.5f;
  }

  public static float GetScaler(this Transform transform)
  {
    return (double) transform.lossyScale.x <= (double) transform.lossyScale.y ? transform.lossyScale.x : ((double) transform.lossyScale.y <= (double) transform.lossyScale.z ? transform.lossyScale.z : transform.lossyScale.y);
  }

  public static Vector3 PosFromMatrix(this Matrix4x4 m) => (Vector3) m.GetColumn(3);

  public static Quaternion RotFromMatrix(this Matrix4x4 m)
  {
    return Quaternion.LookRotation((Vector3) m.GetColumn(2), (Vector3) m.GetColumn(1));
  }

  public static Vector3 ScaleFromMatrix(this Matrix4x4 m)
  {
    Vector4 column = m.GetColumn(0);
    double magnitude1 = (double) column.magnitude;
    column = m.GetColumn(1);
    double magnitude2 = (double) column.magnitude;
    column = m.GetColumn(2);
    double magnitude3 = (double) column.magnitude;
    return new Vector3((float) magnitude1, (float) magnitude2, (float) magnitude3);
  }

  public static Bounds RotateBoundsByMatrix(this Bounds b, Quaternion rotation)
  {
    if (rotation.QIsZero())
      return b;
    Matrix4x4 matrix4x4 = Matrix4x4.Rotate(rotation);
    Bounds bounds = new Bounds();
    Vector3 point1 = matrix4x4.MultiplyPoint(new Vector3(b.max.x, b.min.y, b.max.z));
    Vector3 point2 = matrix4x4.MultiplyPoint(new Vector3(b.max.x, b.min.y, b.min.z));
    Vector3 point3 = matrix4x4.MultiplyPoint(new Vector3(b.min.x, b.min.y, b.min.z));
    Vector3 point4 = matrix4x4.MultiplyPoint(new Vector3(b.min.x, b.min.y, b.max.z));
    bounds.Encapsulate(point1);
    bounds.Encapsulate(point2);
    bounds.Encapsulate(point3);
    bounds.Encapsulate(point4);
    Vector3 point5 = matrix4x4.MultiplyPoint(new Vector3(b.max.x, b.max.y, b.max.z));
    Vector3 point6 = matrix4x4.MultiplyPoint(new Vector3(b.max.x, b.max.y, b.min.z));
    Vector3 point7 = matrix4x4.MultiplyPoint(new Vector3(b.min.x, b.max.y, b.min.z));
    Vector3 point8 = matrix4x4.MultiplyPoint(new Vector3(b.min.x, b.max.y, b.max.z));
    bounds.Encapsulate(point5);
    bounds.Encapsulate(point6);
    bounds.Encapsulate(point7);
    bounds.Encapsulate(point8);
    return bounds;
  }

  public static Bounds RotateLocalBounds(this Bounds b, Quaternion rotation)
  {
    float num = Quaternion.Angle(rotation, Quaternion.identity);
    if ((double) num > 45.0 && (double) num < 135.0)
      b.size = new Vector3(b.size.z, b.size.y, b.size.x);
    if ((double) num < 315.0 && (double) num > 225.0)
      b.size = new Vector3(b.size.z, b.size.y, b.size.x);
    return b;
  }

  public static int[] GetLayermaskValues(int mask, int optionsCount)
  {
    List<int> intList = new List<int>();
    for (int index = 0; index < optionsCount; ++index)
    {
      int num = 1 << index;
      if ((mask & num) != 0)
        intList.Add(index);
    }
    return intList.ToArray();
  }

  public static PhysicMaterial PMSliding
  {
    get
    {
      if ((bool) (UnityEngine.Object) FEngineering._slidingMat)
        return FEngineering._slidingMat;
      FEngineering._slidingMat = new PhysicMaterial("Slide");
      FEngineering._slidingMat.frictionCombine = PhysicMaterialCombine.Minimum;
      FEngineering._slidingMat.dynamicFriction = 0.0f;
      FEngineering._slidingMat.staticFriction = 0.0f;
      return FEngineering._slidingMat;
    }
  }

  public static PhysicMaterial PMFrict
  {
    get
    {
      if ((bool) (UnityEngine.Object) FEngineering._frictMat)
        return FEngineering._frictMat;
      FEngineering._frictMat = new PhysicMaterial("Friction");
      FEngineering._frictMat.frictionCombine = PhysicMaterialCombine.Maximum;
      FEngineering._frictMat.dynamicFriction = 10f;
      FEngineering._frictMat.staticFriction = 10f;
      return FEngineering._frictMat;
    }
  }

  public static PhysicsMaterial2D PMSliding2D
  {
    get
    {
      if ((bool) (UnityEngine.Object) FEngineering._slidingMat2D)
        return FEngineering._slidingMat2D;
      FEngineering._slidingMat2D = new PhysicsMaterial2D("Slide2D");
      FEngineering._slidingMat2D.friction = 0.0f;
      return FEngineering._slidingMat2D;
    }
  }

  public static PhysicsMaterial2D PMFrict2D
  {
    get
    {
      if ((bool) (UnityEngine.Object) FEngineering._frictMat2D)
        return FEngineering._frictMat2D;
      FEngineering._frictMat2D = new PhysicsMaterial2D("Friction2D");
      FEngineering._frictMat2D.friction = 5f;
      return FEngineering._frictMat2D;
    }
  }
}
