// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.Rotator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class Rotator : MonoBehaviour
{
  public Vector3 direction = new Vector3(0.0f, 0.0f, 1f);
  public float speed = 1f;

  private void Update()
  {
    this.transform.Rotate(this.direction * (float) ((double) this.speed * (double) Time.deltaTime * 100.0));
  }
}
