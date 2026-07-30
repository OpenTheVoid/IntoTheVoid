// Decompiled with JetBrains decompiler
// Type: TPSData.CharAscend_CharAscendShtSheet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPSData;

public class CharAscend_CharAscendShtSheet : EERowDataCollection
{
  [SerializeField]
  private List<CharAscendSht> elements = new List<CharAscendSht>();

  public override void AddData(EERowData data) => this.elements.Add(data as CharAscendSht);

  public override int GetDataCount() => this.elements.Count;

  public override EERowData GetData(int index) => (EERowData) this.elements[index];

  public override void OnAfterSerialized()
  {
    foreach (EERowData element in this.elements)
      element.OnAfterSerialized();
  }
}
