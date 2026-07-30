// Decompiled with JetBrains decompiler
// Type: SuperCollider
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class SuperCollider
{
  public static bool ClosestPointOnSurface(
    Collider collider,
    Vector3 to,
    float radius,
    out Vector3 closestPointOnSurface)
  {
    switch (collider)
    {
      case BoxCollider _:
        closestPointOnSurface = SuperCollider.ClosestPointOnSurface((BoxCollider) collider, to);
        return true;
      case SphereCollider _:
        closestPointOnSurface = SuperCollider.ClosestPointOnSurface((SphereCollider) collider, to);
        return true;
      case CapsuleCollider _:
        closestPointOnSurface = SuperCollider.ClosestPointOnSurface((CapsuleCollider) collider, to);
        return true;
      case MeshCollider _:
        BSPTree component1 = collider.GetComponent<BSPTree>();
        if ((Object) component1 != (Object) null)
        {
          closestPointOnSurface = component1.ClosestPointOn(to, radius);
          return true;
        }
        BruteForceMesh component2 = collider.GetComponent<BruteForceMesh>();
        if ((Object) component2 != (Object) null)
        {
          closestPointOnSurface = component2.ClosestPointOn(to);
          return true;
        }
        break;
      case TerrainCollider _:
        closestPointOnSurface = SuperCollider.ClosestPointOnSurface((TerrainCollider) collider, to, radius);
        return true;
    }
    Debug.LogError((object) $"{collider.GetType()} does not have an implementation for ClosestPointOnSurface; GameObject.Name='{collider.gameObject.name}'");
    closestPointOnSurface = Vector3.zero;
    return false;
  }

  public static Vector3 ClosestPointOnSurface(SphereCollider collider, Vector3 to)
  {
    Vector3 vector3 = to - (collider.transform.position + collider.center);
    vector3.Normalize();
    return vector3 * (collider.radius * collider.transform.localScale.x) + (collider.transform.position + collider.center);
  }

  public static Vector3 ClosestPointOnSurface(BoxCollider collider, Vector3 to)
  {
    Transform transform = collider.transform;
    Vector3 vector3_1 = transform.InverseTransformPoint(to) - collider.center;
    Vector3 vector3_2 = collider.size * 0.5f;
    Vector3 position = new Vector3(Mathf.Clamp(vector3_1.x, -vector3_2.x, vector3_2.x), Mathf.Clamp(vector3_1.y, -vector3_2.y, vector3_2.y), Mathf.Clamp(vector3_1.z, -vector3_2.z, vector3_2.z));
    float num1 = Mathf.Min(Mathf.Abs(vector3_2.x - position.x), Mathf.Abs(-vector3_2.x - position.x));
    float num2 = Mathf.Min(Mathf.Abs(vector3_2.y - position.y), Mathf.Abs(-vector3_2.y - position.y));
    float num3 = Mathf.Min(Mathf.Abs(vector3_2.z - position.z), Mathf.Abs(-vector3_2.z - position.z));
    if ((double) num1 < (double) num2 && (double) num1 < (double) num3)
      position.x = Mathf.Sign(position.x) * vector3_2.x;
    else if ((double) num2 < (double) num1 && (double) num2 < (double) num3)
      position.y = Mathf.Sign(position.y) * vector3_2.y;
    else if ((double) num3 < (double) num1 && (double) num3 < (double) num2)
      position.z = Mathf.Sign(position.z) * vector3_2.z;
    position += collider.center;
    return transform.TransformPoint(position);
  }

  public static Vector3 ClosestPointOnSurface(CapsuleCollider collider, Vector3 to)
  {
    Transform transform = collider.transform;
    float num = collider.height - collider.radius * 2f;
    Vector3 up = Vector3.up;
    Vector3 vector3_1 = up * num * 0.5f + collider.center;
    Vector3 vector3_2 = -up * num * 0.5f + collider.center;
    Vector3 vector3_3 = transform.InverseTransformPoint(to);
    Vector3 zero = Vector3.zero;
    Vector3 vector3_4 = Vector3.zero;
    if ((double) vector3_3.y < (double) num * 0.5 && (double) vector3_3.y > -(double) num * 0.5)
      vector3_4 = up * vector3_3.y + collider.center;
    else if ((double) vector3_3.y > (double) num * 0.5)
      vector3_4 = vector3_1;
    else if ((double) vector3_3.y < -(double) num * 0.5)
      vector3_4 = vector3_2;
    Vector3 vector3_5 = vector3_3 - vector3_4;
    vector3_5.Normalize();
    return transform.TransformPoint(vector3_5 * collider.radius + vector3_4);
  }

  public static Vector3 ClosestPointOnSurface(
    TerrainCollider collider,
    Vector3 to,
    float radius,
    bool debug = false)
  {
    TerrainData terrainData = collider.terrainData;
    Vector3 point = ((Component) collider).transform.InverseTransformPoint(to);
    float num1 = terrainData.size.x / (float) (terrainData.heightmapResolution - 1);
    float num2 = terrainData.size.z / (float) (terrainData.heightmapResolution - 1);
    double num3 = (double) Mathf.Clamp01(point.z / terrainData.size.z);
    float f1 = Mathf.Clamp01(point.x / terrainData.size.x) * (float) (terrainData.heightmapResolution - 1);
    double num4 = (double) (terrainData.heightmapResolution - 1);
    double f2 = num3 * num4;
    int num5 = Mathf.FloorToInt(f1);
    int num6 = Mathf.FloorToInt((float) f2);
    float num7 = (f1 - (float) num5) * num1;
    float num8 = ((float) f2 - (float) num6) * num2;
    float num9 = radius - num7;
    float num10 = radius - (num1 - num7);
    int num11 = (double) num9 > 0.0 ? Mathf.FloorToInt(num9 / num1) + 1 : 0;
    int num12 = (double) num10 > 0.0 ? Mathf.FloorToInt(num10 / num1) + 1 : 0;
    float num13 = radius - num8;
    float num14 = radius - (num2 - num8);
    int num15 = (double) num13 > 0.0 ? Mathf.FloorToInt(num13 / num2) + 1 : 0;
    int num16 = (double) num14 > 0.0 ? Mathf.FloorToInt(num14 / num2) + 1 : 0;
    int num17 = num5 - num11;
    int num18 = num6 - num15;
    int num19 = num12 + num11 + 1;
    int num20 = num15;
    int num21 = num16 + num20 + 1;
    if (num17 < 0)
    {
      num19 -= Mathf.Abs(num17);
      num17 = 0;
    }
    if (num18 < 0)
    {
      num21 -= Mathf.Abs(num18);
      num18 = 0;
    }
    if (num17 + num19 + 1 > terrainData.heightmapResolution)
      num19 = terrainData.heightmapResolution - num17 - 1;
    if (num18 + num21 + 1 > terrainData.heightmapResolution)
      num21 = terrainData.heightmapResolution - num18 - 1;
    float[,] heights = terrainData.GetHeights(num17, num18, num19 + 1, num21 + 1);
    for (int index1 = 0; index1 < num19 + 1; ++index1)
    {
      for (int index2 = 0; index2 < num21 + 1; ++index2)
        heights[index2, index1] *= terrainData.size.y;
    }
    float num22 = float.MaxValue;
    Vector3 position = Vector3.zero;
    for (int index3 = 0; index3 < num19; ++index3)
    {
      for (int index4 = 0; index4 < num21; ++index4)
      {
        Vector3 vertex1 = new Vector3((float) (num17 + index3) * num1, heights[index4, index3], (float) (num18 + index4) * num2);
        Vector3 vertex2 = new Vector3((float) (num17 + index3 + 1) * num1, heights[index4, index3 + 1], (float) (num18 + index4) * num2);
        Vector3 vertex3 = new Vector3((float) (num17 + index3) * num1, heights[index4 + 1, index3], (float) (num18 + index4 + 1) * num2);
        Vector3 vector3_1 = new Vector3((float) (num17 + index3 + 1) * num1, heights[index4 + 1, index3 + 1], (float) (num18 + index4 + 1) * num2);
        Vector3 result;
        BSPTree.ClosestPointOnTriangleToPoint(ref vertex1, ref vector3_1, ref vertex3, ref point, out result);
        Vector3 vector3_2 = point - result;
        float sqrMagnitude1 = vector3_2.sqrMagnitude;
        if ((double) sqrMagnitude1 <= (double) num22)
        {
          num22 = sqrMagnitude1;
          position = result;
        }
        BSPTree.ClosestPointOnTriangleToPoint(ref vertex1, ref vertex2, ref vector3_1, ref point, out result);
        vector3_2 = point - result;
        float sqrMagnitude2 = vector3_2.sqrMagnitude;
        if ((double) sqrMagnitude2 <= (double) num22)
        {
          num22 = sqrMagnitude2;
          position = result;
        }
        if (debug)
        {
          DebugDraw.DrawTriangle(vertex1, vector3_1, vertex3, Color.cyan);
          DebugDraw.DrawTriangle(vertex1, vertex2, vector3_1, Color.red);
        }
      }
    }
    return ((Component) collider).transform.TransformPoint(position);
  }
}
