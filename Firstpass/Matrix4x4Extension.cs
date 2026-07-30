// Decompiled with JetBrains decompiler
// Type: Matrix4x4Extension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public static class Matrix4x4Extension
{
  public static Matrix4x4 GetPerspectiveProjection(
    float left,
    float right,
    float bottom,
    float top,
    float near,
    float far)
  {
    float num1 = (float) (2.0 * (double) near / ((double) right - (double) left));
    float num2 = (float) (2.0 * (double) near / ((double) top - (double) bottom));
    float num3 = (float) (((double) right + (double) left) / ((double) right - (double) left));
    float num4 = (float) (((double) top + (double) bottom) / ((double) top - (double) bottom));
    float num5 = (float) (-((double) far + (double) near) / ((double) far - (double) near));
    float num6 = (float) (-(2.0 * (double) far * (double) near) / ((double) far - (double) near));
    float num7 = -1f;
    Matrix4x4 perspectiveProjection = new Matrix4x4();
    perspectiveProjection[0, 0] = num1;
    perspectiveProjection[0, 1] = 0.0f;
    perspectiveProjection[0, 2] = num3;
    perspectiveProjection[0, 3] = 0.0f;
    perspectiveProjection[1, 0] = 0.0f;
    perspectiveProjection[1, 1] = num2;
    perspectiveProjection[1, 2] = num4;
    perspectiveProjection[1, 3] = 0.0f;
    perspectiveProjection[2, 0] = 0.0f;
    perspectiveProjection[2, 1] = 0.0f;
    perspectiveProjection[2, 2] = num5;
    perspectiveProjection[2, 3] = num6;
    perspectiveProjection[3, 0] = 0.0f;
    perspectiveProjection[3, 1] = 0.0f;
    perspectiveProjection[3, 2] = num7;
    perspectiveProjection[3, 3] = 0.0f;
    return perspectiveProjection;
  }

  public static Matrix4x4 GetOrthographicProjection(
    float left,
    float right,
    float bottom,
    float top,
    float near,
    float far)
  {
    float num1 = (float) (2.0 / ((double) right - (double) left));
    float num2 = (float) (2.0 / ((double) top - (double) bottom));
    float num3 = (float) (-2.0 / ((double) far - (double) near));
    float num4 = (float) (-((double) right + (double) left) / ((double) right - (double) left));
    float num5 = (float) (-((double) top + (double) bottom) / ((double) top - (double) bottom));
    float num6 = (float) (-((double) far + (double) near) / ((double) far - (double) near));
    float num7 = 1f;
    Matrix4x4 orthographicProjection = new Matrix4x4();
    orthographicProjection[0, 0] = num1;
    orthographicProjection[0, 1] = 0.0f;
    orthographicProjection[0, 2] = 0.0f;
    orthographicProjection[0, 3] = num4;
    orthographicProjection[1, 0] = 0.0f;
    orthographicProjection[1, 1] = num2;
    orthographicProjection[1, 2] = 0.0f;
    orthographicProjection[1, 3] = num5;
    orthographicProjection[2, 0] = 0.0f;
    orthographicProjection[2, 1] = 0.0f;
    orthographicProjection[2, 2] = num3;
    orthographicProjection[2, 3] = num6;
    orthographicProjection[3, 0] = 0.0f;
    orthographicProjection[3, 1] = 0.0f;
    orthographicProjection[3, 2] = 0.0f;
    orthographicProjection[3, 3] = num7;
    return orthographicProjection;
  }
}
