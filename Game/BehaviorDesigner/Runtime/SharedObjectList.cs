// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedObjectList : SharedVariable<List<UnityEngine.Object>>
{
  public static implicit operator SharedObjectList(List<UnityEngine.Object> value)
  {
    SharedObjectList sharedObjectList = new SharedObjectList();
    sharedObjectList.mValue = value;
    return sharedObjectList;
  }
}
