// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ListDefinition
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class ListDefinition
{
  private Dictionary<InkListItem, int> _items;
  private string _name;
  private Dictionary<string, int> _itemNameToValues;

  public string name => this._name;

  public Dictionary<InkListItem, int> items
  {
    get
    {
      if (this._items == null)
      {
        this._items = new Dictionary<InkListItem, int>();
        foreach (KeyValuePair<string, int> itemNameToValue in this._itemNameToValues)
          this._items[new InkListItem(this.name, itemNameToValue.Key)] = itemNameToValue.Value;
      }
      return this._items;
    }
  }

  public int ValueForItem(InkListItem item)
  {
    int num;
    return this._itemNameToValues.TryGetValue(item.itemName, out num) ? num : 0;
  }

  public bool ContainsItem(InkListItem item)
  {
    return !(item.originName != this.name) && this._itemNameToValues.ContainsKey(item.itemName);
  }

  public bool ContainsItemWithName(string itemName) => this._itemNameToValues.ContainsKey(itemName);

  public bool TryGetItemWithValue(int val, out InkListItem item)
  {
    foreach (KeyValuePair<string, int> itemNameToValue in this._itemNameToValues)
    {
      if (itemNameToValue.Value == val)
      {
        item = new InkListItem(this.name, itemNameToValue.Key);
        return true;
      }
    }
    item = InkListItem.Null;
    return false;
  }

  public bool TryGetValueForItem(InkListItem item, out int intVal)
  {
    return this._itemNameToValues.TryGetValue(item.itemName, out intVal);
  }

  public ListDefinition(string name, Dictionary<string, int> items)
  {
    this._name = name;
    this._itemNameToValues = items;
  }
}
