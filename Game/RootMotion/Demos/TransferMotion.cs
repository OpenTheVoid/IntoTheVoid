// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.TransferMotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class TransferMotion : MonoBehaviour
{
  [Tooltip("The Transform to transfer motion to.")]
  public Transform to;
  [Tooltip("The amount of motion to transfer.")]
  [Range(0.0f, 1f)]
  public float transferMotion = 0.9f;
  private Vector3 lastPosition;

  private void OnEnable() => this.lastPosition = this.transform.position;

  private void Update()
  {
    this.to.position += (this.transform.position - this.lastPosition) * this.transferMotion;
    this.lastPosition = this.transform.position;
  }
}
