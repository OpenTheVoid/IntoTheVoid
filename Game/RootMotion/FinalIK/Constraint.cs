// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.Constraint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

[Serializable]
public abstract class Constraint
{
  public Transform transform;
  public float weight;

  public bool isValid => (UnityEngine.Object) this.transform != (UnityEngine.Object) null;

  public abstract void UpdateConstraint();
}
