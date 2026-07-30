// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.ConstrainedCamera
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class ConstrainedCamera : MonoBehaviour
{
  public Transform target;
  public Vector3 offset;
  public Vector3 min;
  public Vector3 max;
  public float smoothing = 5f;

  private void LateUpdate()
  {
    Vector3 b = this.target.position + this.offset;
    b.x = Mathf.Clamp(b.x, this.min.x, this.max.x);
    b.y = Mathf.Clamp(b.y, this.min.y, this.max.y);
    b.z = Mathf.Clamp(b.z, this.min.z, this.max.z);
    this.transform.position = Vector3.Lerp(this.transform.position, b, this.smoothing * Time.deltaTime);
  }
}
