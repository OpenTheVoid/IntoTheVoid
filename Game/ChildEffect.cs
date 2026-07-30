// Decompiled with JetBrains decompiler
// Type: ChildEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class ChildEffect
{
  public GameObject pendant;
  public bool followPos;
  public Vector3 posOffset;
  public bool followRot;
  public Vector3 rotationOffset;
  public bool followScale;
  public float scale = 1f;
  public int delayDestoryTimer;
}
