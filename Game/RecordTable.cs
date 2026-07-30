// Decompiled with JetBrains decompiler
// Type: RecordTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class RecordTable : Dictionary<string, SingleField>
{
  public static RecordTable Analysis(string data)
  {
    RecordTable recordTable = new RecordTable();
    Dictionary<string, SingleField> dictionary = JsonTool.Json2Dictionary<SingleField>(data);
    List<string> stringList = new List<string>((IEnumerable<string>) dictionary.Keys);
    for (int index = 0; index < stringList.Count; ++index)
      recordTable.Add(stringList[index], dictionary[stringList[index]]);
    return recordTable;
  }

  public static string Serialize(RecordTable table)
  {
    return JsonTool.Dictionary2Json<SingleField>((Dictionary<string, SingleField>) table);
  }

  public SingleField GetRecord(string key)
  {
    return this.ContainsKey(key) ? this[key] : throw new Exception("RecordTable Not Find " + key);
  }

  public string GetRecord(string key, string defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetString() : defaultValue;
  }

  public bool GetRecord(string key, bool defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetBool() : defaultValue;
  }

  public int GetRecord(string key, int defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetInt() : defaultValue;
  }

  public float GetRecord(string key, float defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetFloat() : defaultValue;
  }

  public Vector2 GetRecord(string key, Vector2 defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetVector2() : defaultValue;
  }

  public Vector3 GetRecord(string key, Vector3 defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetVector3() : defaultValue;
  }

  public Color GetRecord(string key, Color defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetColor() : defaultValue;
  }

  public T GetEnumRecord<T>(string key, T defaultValue) where T : struct
  {
    return this.ContainsKey(key) ? this[key].GetEnum<T>() : defaultValue;
  }

  public Dictionary<int, string> GetRecord(string key, Dictionary<int, string> defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetDictionaryIntString() : defaultValue;
  }

  public Dictionary<int, int> GetRecord(string key, Dictionary<int, int> defaultValue)
  {
    return this.ContainsKey(key) ? this[key].GetDictionaryIntInt() : defaultValue;
  }

  public void SetRecord(string key, string value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, int value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, bool value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, float value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, Vector2 value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, Vector3 value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, Color value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetEnumRecord(string key, Enum value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value.ToString());
    else
      this.Add(key, new SingleField(value.ToString()));
  }

  public void SetRecord(string key, Dictionary<int, int> value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }

  public void SetRecord(string key, Dictionary<int, string> value)
  {
    if (this.ContainsKey(key))
      this[key] = new SingleField(value);
    else
      this.Add(key, new SingleField(value));
  }
}
