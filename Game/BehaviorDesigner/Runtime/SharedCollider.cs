// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedCollider : SharedVariable<Collider>
{
  public static implicit operator SharedCollider(Collider value)
  {
    SharedCollider sharedCollider = new SharedCollider();
    sharedCollider.mValue = value;
    return sharedCollider;
  }
}
