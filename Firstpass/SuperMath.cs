// Decompiled with JetBrains decompiler
// Type: SuperMath
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class SuperMath
{
  public static Vector3 ClampAngleOnPlane(
    Vector3 origin,
    Vector3 direction,
    float angle,
    Vector3 planeNormal)
  {
    return (double) Vector3.Angle(origin, direction) < (double) angle ? direction : Quaternion.AngleAxis(((double) Vector3.Angle(Vector3.Cross(planeNormal, origin), direction) < 90.0 ? 1f : -1f) * angle, planeNormal) * origin;
  }

  public static float BoundedInterpolation(float[] bounds, float[] values, float t)
  {
    for (int index = 0; index < bounds.Length; ++index)
    {
      if ((double) t < (double) bounds[index])
        return values[index];
    }
    return values[values.Length - 1];
  }

  public static bool PointAbovePlane(Vector3 planeNormal, Vector3 planePoint, Vector3 point)
  {
    return (double) Vector3.Angle(point - planePoint, planeNormal) < 90.0;
  }

  public static bool Timer(float startTime, float duration)
  {
    return (double) Time.time > (double) startTime + (double) duration;
  }

  public static float ClampAngle(float angle)
  {
    if ((double) angle < -360.0)
      angle += 360f;
    if ((double) angle > 360.0)
      angle -= 360f;
    return angle;
  }

  public static float CalculateJumpSpeed(float jumpHeight, float gravity)
  {
    return Mathf.Sqrt(2f * jumpHeight * gravity);
  }
}
