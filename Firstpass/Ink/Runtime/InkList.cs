// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.InkList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class InkList : Dictionary<InkListItem, int>
{
  public List<ListDefinition> origins;
  private List<string> _originNames;

  public InkList()
  {
  }

  public InkList(InkList otherList)
    : base((IDictionary<InkListItem, int>) otherList)
  {
    this._originNames = otherList.originNames;
    if (otherList.origins == null)
      return;
    this.origins = new List<ListDefinition>((IEnumerable<ListDefinition>) otherList.origins);
  }

  public InkList(string singleOriginListName, Story originStory)
  {
    this.SetInitialOriginName(singleOriginListName);
    ListDefinition def;
    if (!originStory.listDefinitions.TryListGetDefinition(singleOriginListName, out def))
      throw new Exception("InkList origin could not be found in story when constructing new list: " + singleOriginListName);
    this.origins = new List<ListDefinition>() { def };
  }

  public InkList(KeyValuePair<InkListItem, int> singleElement)
  {
    this.Add(singleElement.Key, singleElement.Value);
  }

  public static InkList FromString(string myListItem, Story originStory)
  {
    ListValue itemListWithName = originStory.listDefinitions.FindSingleItemListWithName(myListItem);
    return (bool) (Object) itemListWithName ? new InkList(itemListWithName.value) : throw new Exception($"Could not find the InkListItem from the string '{myListItem}' to create an InkList because it doesn't exist in the original list definition in ink.");
  }

  public void AddItem(InkListItem item)
  {
    if (item.originName == null)
    {
      this.AddItem(item.itemName);
    }
    else
    {
      foreach (ListDefinition origin in this.origins)
      {
        if (origin.name == item.originName)
        {
          int intVal;
          if (!origin.TryGetValueForItem(item, out intVal))
            throw new Exception($"Could not add the item {item.ToString()} to this list because it doesn't exist in the original list definition in ink.");
          this[item] = intVal;
          return;
        }
      }
      throw new Exception("Failed to add item to list because the item was from a new list definition that wasn't previously known to this list. Only items from previously known lists can be used, so that the int value can be found.");
    }
  }

  public void AddItem(string itemName)
  {
    ListDefinition listDefinition = (ListDefinition) null;
    foreach (ListDefinition origin in this.origins)
    {
      if (origin.ContainsItemWithName(itemName))
        listDefinition = listDefinition == null ? origin : throw new Exception($"Could not add the item {itemName} to this list because it could come from either {origin.name} or {listDefinition.name}");
    }
    if (listDefinition == null)
      throw new Exception($"Could not add the item {itemName} to this list because it isn't known to any list definitions previously associated with this list.");
    InkListItem key = new InkListItem(listDefinition.name, itemName);
    int num = listDefinition.ValueForItem(key);
    this[key] = num;
  }

  public bool ContainsItemNamed(string itemName)
  {
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
    {
      if (keyValuePair.Key.itemName == itemName)
        return true;
    }
    return false;
  }

  public ListDefinition originOfMaxItem
  {
    get
    {
      if (this.origins == null)
        return (ListDefinition) null;
      string originName = this.maxItem.Key.originName;
      foreach (ListDefinition origin in this.origins)
      {
        if (origin.name == originName)
          return origin;
      }
      return (ListDefinition) null;
    }
  }

  public List<string> originNames
  {
    get
    {
      if (this.Count > 0)
      {
        if (this._originNames == null && this.Count > 0)
          this._originNames = new List<string>();
        else
          this._originNames.Clear();
        foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
          this._originNames.Add(keyValuePair.Key.originName);
      }
      return this._originNames;
    }
  }

  public void SetInitialOriginName(string initialOriginName)
  {
    this._originNames = new List<string>()
    {
      initialOriginName
    };
  }

  public void SetInitialOriginNames(List<string> initialOriginNames)
  {
    if (initialOriginNames == null)
      this._originNames = (List<string>) null;
    else
      this._originNames = new List<string>((IEnumerable<string>) initialOriginNames);
  }

  public KeyValuePair<InkListItem, int> maxItem
  {
    get
    {
      KeyValuePair<InkListItem, int> maxItem = new KeyValuePair<InkListItem, int>();
      foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
      {
        if (maxItem.Key.isNull || keyValuePair.Value > maxItem.Value)
          maxItem = keyValuePair;
      }
      return maxItem;
    }
  }

  public KeyValuePair<InkListItem, int> minItem
  {
    get
    {
      KeyValuePair<InkListItem, int> minItem = new KeyValuePair<InkListItem, int>();
      foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
      {
        if (minItem.Key.isNull || keyValuePair.Value < minItem.Value)
          minItem = keyValuePair;
      }
      return minItem;
    }
  }

  public InkList inverse
  {
    get
    {
      InkList inverse = new InkList();
      if (this.origins != null)
      {
        foreach (ListDefinition origin in this.origins)
        {
          foreach (KeyValuePair<InkListItem, int> keyValuePair in origin.items)
          {
            if (!this.ContainsKey(keyValuePair.Key))
              inverse.Add(keyValuePair.Key, keyValuePair.Value);
          }
        }
      }
      return inverse;
    }
  }

  public InkList all
  {
    get
    {
      InkList all = new InkList();
      if (this.origins != null)
      {
        foreach (ListDefinition origin in this.origins)
        {
          foreach (KeyValuePair<InkListItem, int> keyValuePair in origin.items)
            all[keyValuePair.Key] = keyValuePair.Value;
        }
      }
      return all;
    }
  }

  public InkList Union(InkList otherList)
  {
    InkList inkList = new InkList(this);
    foreach (KeyValuePair<InkListItem, int> other in (Dictionary<InkListItem, int>) otherList)
      inkList[other.Key] = other.Value;
    return inkList;
  }

  public InkList Intersect(InkList otherList)
  {
    InkList inkList = new InkList();
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
    {
      if (otherList.ContainsKey(keyValuePair.Key))
        inkList.Add(keyValuePair.Key, keyValuePair.Value);
    }
    return inkList;
  }

  public InkList Without(InkList listToRemove)
  {
    InkList inkList = new InkList(this);
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) listToRemove)
      inkList.Remove(keyValuePair.Key);
    return inkList;
  }

  public bool Contains(InkList otherList)
  {
    foreach (KeyValuePair<InkListItem, int> other in (Dictionary<InkListItem, int>) otherList)
    {
      if (!this.ContainsKey(other.Key))
        return false;
    }
    return true;
  }

  public bool GreaterThan(InkList otherList)
  {
    if (this.Count == 0)
      return false;
    return otherList.Count == 0 || this.minItem.Value > otherList.maxItem.Value;
  }

  public bool GreaterThanOrEquals(InkList otherList)
  {
    if (this.Count == 0)
      return false;
    if (otherList.Count == 0)
      return true;
    return this.minItem.Value >= otherList.minItem.Value && this.maxItem.Value >= otherList.maxItem.Value;
  }

  public bool LessThan(InkList otherList)
  {
    if (otherList.Count == 0)
      return false;
    return this.Count == 0 || this.maxItem.Value < otherList.minItem.Value;
  }

  public bool LessThanOrEquals(InkList otherList)
  {
    if (otherList.Count == 0)
      return false;
    if (this.Count == 0)
      return true;
    return this.maxItem.Value <= otherList.maxItem.Value && this.minItem.Value <= otherList.minItem.Value;
  }

  public InkList MaxAsList() => this.Count > 0 ? new InkList(this.maxItem) : new InkList();

  public InkList MinAsList() => this.Count > 0 ? new InkList(this.minItem) : new InkList();

  public InkList ListWithSubRange(object minBound, object maxBound)
  {
    if (this.Count == 0)
      return new InkList();
    List<KeyValuePair<InkListItem, int>> orderedItems = this.orderedItems;
    KeyValuePair<InkListItem, int> keyValuePair1;
    if (!(minBound is int num1) && minBound is InkList && ((Dictionary<InkListItem, int>) minBound).Count > 0)
    {
      keyValuePair1 = ((InkList) minBound).minItem;
      num1 = keyValuePair1.Value;
    }
    else num1 = 0;
    if (!(maxBound is int num2) && minBound is InkList && ((Dictionary<InkListItem, int>) minBound).Count > 0)
    {
      keyValuePair1 = ((InkList) maxBound).maxItem;
      num2 = keyValuePair1.Value;
    }
    else num2 = int.MaxValue;
    InkList inkList = new InkList();
    inkList.SetInitialOriginNames(this.originNames);
    foreach (KeyValuePair<InkListItem, int> keyValuePair2 in orderedItems)
    {
      if (keyValuePair2.Value >= num1 && keyValuePair2.Value <= num2)
        inkList.Add(keyValuePair2.Key, keyValuePair2.Value);
    }
    return inkList;
  }

  public override bool Equals(object other)
  {
    if (!(other is InkList inkList) || inkList.Count != this.Count)
      return false;
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
    {
      if (!inkList.ContainsKey(keyValuePair.Key))
        return false;
    }
    return true;
  }

  public override int GetHashCode()
  {
    int hashCode = 0;
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) this)
      hashCode += keyValuePair.Key.GetHashCode();
    return hashCode;
  }

  private List<KeyValuePair<InkListItem, int>> orderedItems
  {
    get
    {
      List<KeyValuePair<InkListItem, int>> orderedItems = new List<KeyValuePair<InkListItem, int>>();
      orderedItems.AddRange((IEnumerable<KeyValuePair<InkListItem, int>>) this);
      orderedItems.Sort((Comparison<KeyValuePair<InkListItem, int>>) ((x, y) => x.Value == y.Value ? x.Key.originName.CompareTo(y.Key.originName) : x.Value.CompareTo(y.Value)));
      return orderedItems;
    }
  }

  public override string ToString()
  {
    List<KeyValuePair<InkListItem, int>> orderedItems = this.orderedItems;
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < orderedItems.Count; ++index)
    {
      if (index > 0)
        stringBuilder.Append(", ");
      InkListItem key = orderedItems[index].Key;
      stringBuilder.Append(key.itemName);
    }
    return stringBuilder.ToString();
  }
}
