// Decompiled with JetBrains decompiler
// Type: Math3d
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
public class Math3d : MonoBehaviour
{
  private static Transform tempChild;
  private static Transform tempParent;

  public static void Init()
  {
    Math3d.tempChild = new GameObject("Math3d_TempChild").transform;
    Math3d.tempParent = new GameObject("Math3d_TempParent").transform;
    Math3d.tempChild.gameObject.hideFlags = HideFlags.HideAndDontSave;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Math3d.tempChild.gameObject);
    Math3d.tempParent.gameObject.hideFlags = HideFlags.HideAndDontSave;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Math3d.tempParent.gameObject);
    Math3d.tempChild.parent = Math3d.tempParent;
  }

  public static Vector3 AddVectorLength(Vector3 vector, float size)
  {
    float num = Vector3.Magnitude(vector) + size;
    return Vector3.Scale(Vector3.Normalize(vector), new Vector3(num, num, num));
  }

  public static Vector3 SetVectorLength(Vector3 vector, float size)
  {
    return Vector3.Normalize(vector) * size;
  }

  public static Quaternion SubtractRotation(Quaternion B, Quaternion A)
  {
    return Quaternion.Inverse(A) * B;
  }

  public static bool PlanePlaneIntersection(
    out Vector3 linePoint,
    out Vector3 lineVec,
    Vector3 plane1Normal,
    Vector3 plane1Position,
    Vector3 plane2Normal,
    Vector3 plane2Position)
  {
    linePoint = Vector3.zero;
    lineVec = Vector3.zero;
    lineVec = Vector3.Cross(plane1Normal, plane2Normal);
    Vector3 rhs1 = Vector3.Cross(plane2Normal, lineVec);
    float f = Vector3.Dot(plane1Normal, rhs1);
    if ((double) Mathf.Abs(f) <= 3.0 / 500.0)
      return false;
    Vector3 rhs2 = plane1Position - plane2Position;
    float num = Vector3.Dot(plane1Normal, rhs2) / f;
    linePoint = plane2Position + num * rhs1;
    return true;
  }

  public static bool LinePlaneIntersection(
    out Vector3 intersection,
    Vector3 linePoint,
    Vector3 lineVec,
    Vector3 planeNormal,
    Vector3 planePoint)
  {
    intersection = Vector3.zero;
    float num1 = Vector3.Dot(planePoint - linePoint, planeNormal);
    float num2 = Vector3.Dot(lineVec, planeNormal);
    if ((double) num2 == 0.0)
      return false;
    float size = num1 / num2;
    Vector3 vector3 = Math3d.SetVectorLength(lineVec, size);
    intersection = linePoint + vector3;
    return true;
  }

  public static bool LineLineIntersection(
    out Vector3 intersection,
    Vector3 linePoint1,
    Vector3 lineVec1,
    Vector3 linePoint2,
    Vector3 lineVec2)
  {
    intersection = Vector3.zero;
    Vector3 lhs1 = linePoint2 - linePoint1;
    Vector3 rhs = Vector3.Cross(lineVec1, lineVec2);
    Vector3 lhs2 = Vector3.Cross(lhs1, lineVec2);
    float num1 = Vector3.Dot(lhs1, rhs);
    if ((double) num1 >= 9.9999997473787516E-06 || (double) num1 <= -9.9999997473787516E-06)
      return false;
    float num2 = Vector3.Dot(lhs2, rhs) / rhs.sqrMagnitude;
    if ((double) num2 < 0.0 || (double) num2 > 1.0)
      return false;
    intersection = linePoint1 + lineVec1 * num2;
    return true;
  }

  public static bool ClosestPointsOnTwoLines(
    out Vector3 closestPointLine1,
    out Vector3 closestPointLine2,
    Vector3 linePoint1,
    Vector3 lineVec1,
    Vector3 linePoint2,
    Vector3 lineVec2)
  {
    closestPointLine1 = Vector3.zero;
    closestPointLine2 = Vector3.zero;
    float num1 = Vector3.Dot(lineVec1, lineVec1);
    float num2 = Vector3.Dot(lineVec1, lineVec2);
    float num3 = Vector3.Dot(lineVec2, lineVec2);
    float num4 = (float) ((double) num1 * (double) num3 - (double) num2 * (double) num2);
    if ((double) num4 == 0.0)
      return false;
    Vector3 rhs = linePoint1 - linePoint2;
    float num5 = Vector3.Dot(lineVec1, rhs);
    float num6 = Vector3.Dot(lineVec2, rhs);
    float num7 = (float) ((double) num2 * (double) num6 - (double) num5 * (double) num3) / num4;
    float num8 = (float) ((double) num1 * (double) num6 - (double) num5 * (double) num2) / num4;
    closestPointLine1 = linePoint1 + lineVec1 * num7;
    closestPointLine2 = linePoint2 + lineVec2 * num8;
    return true;
  }

  public static Vector3 ProjectPointOnLine(Vector3 linePoint, Vector3 lineVec, Vector3 point)
  {
    float num = Vector3.Dot(point - linePoint, lineVec);
    return linePoint + lineVec * num;
  }

  public static Vector3 ProjectPointOnLineSegment(
    Vector3 linePoint1,
    Vector3 linePoint2,
    Vector3 point)
  {
    Vector3 vector3 = linePoint2 - linePoint1;
    Vector3 point1 = Math3d.ProjectPointOnLine(linePoint1, vector3.normalized, point);
    switch (Math3d.PointOnWhichSideOfLineSegment(linePoint1, linePoint2, point1))
    {
      case 0:
        return point1;
      case 1:
        return linePoint1;
      case 2:
        return linePoint2;
      default:
        return Vector3.zero;
    }
  }

  public static Vector3 ProjectPointOnPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 point)
  {
    float size = Math3d.SignedDistancePlanePoint(planeNormal, planePoint, point) * -1f;
    Vector3 vector3 = Math3d.SetVectorLength(planeNormal, size);
    return point + vector3;
  }

  public static Vector3 ProjectVectorOnPlane(Vector3 planeNormal, Vector3 vector)
  {
    return vector - Vector3.Dot(vector, planeNormal) * planeNormal;
  }

  public static float SignedDistancePlanePoint(
    Vector3 planeNormal,
    Vector3 planePoint,
    Vector3 point)
  {
    return Vector3.Dot(planeNormal, point - planePoint);
  }

  public static float SignedDotProduct(Vector3 vectorA, Vector3 vectorB, Vector3 normal)
  {
    return Vector3.Dot(Vector3.Cross(normal, vectorA), vectorB);
  }

  public static float SignedVectorAngle(
    Vector3 referenceVector,
    Vector3 otherVector,
    Vector3 normal)
  {
    Vector3 lhs = Vector3.Cross(normal, referenceVector);
    return Vector3.Angle(referenceVector, otherVector) * Mathf.Sign(Vector3.Dot(lhs, otherVector));
  }

  public static float AngleVectorPlane(Vector3 vector, Vector3 normal)
  {
    return 1.57079637f - (float) Math.Acos((double) Vector3.Dot(vector, normal));
  }

  public static float DotProductAngle(Vector3 vec1, Vector3 vec2)
  {
    double d = (double) Vector3.Dot(vec1, vec2);
    if (d < -1.0)
      d = -1.0;
    if (d > 1.0)
      d = 1.0;
    return (float) Math.Acos(d);
  }

  public static void PlaneFrom3Points(
    out Vector3 planeNormal,
    out Vector3 planePoint,
    Vector3 pointA,
    Vector3 pointB,
    Vector3 pointC)
  {
    planeNormal = Vector3.zero;
    planePoint = Vector3.zero;
    Vector3 lhs = pointB - pointA;
    Vector3 rhs = pointC - pointA;
    planeNormal = Vector3.Normalize(Vector3.Cross(lhs, rhs));
    Vector3 linePoint1 = pointA + lhs / 2f;
    Vector3 linePoint2 = pointA + rhs / 2f;
    Vector3 lineVec1 = pointC - linePoint1;
    Vector3 lineVec2 = pointB - linePoint2;
    Math3d.ClosestPointsOnTwoLines(out planePoint, out Vector3 _, linePoint1, lineVec1, linePoint2, lineVec2);
  }

  public static Vector3 GetForwardVector(Quaternion q) => q * Vector3.forward;

  public static Vector3 GetUpVector(Quaternion q) => q * Vector3.up;

  public static Vector3 GetRightVector(Quaternion q) => q * Vector3.right;

  public static Quaternion QuaternionFromMatrix(Matrix4x4 m)
  {
    return Quaternion.LookRotation((Vector3) m.GetColumn(2), (Vector3) m.GetColumn(1));
  }

  public static Vector3 PositionFromMatrix(Matrix4x4 m)
  {
    Vector4 column = m.GetColumn(3);
    return new Vector3(column.x, column.y, column.z);
  }

  public static void LookRotationExtended(
    ref GameObject gameObjectInOut,
    Vector3 alignWithVector,
    Vector3 alignWithNormal,
    Vector3 customForward,
    Vector3 customUp)
  {
    Quaternion quaternion = Quaternion.LookRotation(alignWithVector, alignWithNormal);
    Quaternion rotation = Quaternion.LookRotation(customForward, customUp);
    gameObjectInOut.transform.rotation = quaternion * Quaternion.Inverse(rotation);
  }

  public static void TransformWithParent(
    out Quaternion childRotation,
    out Vector3 childPosition,
    Quaternion parentRotation,
    Vector3 parentPosition,
    Quaternion startParentRotation,
    Vector3 startParentPosition,
    Quaternion startChildRotation,
    Vector3 startChildPosition)
  {
    childRotation = Quaternion.identity;
    childPosition = Vector3.zero;
    Math3d.tempParent.SetPositionAndRotation(startParentPosition, startParentRotation);
    Math3d.tempParent.localScale = Vector3.one;
    Math3d.tempChild.SetPositionAndRotation(startChildPosition, startChildRotation);
    Math3d.tempChild.localScale = Vector3.one;
    Math3d.tempParent.SetPositionAndRotation(parentPosition, parentRotation);
    childRotation = Math3d.tempChild.rotation;
    childPosition = Math3d.tempChild.position;
  }

  public static void PreciseAlign(
    ref GameObject gameObjectInOut,
    Vector3 alignWithVector,
    Vector3 alignWithNormal,
    Vector3 alignWithPosition,
    Vector3 triangleForward,
    Vector3 triangleNormal,
    Vector3 trianglePosition)
  {
    Math3d.LookRotationExtended(ref gameObjectInOut, alignWithVector, alignWithNormal, triangleForward, triangleNormal);
    Vector3 vector3 = gameObjectInOut.transform.TransformPoint(trianglePosition);
    Vector3 translation = alignWithPosition - vector3;
    gameObjectInOut.transform.Translate(translation, Space.World);
  }

  private void VectorsToTransform(
    ref GameObject gameObjectInOut,
    Vector3 positionVector,
    Vector3 directionVector,
    Vector3 normalVector)
  {
    gameObjectInOut.transform.SetPositionAndRotation(positionVector, Quaternion.LookRotation(directionVector, normalVector));
  }

  public static int PointOnWhichSideOfLineSegment(
    Vector3 linePoint1,
    Vector3 linePoint2,
    Vector3 point)
  {
    Vector3 rhs = linePoint2 - linePoint1;
    Vector3 lhs = point - linePoint1;
    if ((double) Vector3.Dot(lhs, rhs) <= 0.0)
      return 1;
    return (double) lhs.magnitude <= (double) rhs.magnitude ? 0 : 2;
  }

  public static float MouseDistanceToLine(Vector3 linePoint1, Vector3 linePoint2)
  {
    Camera main = Camera.main;
    Vector3 mousePosition = Input.mousePosition;
    Vector3 vector3 = Math3d.ProjectPointOnLineSegment(main.WorldToScreenPoint(linePoint1), main.WorldToScreenPoint(linePoint2), mousePosition);
    vector3 = new Vector3(vector3.x, vector3.y, 0.0f);
    return (vector3 - mousePosition).magnitude;
  }

  public static float MouseDistanceToCircle(Vector3 point, float radius)
  {
    Camera main = Camera.main;
    Vector3 mousePosition = Input.mousePosition;
    Vector3 position = point;
    Vector3 vector3 = main.WorldToScreenPoint(position);
    vector3 = new Vector3(vector3.x, vector3.y, 0.0f);
    return (vector3 - mousePosition).magnitude - radius;
  }

  public static bool IsLineInRectangle(
    Vector3 linePoint1,
    Vector3 linePoint2,
    Vector3 rectA,
    Vector3 rectB,
    Vector3 rectC,
    Vector3 rectD)
  {
    bool flag1 = false;
    int num1 = Math3d.IsPointInRectangle(linePoint1, rectA, rectC, rectB, rectD) ? 1 : 0;
    if (num1 == 0)
      flag1 = Math3d.IsPointInRectangle(linePoint2, rectA, rectC, rectB, rectD);
    if (num1 != 0 || flag1)
      return true;
    int num2 = Math3d.AreLineSegmentsCrossing(linePoint1, linePoint2, rectA, rectB) ? 1 : 0;
    bool flag2 = Math3d.AreLineSegmentsCrossing(linePoint1, linePoint2, rectB, rectC);
    bool flag3 = Math3d.AreLineSegmentsCrossing(linePoint1, linePoint2, rectC, rectD);
    bool flag4 = Math3d.AreLineSegmentsCrossing(linePoint1, linePoint2, rectD, rectA);
    int num3 = flag2 ? 1 : 0;
    return (num2 | num3 | (flag3 ? 1 : 0) | (flag4 ? 1 : 0)) != 0;
  }

  public static bool IsPointInRectangle(
    Vector3 point,
    Vector3 rectA,
    Vector3 rectC,
    Vector3 rectB,
    Vector3 rectD)
  {
    Vector3 vector = rectC - rectA;
    float size = (float) -((double) vector.magnitude / 2.0);
    Vector3 vector3_1 = Math3d.AddVectorLength(vector, size);
    Vector3 linePoint = rectA + vector3_1;
    Vector3 vector3_2 = rectB - rectA;
    float num1 = vector3_2.magnitude / 2f;
    Vector3 vector3_3 = rectD - rectA;
    float num2 = vector3_3.magnitude / 2f;
    float magnitude = (Math3d.ProjectPointOnLine(linePoint, vector3_2.normalized, point) - point).magnitude;
    return (double) (Math3d.ProjectPointOnLine(linePoint, vector3_3.normalized, point) - point).magnitude <= (double) num1 && (double) magnitude <= (double) num2;
  }

  public static bool AreLineSegmentsCrossing(
    Vector3 pointA1,
    Vector3 pointA2,
    Vector3 pointB1,
    Vector3 pointB2)
  {
    Vector3 vector3_1 = pointA2 - pointA1;
    Vector3 vector3_2 = pointB2 - pointB1;
    Vector3 closestPointLine1;
    Vector3 closestPointLine2;
    if (!Math3d.ClosestPointsOnTwoLines(out closestPointLine1, out closestPointLine2, pointA1, vector3_1.normalized, pointB1, vector3_2.normalized))
      return false;
    int num1 = Math3d.PointOnWhichSideOfLineSegment(pointA1, pointA2, closestPointLine1);
    int num2 = Math3d.PointOnWhichSideOfLineSegment(pointB1, pointB2, closestPointLine2);
    return num1 == 0 && num2 == 0;
  }
}
