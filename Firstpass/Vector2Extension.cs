// Decompiled with JetBrains decompiler
// Type: Vector2Extension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class Vector2Extension
{
  public static float SignedAngle(this Vector2 v1, Vector2 v2)
  {
    Vector2 normalized1 = v1.normalized;
    Vector2 normalized2 = v2.normalized;
    float f = Vector2.Dot(normalized1, normalized2);
    if ((double) f > 1.0)
      f = 1f;
    if ((double) f < -1.0)
      f = -1f;
    float num = Mathf.Acos(f);
    return (double) Vector2.Dot(new Vector2(-normalized1.y, normalized1.x), normalized2) >= 0.0 ? num : -num;
  }

  public static Vector2 Rotate(this Vector2 v, float theta)
  {
    float num1 = Mathf.Cos(theta);
    float num2 = Mathf.Sin(theta);
    return new Vector2((float) ((double) v.x * (double) num1 - (double) v.y * (double) num2), (float) ((double) v.x * (double) num2 + (double) v.y * (double) num1));
  }
}
