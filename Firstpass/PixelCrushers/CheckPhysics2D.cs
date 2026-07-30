// Decompiled with JetBrains decompiler
// Type: PixelCrushers.CheckPhysics2D
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class CheckPhysics2D : MonoBehaviour
{
  public UnityEvent usePhysics2DDefined = new UnityEvent();
  public UnityEvent usePhysics2DUndefined = new UnityEvent();

  private void Start() => this.usePhysics2DUndefined.Invoke();
}
