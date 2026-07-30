// Decompiled with JetBrains decompiler
// Type: MyTimeline.ParentConstraintSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace MyTimeline;

[Serializable]
public class ParentConstraintSource
{
  public Transform sourceTransform;
  [Range(0.0f, 1f)]
  public float weight = 1f;
  public Vector3 translationOffsets;
  public Vector3 rotationOffsets;
  public string sourceTransformPath;
}
