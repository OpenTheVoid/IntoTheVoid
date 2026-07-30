// Decompiled with JetBrains decompiler
// Type: LanguageCacheData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LanguageCacheData
{
  public Dictionary<string, Dictionary<int, string>> cacheDict;

  public LanguageCacheData() => this.cacheDict = new Dictionary<string, Dictionary<int, string>>(3);

  public void AddLanguageData(string key, GlobalConfig.LanguageType lgType, string des)
  {
    if (string.IsNullOrEmpty(key))
      return;
    Dictionary<int, string> dictionary;
    if (!this.cacheDict.TryGetValue(key, out dictionary))
    {
      dictionary = new Dictionary<int, string>(3);
      this.cacheDict[key] = dictionary;
    }
    int key1 = (int) lgType;
    if (dictionary.TryGetValue(key1, out string _))
      LogManager.LogError($"已存在缓存Language ke={key},lgType={lgType}");
    else
      dictionary[key1] = des;
  }

  public bool GetLanguageDes(string key, GlobalConfig.LanguageType lgType, out string des)
  {
    des = "";
    Dictionary<int, string> dictionary;
    if (string.IsNullOrEmpty(key) || !this.cacheDict.TryGetValue(key, out dictionary))
      return false;
    int key1 = (int) lgType;
    return dictionary.TryGetValue(key1, out des);
  }

  public void Clear()
  {
    Dictionary<string, Dictionary<int, string>> cacheDict = this.cacheDict;
    // ISSUE: explicit non-virtual call
    if ((cacheDict != null ? ((cacheDict.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (KeyValuePair<string, Dictionary<int, string>> keyValuePair in this.cacheDict)
      keyValuePair.Value?.Clear();
    this.cacheDict.Clear();
  }
}
