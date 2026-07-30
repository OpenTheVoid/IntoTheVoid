// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedVector4
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedVector4 : SharedVariable<Vector4>
{
  public static implicit operator SharedVector4(Vector4 value)
  {
    SharedVector4 sharedVector4 = new SharedVector4();
    sharedVector4.mValue = value;
    return sharedVector4;
  }
}
