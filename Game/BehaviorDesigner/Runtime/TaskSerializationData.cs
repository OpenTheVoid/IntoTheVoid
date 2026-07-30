// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.TaskSerializationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class TaskSerializationData
{
  [SerializeField]
  public List<string> types = new List<string>();
  [SerializeField]
  public List<int> parentIndex = new List<int>();
  [SerializeField]
  public List<int> startIndex = new List<int>();
  [SerializeField]
  public List<int> variableStartIndex = new List<int>();
  [SerializeField]
  public string JSONSerialization;
  [SerializeField]
  public FieldSerializationData fieldSerializationData = new FieldSerializationData();
  [SerializeField]
  public string Version;
}
