// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedVector3Int
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedVector3Int : SharedVariable<Vector3Int>
{
  public static implicit operator SharedVector3Int(Vector3Int value)
  {
    SharedVector3Int sharedVector3Int = new SharedVector3Int();
    sharedVector3Int.mValue = value;
    return sharedVector3Int;
  }
}
