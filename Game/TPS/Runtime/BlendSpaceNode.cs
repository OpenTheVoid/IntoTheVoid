// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BlendSpaceNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class BlendSpaceNode
{
  public string clipName;
  [SerializeField]
  public float speed;
  public float gameSpeed;
  public Vector2 position;
  [HideInInspector]
  public float weight;
  [HideInInspector]
  public float clipLength;
}
