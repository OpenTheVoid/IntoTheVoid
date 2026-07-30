// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedTransform : SharedVariable<Transform>
{
  public static implicit operator SharedTransform(Transform value)
  {
    SharedTransform sharedTransform = new SharedTransform();
    sharedTransform.mValue = value;
    return sharedTransform;
  }
}
