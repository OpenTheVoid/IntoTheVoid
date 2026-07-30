// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderTransform
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

public struct ExploderTransform
{
  public Vector3 position;
  public Quaternion rotation;
  public Vector3 localScale;
  public Transform parent;

  public ExploderTransform(Transform unityTransform)
  {
    this.position = unityTransform.position;
    this.rotation = unityTransform.rotation;
    this.localScale = unityTransform.localScale;
    this.parent = unityTransform.parent;
  }

  public Vector3 InverseTransformDirection(Vector3 dir) => Quaternion.Inverse(this.rotation) * dir;

  public Vector3 InverseTransformPoint(Vector3 pnt)
  {
    return Vector3.Scale(new Vector3(1f / this.localScale.x, 1f / this.localScale.y, 1f / this.localScale.z), Quaternion.Inverse(this.rotation) * (pnt - this.position));
  }

  public Vector3 TransformPoint(Vector3 pnt)
  {
    return Matrix4x4.TRS(this.position, this.rotation, this.localScale).MultiplyPoint3x4(pnt);
  }
}
