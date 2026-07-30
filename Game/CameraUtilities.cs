// Decompiled with JetBrains decompiler
// Type: CameraUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CameraUtilities
{
  public static Vector3 SmoothDampEuler(
    Vector3 current,
    Vector3 target,
    ref Vector3 velocity,
    float smoothTime)
  {
    Vector3 vector3;
    vector3.x = Mathf.SmoothDampAngle(current.x, target.x, ref velocity.x, smoothTime);
    vector3.y = Mathf.SmoothDampAngle(current.y, target.y, ref velocity.y, smoothTime);
    vector3.z = Mathf.SmoothDampAngle(current.z, target.z, ref velocity.z, smoothTime);
    return vector3;
  }

  public static Vector3 MultiplyVectors(Vector3 v, Vector3 w)
  {
    v.x *= w.x;
    v.y *= w.y;
    v.z *= w.z;
    return v;
  }
}
