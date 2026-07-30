// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ListDefinitionsOrigin
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class ListDefinitionsOrigin
{
  private Dictionary<string, ListDefinition> _lists;
  private Dictionary<string, ListValue> _allUnambiguousListValueCache;

  public List<ListDefinition> lists
  {
    get
    {
      List<ListDefinition> lists = new List<ListDefinition>();
      foreach (KeyValuePair<string, ListDefinition> list in this._lists)
        lists.Add(list.Value);
      return lists;
    }
  }

  public ListDefinitionsOrigin(List<ListDefinition> lists)
  {
    this._lists = new Dictionary<string, ListDefinition>();
    this._allUnambiguousListValueCache = new Dictionary<string, ListValue>();
    foreach (ListDefinition list in lists)
    {
      this._lists[list.name] = list;
      foreach (KeyValuePair<InkListItem, int> keyValuePair in list.items)
      {
        InkListItem key = keyValuePair.Key;
        int singleValue = keyValuePair.Value;
        ListValue listValue = new ListValue(key, singleValue);
        this._allUnambiguousListValueCache[key.itemName] = listValue;
        this._allUnambiguousListValueCache[key.fullName] = listValue;
      }
    }
  }

  public bool TryListGetDefinition(string name, out ListDefinition def)
  {
    return this._lists.TryGetValue(name, out def);
  }

  public ListValue FindSingleItemListWithName(string name)
  {
    ListValue itemListWithName = (ListValue) null;
    this._allUnambiguousListValueCache.TryGetValue(name, out itemListWithName);
    return itemListWithName;
  }
}
