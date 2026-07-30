// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SubPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[Serializable]
public class SubPoint
{
  [SerializeField]
  public Transform targetTransform;
  public bool isLock;
  public bool isVisible;

  public bool isValid => (UnityEngine.Object) this.targetTransform != (UnityEngine.Object) null;

  public SubPoint(Transform trans)
  {
    this.targetTransform = trans;
    this.isLock = false;
  }
}
