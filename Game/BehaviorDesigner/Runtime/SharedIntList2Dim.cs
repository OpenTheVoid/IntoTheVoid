// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedIntList2Dim
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedIntList2Dim : SharedVariable<List<List<int>>>
{
  public static implicit operator SharedIntList2Dim(List<List<int>> value)
  {
    SharedIntList2Dim sharedIntList2Dim = new SharedIntList2Dim();
    sharedIntList2Dim.mValue = value;
    return sharedIntList2Dim;
  }
}
