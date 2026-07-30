// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MoreGizmos
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class MoreGizmos
{
  public static void DrawArrow(
    Vector3 from,
    Vector3 direction,
    float arrowheadLength = 0.2f,
    float arrowheadAngle = 30f)
  {
    if (Mathf.Approximately(direction.magnitude, 0.0f))
      return;
    Vector3 vector3_1 = Quaternion.LookRotation(direction) * Quaternion.Euler(0.0f, 180f + arrowheadAngle, 0.0f) * Vector3.forward;
    Vector3 vector3_2 = Quaternion.LookRotation(direction) * Quaternion.Euler(0.0f, 180f - arrowheadAngle, 0.0f) * Vector3.forward;
    Gizmos.DrawRay(from, direction);
    Gizmos.DrawRay(from + direction, vector3_1 * arrowheadLength);
    Gizmos.DrawRay(from + direction, vector3_2 * arrowheadLength);
  }
}
