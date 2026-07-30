// Decompiled with JetBrains decompiler
// Type: KeyValueData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class KeyValueData
{
  public string key = "";
  public string value = "";

  public KeyValueData()
  {
  }

  public KeyValueData(string key, string value)
  {
    this.key = key;
    this.value = value;
  }

  public static Dictionary<string, string> KeyValueDataList2Dictionary(List<KeyValueData> list)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    if (list != null)
    {
      foreach (KeyValueData keyValueData in list)
        dictionary.Add(keyValueData.key, keyValueData.value);
    }
    return dictionary;
  }

  public static List<KeyValueData> Dictionary2KeyValueDataList(Dictionary<string, string> dic)
  {
    List<KeyValueData> keyValueDataList = new List<KeyValueData>();
    if (dic != null)
    {
      foreach (KeyValuePair<string, string> keyValuePair in dic)
      {
        KeyValueData keyValueData = new KeyValueData(keyValuePair.Key, keyValuePair.Value);
        keyValueDataList.Add(keyValueData);
      }
    }
    return keyValueDataList;
  }
}
