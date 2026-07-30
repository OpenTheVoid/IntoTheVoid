// Decompiled with JetBrains decompiler
// Type: JustRotate
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class JustRotate : MonoBehaviour
{
  public bool canRotate = true;
  public float speed = 10f;

  private void Update()
  {
    if (!this.canRotate)
      return;
    this.transform.Rotate(this.speed * Vector3.forward * Time.deltaTime);
  }
}
