// Decompiled with JetBrains decompiler
// Type: TPSData.EventSocialMedia_EventSocialMediaShtSheet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPSData;

public class EventSocialMedia_EventSocialMediaShtSheet : EERowDataCollection
{
  [SerializeField]
  private List<EventSocialMediaSht> elements = new List<EventSocialMediaSht>();

  public override void AddData(EERowData data) => this.elements.Add(data as EventSocialMediaSht);

  public override int GetDataCount() => this.elements.Count;

  public override EERowData GetData(int index) => (EERowData) this.elements[index];

  public override void OnAfterSerialized()
  {
    foreach (EERowData element in this.elements)
      element.OnAfterSerialized();
  }
}
