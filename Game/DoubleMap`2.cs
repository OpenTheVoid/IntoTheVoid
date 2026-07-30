// Decompiled with JetBrains decompiler
// Type: DoubleMap`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class DoubleMap<K, V>
{
  private readonly Dictionary<K, V> kv = new Dictionary<K, V>();
  private readonly Dictionary<V, K> vk = new Dictionary<V, K>();

  public int Count => this.kv.Count;

  public DoubleMap()
  {
  }

  public DoubleMap(int capacity)
  {
    this.kv = new Dictionary<K, V>(capacity);
    this.vk = new Dictionary<V, K>(capacity);
  }

  public void ForEach(Action<K, V> action)
  {
    if (action == null)
      return;
    foreach (K key in this.kv.Keys)
      action(key, this.kv[key]);
  }

  public List<K> Keys => new List<K>((IEnumerable<K>) this.kv.Keys);

  public List<V> Values => new List<V>((IEnumerable<V>) this.vk.Keys);

  public void Add(K key, V value)
  {
    if ((object) key == null || (object) value == null || this.kv.ContainsKey(key) || this.vk.ContainsKey(value))
      return;
    this.kv.Add(key, value);
    this.vk.Add(value, key);
  }

  public V GetValueByKey(K key)
  {
    return (object) key != null && this.kv.ContainsKey(key) ? this.kv[key] : default (V);
  }

  public K GetKeyByValue(V value)
  {
    return (object) value != null && this.vk.ContainsKey(value) ? this.vk[value] : default (K);
  }

  public void RemoveByKey(K key)
  {
    V key1;
    if ((object) key == null || !this.kv.TryGetValue(key, out key1))
      return;
    this.kv.Remove(key);
    this.vk.Remove(key1);
  }

  public void RemoveByValue(V value)
  {
    K key;
    if ((object) value == null || !this.vk.TryGetValue(value, out key))
      return;
    this.kv.Remove(key);
    this.vk.Remove(value);
  }

  public void Clear()
  {
    this.kv.Clear();
    this.vk.Clear();
  }

  public bool ContainsKey(K key) => (object) key != null && this.kv.ContainsKey(key);

  public bool ContainsValue(V value) => (object) value != null && this.vk.ContainsKey(value);

  public bool Contains(K key, V value)
  {
    return (object) key != null && (object) value != null && this.kv.ContainsKey(key) && this.vk.ContainsKey(value);
  }
}
