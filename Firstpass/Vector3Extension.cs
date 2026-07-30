// Decompiled with JetBrains decompiler
// Type: Vector3Extension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class Vector3Extension
{
  public static Vector3 WithX(this Vector3 v, float x) => new Vector3(x, v.y, v.z);

  public static Vector3 WithY(this Vector3 v, float y) => new Vector3(v.x, y, v.z);

  public static Vector3 WithZ(this Vector3 v, float z) => new Vector3(v.x, v.y, z);

  public static float SqrDistance(Vector3 a, Vector3 b)
  {
    double num1 = (double) a.x - (double) b.x;
    float num2 = a.y - b.y;
    float num3 = a.z - b.z;
    return (float) (num1 * num1 + (double) num2 * (double) num2 + (double) num3 * (double) num3);
  }
}
