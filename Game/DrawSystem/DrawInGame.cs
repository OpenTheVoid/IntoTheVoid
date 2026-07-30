// Decompiled with JetBrains decompiler
// Type: DrawSystem.DrawInGame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace DrawSystem;

public static class DrawInGame
{
  public static DrawSystemMesh DrawPoint(Vector3 position)
  {
    return Application.isPlaying ? DrawInGame.DrawPoint_Injected(position, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawPoint(Vector3 position, Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawPoint_Injected(position, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawPoint_Injected(Vector3 position, Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GeneratePointFromPool(position, color);
  }

  public static DrawSystemMesh DrawPointAndHideDelayed(
    float delay,
    Vector3 position,
    Color color,
    string name = "")
  {
    DrawSystemMesh point = DrawInGame.DrawPoint(position, color);
    Timing.CallDelayed(delay, new Action(OnComplete));
    return point;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Point, point);
    }
  }

  public static DrawSystemMesh DrawLine(Vector3 start, Vector3 end)
  {
    return Application.isPlaying ? DrawInGame.DrawLine_Injected(start, end, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawLine(Vector3 start, Vector3 end, Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawLine_Injected(start, end, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawLine_Injected(Vector3 start, Vector3 end, Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateLineFromPool(start, end, color);
  }

  public static DrawSystemMesh DrawLineAndHideDelayed(
    float delay,
    Vector3 start,
    Vector3 end,
    Color color,
    string name = "Line")
  {
    DrawSystemMesh line = DrawInGame.DrawLine(start, end, color);
    Timing.CallDelayed(delay, new Action(OnComplete));
    return line;

    void OnComplete() => Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Line, line);
  }

  public static DrawSystemMesh DrawCube(Vector3 position, DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawCube_Injected(position, Quaternion.identity, Vector3.one, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCube(Vector3 position, DrawType drawType, Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCube_Injected(position, Quaternion.identity, Vector3.one, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCube(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCube_Injected(position, rotation, scale, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawCube_Injected(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateCubeFromPool(position, rotation, scale, drawType, color);
  }

  public static DrawSystemMesh DrawCubeAndHideDelayed(
    float delay,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh cube = DrawInGame.DrawCube(position, rotation, scale, drawType, color);
    if ((bool) (UnityEngine.Object) cube.obj.GetComponent<BoxCollider>())
      cube.obj.GetComponent<BoxCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return cube;

    void OnComplete() => Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Cube, cube);
  }

  public static DrawSystemMesh DrawSphere(Vector3 position, float radius, DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawSphere_Injected(position, Quaternion.identity, Vector3.one, radius, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawSphere(
    Vector3 position,
    float radius,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawSphere_Injected(position, Quaternion.identity, Vector3.one, radius, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawSphere(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawSphere_Injected(position, rotation, scale, radius, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawSphere_Injected(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateSphereFromPool(position, rotation, scale, radius, drawType, color);
  }

  public static DrawSystemMesh DrawSphereAndHideDelayed(
    float delay,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh sphere = DrawInGame.DrawSphere(position, rotation, scale, radius, drawType, color);
    if ((bool) (UnityEngine.Object) sphere.obj.GetComponent<SphereCollider>())
      sphere.obj.GetComponent<SphereCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return sphere;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Sphere, sphere);
    }
  }

  public static DrawSystemMesh DrawCapsule(
    Vector3 position,
    float radius,
    float height,
    DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawCapsule_Injected(position, Quaternion.identity, Vector3.one, radius, height, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCapsule(
    Vector3 position,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCapsule_Injected(position, Quaternion.identity, Vector3.one, radius, height, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCapsule(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCapsule_Injected(position, rotation, scale, radius, height, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawCapsule_Injected(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateCapsuleFromPool(position, rotation, scale, radius, height, drawType, color);
  }

  public static DrawSystemMesh DrawCapsuleAndHideDelayed(
    float delay,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh capsule = DrawInGame.DrawCapsule(position, rotation, scale, radius, height, drawType, color);
    if ((bool) (UnityEngine.Object) capsule.obj.GetComponent<CapsuleCollider>())
      capsule.obj.GetComponent<CapsuleCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return capsule;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Capsule, capsule);
    }
  }

  public static DrawSystemMesh DrawCylinder(
    Vector3 position,
    float radius,
    float height,
    DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawCylinder_Injected(position, Quaternion.identity, Vector3.one, radius, height, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCylinder(
    Vector3 position,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCylinder_Injected(position, Quaternion.identity, Vector3.one, radius, height, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCylinder(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCylinder_Injected(position, rotation, scale, radius, height, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawCylinder_Injected(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateCylinderFromPool(position, rotation, scale, radius, height, drawType, color);
  }

  public static DrawSystemMesh DrawCylinderAndHideDelayed(
    float delay,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh cylinder = DrawInGame.DrawCylinder(position, rotation, scale, radius, height, drawType, color);
    if ((bool) (UnityEngine.Object) cylinder.obj.GetComponent<CapsuleCollider>())
      cylinder.obj.GetComponent<CapsuleCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return cylinder;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Cylinder, cylinder);
    }
  }

  public static DrawSystemMesh DrawSemicircle(
    Vector3 position,
    float angle,
    float radius,
    float height,
    DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawSemicircle_Injected(position, Quaternion.identity, Vector3.one, angle, radius, height, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawSemicircle(
    Vector3 position,
    float angle,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawSemicircle_Injected(position, Quaternion.identity, Vector3.one, angle, radius, height, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawSemicircle(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawSemicircle_Injected(position, rotation, scale, angle, radius, height, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawSemicircle_Injected(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateSemicircleFromPool(position, rotation, scale, angle, radius, height, drawType, color);
  }

  public static DrawSystemMesh DrawSemicircleAndHideDelayed(
    float delay,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    float height,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh semicircle = DrawInGame.DrawSemicircle(position, rotation, scale, angle, radius, height, drawType, color);
    if ((bool) (UnityEngine.Object) semicircle.obj.GetComponent<MeshCollider>())
      semicircle.obj.GetComponent<MeshCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return semicircle;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Semicircle, semicircle);
    }
  }

  public static DrawSystemMesh DrawCone(
    Vector3 position,
    float angle,
    float radius,
    DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawCone_Injected(position, Quaternion.identity, Vector3.one, angle, radius, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCone(
    Vector3 position,
    float angle,
    float radius,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCone_Injected(position, Quaternion.identity, Vector3.one, angle, radius, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawCone(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawCone_Injected(position, rotation, scale, angle, radius, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawCone_Injected(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateConeFromPool(position, rotation, scale, angle, radius, drawType, color);
  }

  public static void DrawSector(
    Vector3 position,
    Vector3 forward,
    Vector3 up,
    float radius,
    float angle,
    float halfHeight,
    string name)
  {
    Quaternion rotation = Quaternion.LookRotation(forward, up);
    DrawInGame.DrawSectorDisc(position + up * halfHeight, rotation, radius, angle, Color.green, name + "_Top");
    DrawInGame.DrawSectorDisc(position - up * halfHeight, rotation, radius, angle, Color.green, name + "_Bottom");
    float f = (float) ((double) angle * 0.5 * (Math.PI / 180.0));
    Vector3 vector3_1 = rotation * new Vector3(Mathf.Sin(f), 0.0f, Mathf.Cos(f));
    Vector3 vector3_2 = rotation * new Vector3(-Mathf.Sin(f), 0.0f, Mathf.Cos(f));
    Vector3 vector3_3 = position + up * halfHeight + vector3_1 * radius;
    Vector3 vector3_4 = position + up * halfHeight + vector3_2 * radius;
    Vector3 end1 = position - up * halfHeight + vector3_1 * radius;
    Vector3 end2 = position - up * halfHeight + vector3_2 * radius;
    DrawInGame.DrawLineAndHideDelayed(3f, position + up * halfHeight, vector3_3, Color.green, name + "_TopRightLine");
    DrawInGame.DrawLineAndHideDelayed(3f, position + up * halfHeight, vector3_4, Color.green, name + "_TopLeftLine");
    DrawInGame.DrawLineAndHideDelayed(3f, position - up * halfHeight, end1, Color.green, name + "_BottomRightLine");
    DrawInGame.DrawLineAndHideDelayed(3f, position - up * halfHeight, end2, Color.green, name + "_BottomLeftLine");
    DrawInGame.DrawLineAndHideDelayed(3f, vector3_3, end1, Color.green, name + "_RightVerticalLine");
    DrawInGame.DrawLineAndHideDelayed(3f, vector3_4, end2, Color.green, name + "_LeftVerticalLine");
    Vector3 vector3_5 = position + up * halfHeight + forward * radius;
    Vector3 end3 = position - up * halfHeight + forward * radius;
    DrawInGame.DrawLineAndHideDelayed(3f, position + up * halfHeight, vector3_5, Color.yellow, name + "_TopCenterLine");
    DrawInGame.DrawLineAndHideDelayed(3f, position - up * halfHeight, end3, Color.yellow, name + "_BottomCenterLine");
    DrawInGame.DrawLineAndHideDelayed(3f, vector3_5, end3, Color.yellow, name + "_CenterVerticalLine");
    DrawInGame.DrawLineAndHideDelayed(3f, position + up * halfHeight, position - up * halfHeight, Color.blue, name + "_HeightLine");
  }

  private static void DrawSectorDisc(
    Vector3 position,
    Quaternion rotation,
    float radius,
    float angle,
    Color color,
    string name)
  {
    int num1 = Mathf.Max(12, Mathf.FloorToInt(angle / 10f));
    float num2 = angle / (float) num1;
    float num3 = angle * 0.5f;
    Vector3[] vector3Array = new Vector3[num1 + 2];
    vector3Array[0] = position;
    for (int index = 0; index <= num1; ++index)
    {
      float f = (float) ((-(double) num3 + (double) num2 * (double) index) * (Math.PI / 180.0));
      Vector3 vector3 = rotation * new Vector3(Mathf.Sin(f), 0.0f, Mathf.Cos(f));
      vector3Array[index + 1] = position + vector3 * radius;
    }
    for (int index = 0; index < num1; ++index)
      DrawInGame.DrawTriangleAndHideDelayed(3f, vector3Array[0], vector3Array[index + 1], vector3Array[index + 2], color * 0.3f, $"{name}_Fill_{index.ToString()}");
    for (int index = 0; index < num1; ++index)
      DrawInGame.DrawLineAndHideDelayed(3f, vector3Array[index + 1], vector3Array[index + 2], color, $"{name}_Edge_{index.ToString()}");
    DrawInGame.DrawLineAndHideDelayed(3f, vector3Array[0], vector3Array[1], color, name + "_Radius1");
    DrawInGame.DrawLineAndHideDelayed(3f, vector3Array[0], vector3Array[num1 + 1], color, name + "_Radius2");
  }

  public static DrawSystemMesh DrawTriangle(
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawTriangle_Injected(point1, point2, point3, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawTriangle_Injected(
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateTriangleFromPool(point1, point2, point3, color);
  }

  public static DrawSystemMesh DrawTriangleAndHideDelayed(
    float delay,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    Color color,
    string name = "Triangle")
  {
    DrawSystemMesh triangle = DrawInGame.DrawTriangle(point1, point2, point3, color);
    Timing.CallDelayed(delay, new Action(OnComplete));
    return triangle;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Triangle, triangle);
    }
  }

  public static DrawSystemMesh DrawConeAndHideDelayed(
    float delay,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh cone = DrawInGame.DrawCone(position, rotation, scale, angle, radius, drawType, color);
    if ((bool) (UnityEngine.Object) cone.obj.GetComponent<MeshCollider>())
      cone.obj.GetComponent<MeshCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return cone;

    void OnComplete() => Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Cone, cone);
  }

  public static DrawSystemMesh DrawMesh(Mesh mesh, Vector3 position, DrawType drawType)
  {
    return Application.isPlaying ? DrawInGame.DrawMesh_Injected(mesh, position, Quaternion.identity, Vector3.one, drawType, Color.white) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawMesh(
    Mesh mesh,
    Vector3 position,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawMesh_Injected(mesh, position, Quaternion.identity, Vector3.one, drawType, color) : (DrawSystemMesh) null;
  }

  public static DrawSystemMesh DrawMesh(
    Mesh mesh,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color)
  {
    return Application.isPlaying ? DrawInGame.DrawMesh_Injected(mesh, position, rotation, scale, drawType, color) : (DrawSystemMesh) null;
  }

  private static DrawSystemMesh DrawMesh_Injected(
    Mesh mesh,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color)
  {
    return Singleton<DrawSystemPool>.GetInstance().GenerateMeshFromPool(mesh, position, rotation, scale, drawType, color);
  }

  public static DrawSystemMesh DrawMeshAndHideDelayed(
    float delay,
    Mesh mesh,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color,
    string name = "",
    bool colliderTrigger = true)
  {
    DrawSystemMesh drawMesh = DrawInGame.DrawMesh(mesh, position, rotation, scale, drawType, color);
    if ((bool) (UnityEngine.Object) drawMesh.obj.GetComponent<MeshCollider>())
      drawMesh.obj.GetComponent<MeshCollider>().isTrigger = colliderTrigger;
    Timing.CallDelayed(delay, new Action(OnComplete));
    return drawMesh;

    void OnComplete()
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Mesh, drawMesh);
    }
  }

  public static List<DrawSystemMesh> DrawCurve(
    Vector3[] points,
    Color color,
    float duration = 0.0f,
    bool closed = false,
    string name = "Curve")
  {
    if (!Application.isPlaying || points == null || points.Length < 2)
      return (List<DrawSystemMesh>) null;
    List<DrawSystemMesh> lines = new List<DrawSystemMesh>();
    for (int index = 0; index < points.Length - 1; ++index)
    {
      DrawSystemMesh drawSystemMesh = DrawInGame.DrawLine(points[index], points[index + 1], color);
      lines.Add(drawSystemMesh);
    }
    if (closed && points.Length > 2)
    {
      DrawSystemMesh drawSystemMesh = DrawInGame.DrawLine(points[points.Length - 1], points[0], color);
      lines.Add(drawSystemMesh);
    }
    if ((double) duration > 0.0)
      Timing.CallDelayed(duration, (Action) (() =>
      {
        foreach (DrawSystemMesh drawSystemMesh in lines)
          Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Line, drawSystemMesh);
      }));
    return lines;
  }

  public static List<DrawSystemMesh> DrawBezierCurve(
    Vector3 start,
    Vector3 end,
    Vector3 control1,
    Vector3? control2 = null,
    int segments = 20,
    Color color = default (Color),
    float duration = 0.0f,
    string name = "BezierCurve")
  {
    if (!Application.isPlaying)
      return (List<DrawSystemMesh>) null;
    if (color == new Color())
      color = Color.white;
    Vector3[] points = new Vector3[segments + 1];
    for (int index = 0; index <= segments; ++index)
    {
      float t = (float) index / (float) segments;
      points[index] = !control2.HasValue ? DrawInGame.QuadraticBezierPoint(start, control1, end, t) : DrawInGame.CubicBezierPoint(start, control1, control2.Value, end, t);
    }
    return DrawInGame.DrawCurve(points, color, duration, name: name);
  }

  public static List<DrawSystemMesh> DrawAnimationCurve(
    Vector3 start,
    Vector3 end,
    AnimationCurve curve,
    Vector3? upDirection = null,
    float height = 1f,
    int segments = 20,
    Color color = default (Color),
    float duration = 0.0f,
    string name = "AnimCurve")
  {
    if (!Application.isPlaying || curve == null)
      return (List<DrawSystemMesh>) null;
    if (color == new Color())
      color = Color.white;
    Vector3 lhs = upDirection ?? Vector3.up;
    if ((double) lhs.magnitude < 1.0 / 1000.0)
      lhs = Vector3.up;
    Vector3 vector3_1 = (end - start).normalized;
    if ((double) vector3_1.magnitude < 1.0 / 1000.0)
      vector3_1 = Vector3.forward;
    Vector3 normalized = Vector3.Cross(lhs, vector3_1).normalized;
    Vector3 vector3_2;
    if ((double) normalized.magnitude < 1.0 / 1000.0)
    {
      normalized = Vector3.Cross(vector3_1, Vector3.up).normalized;
      vector3_2 = Vector3.Cross(normalized, vector3_1);
      lhs = vector3_2.normalized;
    }
    vector3_2 = Vector3.Cross(vector3_1, normalized);
    lhs = vector3_2.normalized;
    Vector3[] points = new Vector3[segments + 1];
    double num1 = (double) Vector3.Distance(start, end);
    for (int index = 0; index <= segments; ++index)
    {
      float num2 = (float) index / (float) segments;
      float num3 = curve.Evaluate(num2);
      Vector3 vector3_3 = Vector3.Lerp(start, end, num2);
      points[index] = vector3_3 + lhs * (num3 * height);
    }
    return DrawInGame.DrawCurve(points, color, duration, name: name);
  }

  public static DrawSystemMesh DrawDirectionPath(
    Vector3 start,
    Vector3 direction,
    float distance,
    Color color = default (Color),
    float duration = 0.0f,
    bool drawArrow = true,
    string name = "DirectionPath")
  {
    if (!Application.isPlaying)
      return (DrawSystemMesh) null;
    if (color == new Color())
      color = Color.yellow;
    direction = direction.normalized;
    Vector3 vector3_1 = start + direction * distance;
    DrawSystemMesh line = DrawInGame.DrawLine(start, vector3_1, color);
    if (drawArrow && (double) distance > 0.10000000149011612)
    {
      float num = Mathf.Min(0.3f, distance * 0.2f);
      Vector3 vector3_2 = vector3_1 - direction * num;
      Vector3 normalized1 = Vector3.Cross(direction, Vector3.up).normalized;
      if ((double) normalized1.magnitude < 1.0 / 1000.0)
        normalized1 = Vector3.Cross(direction, Vector3.forward).normalized;
      Vector3 normalized2 = Vector3.Cross(normalized1, direction).normalized;
      DrawSystemMesh arraow1 = DrawInGame.DrawLine(vector3_1, vector3_2 + normalized1 * num - direction * num, color);
      DrawSystemMesh arraow2 = DrawInGame.DrawLine(vector3_1, vector3_2 - normalized1 * num - direction * num, color);
      if ((double) duration > 0.0)
        Timing.CallDelayed(duration, new Action(OnComplete));

      void OnComplete()
      {
        Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Line, arraow1);
        Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Line, arraow2);
      }
    }
    if ((double) duration > 0.0)
    {
      Timing.CallDelayed(duration, new Action(OnComplete));

      void OnComplete()
      {
        Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Line, line);
      }
    }
    return line;
  }

  private static Vector3 QuadraticBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t)
  {
    float num1 = 1f - t;
    float num2 = t * t;
    return num1 * num1 * p0 + 2f * num1 * t * p1 + num2 * p2;
  }

  private static Vector3 CubicBezierPoint(
    Vector3 p0,
    Vector3 p1,
    Vector3 p2,
    Vector3 p3,
    float t)
  {
    float num1 = 1f - t;
    float num2 = t * t;
    float num3 = num1 * num1;
    double num4 = (double) num3 * (double) num1;
    float num5 = num2 * t;
    Vector3 vector3 = p0;
    return (float) num4 * vector3 + 3f * num3 * t * p1 + 3f * num1 * num2 * p2 + num5 * p3;
  }
}
