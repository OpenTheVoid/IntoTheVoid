// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.UnknownTask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public class UnknownTask : Task
{
  [HideInInspector]
  public string JSONSerialization;
  [HideInInspector]
  public List<int> fieldNameHash = new List<int>();
  [HideInInspector]
  public List<int> startIndex = new List<int>();
  [HideInInspector]
  public List<int> dataPosition = new List<int>();
  [HideInInspector]
  public List<Object> unityObjects = new List<Object>();
  [HideInInspector]
  public List<byte> byteData = new List<byte>();
}
