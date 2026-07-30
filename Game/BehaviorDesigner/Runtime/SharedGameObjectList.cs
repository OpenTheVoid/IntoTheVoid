// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedGameObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedGameObjectList : SharedVariable<List<GameObject>>
{
  public static implicit operator SharedGameObjectList(List<GameObject> value)
  {
    SharedGameObjectList sharedGameObjectList = new SharedGameObjectList();
    sharedGameObjectList.mValue = value;
    return sharedGameObjectList;
  }
}
