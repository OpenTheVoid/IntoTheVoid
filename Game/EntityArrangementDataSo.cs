// Decompiled with JetBrains decompiler
// Type: EntityArrangementDataSo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "EntityArrangementData", menuName = "HuanMu/EntityArrangementData")]
public class EntityArrangementDataSo : SerializedScriptableObject
{
  public Dictionary<int, EntityArrangementData> mEntityArrangementDataTable;

  public void Add(EntityArrangementData data)
  {
    int count = this.mEntityArrangementDataTable.Keys.Count;
    while (this.mEntityArrangementDataTable.ContainsKey(count))
      ++count;
    this.mEntityArrangementDataTable[count] = data;
  }

  public void Add(int index, EntityArrangementData data)
  {
    this.mEntityArrangementDataTable[index] = data;
  }

  public void Remove(int index) => this.mEntityArrangementDataTable.Remove(index);
}
