// Decompiled with JetBrains decompiler
// Type: Framework.JsonObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

#nullable disable
namespace Framework;

[GeneratedCode("simple-json", "1.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class JsonObject : 
  IDictionary<object, object>,
  ICollection<KeyValuePair<object, object>>,
  IEnumerable<KeyValuePair<object, object>>,
  IEnumerable
{
  private readonly Dictionary<object, object> _members;

  public object this[int index]
  {
    get => JsonObject.GetAtIndex((IDictionary<object, object>) this._members, index);
  }

  public ICollection<object> Keys => (ICollection<object>) this._members.Keys;

  public ICollection<object> Values => (ICollection<object>) this._members.Values;

  public object this[object key]
  {
    get => this._members[key];
    set => this._members[key] = value;
  }

  public int Count => this._members.Count;

  public bool IsReadOnly => false;

  public JsonObject() => this._members = new Dictionary<object, object>();

  public JsonObject(IEqualityComparer<object> comparer)
  {
    this._members = new Dictionary<object, object>(comparer);
  }

  internal static object GetAtIndex(IDictionary<object, object> obj, int index)
  {
    if (obj == null)
      throw new ArgumentNullException(nameof (obj));
    if (index >= obj.Count)
      throw new ArgumentOutOfRangeException(nameof (index));
    int num = 0;
    foreach (KeyValuePair<object, object> keyValuePair in (IEnumerable<KeyValuePair<object, object>>) obj)
    {
      if (num++ == index)
        return keyValuePair.Value;
    }
    return (object) null;
  }

  public void Add(object key, object value) => this._members.Add(key, value);

  public bool ContainsKey(object key) => this._members.ContainsKey(key);

  public bool Remove(object key) => this._members.Remove(key);

  public bool TryGetValue(object key, out object value)
  {
    return this._members.TryGetValue(key, out value);
  }

  public void Add(KeyValuePair<object, object> item) => this._members.Add(item.Key, item.Value);

  public void Clear() => this._members.Clear();

  public bool Contains(KeyValuePair<object, object> item)
  {
    return this._members.ContainsKey(item.Key) && this._members[item.Key] == item.Value;
  }

  public void CopyTo(KeyValuePair<object, object>[] array, int arrayIndex)
  {
    if (array == null)
      throw new ArgumentNullException(nameof (array));
    int count = this.Count;
    foreach (KeyValuePair<object, object> keyValuePair in this)
    {
      array[arrayIndex++] = keyValuePair;
      if (--count <= 0)
        break;
    }
  }

  public bool Remove(KeyValuePair<object, object> item) => this._members.Remove(item.Key);

  public IEnumerator<KeyValuePair<object, object>> GetEnumerator()
  {
    return (IEnumerator<KeyValuePair<object, object>>) this._members.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this._members.GetEnumerator();

  public override string ToString() => SimpleJsonTool.SerializeObject((object) this);
}
