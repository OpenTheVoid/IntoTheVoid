// Decompiled with JetBrains decompiler
// Type: DebugDraw
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class DebugDraw
{
  public static void DrawMarker(
    Vector3 position,
    float size,
    Color color,
    float duration,
    bool depthTest = true)
  {
    Vector3 start1 = position + Vector3.up * size * 0.5f;
    Vector3 end1 = position - Vector3.up * size * 0.5f;
    Vector3 start2 = position + Vector3.right * size * 0.5f;
    Vector3 end2 = position - Vector3.right * size * 0.5f;
    Vector3 start3 = position + Vector3.forward * size * 0.5f;
    Vector3 vector3 = position - Vector3.forward * size * 0.5f;
    Debug.DrawLine(start1, end1, color, duration, depthTest);
    Debug.DrawLine(start2, end2, color, duration, depthTest);
    Vector3 end3 = vector3;
    Color color1 = color;
    double duration1 = (double) duration;
    int num = depthTest ? 1 : 0;
    Debug.DrawLine(start3, end3, color1, (float) duration1, num != 0);
  }

  public static void DrawPlane(
    Vector3 position,
    Vector3 normal,
    float size,
    Color color,
    float duration,
    bool depthTest = true)
  {
    Vector3 vector3_1 = !(normal.normalized != Vector3.forward) ? Vector3.Cross(normal, Vector3.up).normalized * normal.magnitude : Vector3.Cross(normal, Vector3.forward).normalized * normal.magnitude;
    Vector3 vector3_2 = position + vector3_1 * size;
    Vector3 vector3_3 = position - vector3_1 * size;
    Vector3 vector3_4 = Quaternion.AngleAxis(90f, normal) * vector3_1;
    Vector3 vector3_5 = position + vector3_4 * size;
    Vector3 vector3_6 = position - vector3_4 * size;
    Debug.DrawLine(vector3_2, vector3_3, color, duration, depthTest);
    Debug.DrawLine(vector3_5, vector3_6, color, duration, depthTest);
    Debug.DrawLine(vector3_2, vector3_5, color, duration, depthTest);
    Debug.DrawLine(vector3_5, vector3_3, color, duration, depthTest);
    Debug.DrawLine(vector3_3, vector3_6, color, duration, depthTest);
    Debug.DrawLine(vector3_6, vector3_2, color, duration, depthTest);
    Debug.DrawRay(position, normal * size, color, duration, depthTest);
  }

  public static void DrawVector(
    Vector3 position,
    Vector3 direction,
    float raySize,
    float markerSize,
    Color color,
    float duration,
    bool depthTest = true)
  {
    Debug.DrawRay(position, direction * raySize, color, 0.0f, false);
    DebugDraw.DrawMarker(position + direction * raySize, markerSize, color, 0.0f, false);
  }

  public static void DrawTriangle(Vector3 a, Vector3 b, Vector3 c, Color color)
  {
    Debug.DrawLine(a, b, color);
    Debug.DrawLine(b, c, color);
    Debug.DrawLine(c, a, color);
  }

  public static void DrawTriangle(Vector3 a, Vector3 b, Vector3 c, Color color, Transform t)
  {
    a = t.TransformPoint(a);
    b = t.TransformPoint(b);
    c = t.TransformPoint(c);
    Debug.DrawLine(a, b, color);
    Debug.DrawLine(b, c, color);
    Debug.DrawLine(c, a, color);
  }

  public static void DrawMesh(Mesh mesh, Color color, Transform t)
  {
    for (int index = 0; index < mesh.triangles.Length; index += 3)
      DebugDraw.DrawTriangle(mesh.vertices[mesh.triangles[index]], mesh.vertices[mesh.triangles[index + 1]], mesh.vertices[mesh.triangles[index + 2]], color, t);
  }

  public static Color RandomColor() => new Color(Random.value, Random.value, Random.value);
}
