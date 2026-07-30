// Decompiled with JetBrains decompiler
// Type: CameraExtension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
public static class CameraExtension
{
  public static Vector4 GetProjectionExtents(this Camera camera)
  {
    return camera.GetProjectionExtents(0.0f, 0.0f);
  }

  public static Vector4 GetProjectionExtents(
    this Camera camera,
    float texelOffsetX,
    float texelOffsetY)
  {
    if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
      return Vector4.zero;
    float y = camera.orthographic ? camera.orthographicSize : Mathf.Tan((float) Math.PI / 360f * camera.fieldOfView);
    double x = (double) y * (double) camera.aspect;
    float num1 = (float) (x / (0.5 * (double) camera.pixelWidth));
    double num2 = (double) y / (0.5 * (double) camera.pixelHeight);
    float z = num1 * texelOffsetX;
    double num3 = (double) texelOffsetY;
    float w = (float) (num2 * num3);
    return new Vector4((float) x, y, z, w);
  }

  public static Vector4 GetProjectionExtents(this Camera camera, Camera.StereoscopicEye eye)
  {
    return camera.GetProjectionExtents(eye, 0.0f, 0.0f);
  }

  public static Vector4 GetProjectionExtents(
    this Camera camera,
    Camera.StereoscopicEye eye,
    float texelOffsetX,
    float texelOffsetY)
  {
    Matrix4x4 matrix4x4 = Matrix4x4.Inverse(camera.GetStereoProjectionMatrix(eye));
    Vector3 vector3_1 = matrix4x4.MultiplyPoint3x4(new Vector3(-1f, -1f, 0.95f));
    Vector3 vector3_2 = matrix4x4.MultiplyPoint3x4(new Vector3(1f, 1f, 0.95f));
    Vector3 vector3_3 = vector3_1 / -vector3_1.z;
    Vector3 vector3_4 = vector3_2 / -vector3_2.z;
    double x = 0.5 * ((double) vector3_4.x - (double) vector3_3.x);
    float y = (float) (0.5 * ((double) vector3_4.y - (double) vector3_3.y));
    float num1 = (float) (x / (0.5 * (double) camera.pixelWidth));
    float num2 = y / (0.5f * (float) camera.pixelHeight);
    float z = (float) (0.5 * ((double) vector3_4.x + (double) vector3_3.x) + (double) num1 * (double) texelOffsetX);
    float w = (float) (0.5 * ((double) vector3_4.y + (double) vector3_3.y) + (double) num2 * (double) texelOffsetY);
    return new Vector4((float) x, y, z, w);
  }

  public static Matrix4x4 GetProjectionMatrix(this Camera camera)
  {
    return camera.GetProjectionMatrix(0.0f, 0.0f);
  }

  public static Matrix4x4 GetProjectionMatrix(
    this Camera camera,
    float texelOffsetX,
    float texelOffsetY)
  {
    if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
      return Matrix4x4.identity;
    Vector4 projectionExtents = camera.GetProjectionExtents(texelOffsetX, texelOffsetY);
    float farClipPlane = camera.farClipPlane;
    float nearClipPlane = camera.nearClipPlane;
    float left = projectionExtents.z - projectionExtents.x;
    float right = projectionExtents.z + projectionExtents.x;
    float bottom = projectionExtents.w - projectionExtents.y;
    float top = projectionExtents.w + projectionExtents.y;
    return camera.orthographic ? Matrix4x4Extension.GetOrthographicProjection(left, right, bottom, top, nearClipPlane, farClipPlane) : Matrix4x4Extension.GetPerspectiveProjection(left * nearClipPlane, right * nearClipPlane, bottom * nearClipPlane, top * nearClipPlane, nearClipPlane, farClipPlane);
  }
}
