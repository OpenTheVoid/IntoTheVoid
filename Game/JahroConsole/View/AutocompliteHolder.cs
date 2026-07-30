// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.AutocompliteHolder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class AutocompliteHolder : MonoBehaviour
{
  private List<AutocompliteCommandEntry> _entriesObjects = new List<AutocompliteCommandEntry>();
  [SerializeField]
  private GameObject AutocompliteEntryPrefab;
  [SerializeField]
  private RectTransform HolderTransform;

  public event Action<ConsoleCommandEntry> OnAutocompliteCommandPress = _param1 => { };

  internal void UpdateEntries(List<ConsoleCommandEntry> entries)
  {
    if (entries.Count > this._entriesObjects.Count)
    {
      for (int count = this._entriesObjects.Count; count < entries.Count; ++count)
        this._entriesObjects.Add(this.CreateVisualCommandEntry());
    }
    for (int index = 0; index < this._entriesObjects.Count; ++index)
    {
      if (index < entries.Count)
        this._entriesObjects[index].Show(entries[index]);
      else
        this._entriesObjects[index].Hide();
    }
  }

  public void Clear()
  {
    foreach (AutocompliteCommandEntry entriesObject in this._entriesObjects)
      entriesObject.Hide();
  }

  private AutocompliteCommandEntry CreateVisualCommandEntry()
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.AutocompliteEntryPrefab);
    RectTransform component1 = gameObject.GetComponent<RectTransform>();
    component1.SetParent((Transform) this.HolderTransform);
    component1.localScale = Vector3.one;
    AutocompliteCommandEntry component2 = gameObject.GetComponent<AutocompliteCommandEntry>();
    component2.Init(this.OnAutocompliteCommandPress);
    component2.Hide();
    return component2;
  }
}
