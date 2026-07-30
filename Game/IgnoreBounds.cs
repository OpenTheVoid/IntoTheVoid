// Decompiled with JetBrains decompiler
// Type: IgnoreBounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[DisallowMultipleComponent]
[Serializable]
public class IgnoreBounds : MonoBehaviour
{
  [SerializeField]
  public Bounds ignoreBounds = new Bounds(Vector3.zero, Vector3.one);

  public void OnDrawGizmos()
  {
    Bounds ignoreBounds = this.ignoreBounds;
    Gizmos.color = Color.red;
    Gizmos.matrix = this.transform.localToWorldMatrix;
    Gizmos.DrawCube(this.ignoreBounds.center, this.ignoreBounds.size);
  }
}
