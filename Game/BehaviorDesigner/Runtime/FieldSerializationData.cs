// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.FieldSerializationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class FieldSerializationData
{
  [SerializeField]
  public List<string> typeName = new List<string>();
  [SerializeField]
  public List<int> fieldNameHash = new List<int>();
  [SerializeField]
  public List<int> startIndex = new List<int>();
  [SerializeField]
  public List<int> dataPosition = new List<int>();
  [SerializeField]
  public List<UnityEngine.Object> unityObjects = new List<UnityEngine.Object>();
  [SerializeField]
  public List<byte> byteData = new List<byte>();
  public byte[] byteDataArray;
}
