// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedVector2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedVector2 : SharedVariable<Vector2>
{
  public static implicit operator SharedVector2(Vector2 value)
  {
    SharedVector2 sharedVector2 = new SharedVector2();
    sharedVector2.mValue = value;
    return sharedVector2;
  }
}
