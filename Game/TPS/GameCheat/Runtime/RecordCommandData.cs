// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.RecordCommandData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.GameCheat.Runtime;

public class RecordCommandData : SerializedScriptableObject
{
  [SerializeField]
  public List<Record> RecordCommandList;

  public void Init()
  {
    if (this.RecordCommandList != null)
      return;
    this.RecordCommandList = new List<Record>();
  }

  public void Clear() => this.RecordCommandList.Clear();

  public void AddRecord(Record record) => this.RecordCommandList.Add(record);
}
