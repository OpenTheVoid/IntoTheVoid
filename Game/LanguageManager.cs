// Decompiled with JetBrains decompiler
// Type: LanguageManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class LanguageManager : Singleton<LanguageManager>
{
  private static Dictionary<string, int> key2ShtDict;
  public static string LanguageIDZero = "[languageID == 0]";

  static LanguageManager()
  {
    LanguageManager.key2ShtDict = new Dictionary<string, int>(200);
    List<LanguageSht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<LanguageSht>();
    for (int index = 0; index < list.Count; ++index)
    {
      if (!string.IsNullOrEmpty(list[index].Key))
        LanguageManager.key2ShtDict[list[index].Key] = list[index].ID;
    }
  }

  public static string GetName(int languageID, params string[] strs)
  {
    if (languageID == 0)
      return LanguageManager.LanguageIDZero;
    LanguageSht data = (LanguageSht) Singleton<ExcelDataLoader>.GetInstance().Get(languageID, typeof (LanguageSht));
    return data == null ? GameFramework.Utility.Text.Format<int>("@Language_{0}", languageID) : LanguageManager.GetLanguageType(data, "Name", strs);
  }

  public static string GetNameByKey(string key, params string[] strs)
  {
    int key1;
    if (string.IsNullOrEmpty(key) || !LanguageManager.key2ShtDict.TryGetValue(key, out key1))
      return (string) null;
    LanguageSht data = Singleton<ExcelDataLoader>.GetInstance().Get<LanguageSht>(key1);
    return data == null ? (string) null : LanguageManager.GetLanguageType(data, "Name", strs);
  }

  public static string GetSubName(int languageID, params string[] strs)
  {
    if (languageID == 0)
      return LanguageManager.LanguageIDZero;
    LanguageSht data = (LanguageSht) Singleton<ExcelDataLoader>.GetInstance().Get(languageID, typeof (LanguageSht));
    return data == null ? GameFramework.Utility.Text.Format<int>("@Language_{0}", languageID) : LanguageManager.GetLanguageType(data, "SubName", strs);
  }

  public static string GetSubNameByKey(string key, params string[] strs)
  {
    int key1;
    if (string.IsNullOrEmpty(key) || !LanguageManager.key2ShtDict.TryGetValue(key, out key1))
      return $"@Language_{strs}";
    LanguageSht data = Singleton<ExcelDataLoader>.GetInstance().Get<LanguageSht>(key1);
    return data == null ? $"@Language_{strs}" : LanguageManager.GetLanguageType(data, "SubName", strs);
  }

  public static string GetSubText(int languageID, params string[] strs)
  {
    if (languageID == 0)
      return LanguageManager.LanguageIDZero;
    LanguageSht data = (LanguageSht) Singleton<ExcelDataLoader>.GetInstance().Get(languageID, typeof (LanguageSht));
    return data == null ? (string) null : LanguageManager.GetLanguageType(data, "SubText", strs);
  }

  public static string GetSubTextByKey(string key, params string[] strs)
  {
    int key1;
    if (string.IsNullOrEmpty(key) || !LanguageManager.key2ShtDict.TryGetValue(key, out key1))
      return (string) null;
    LanguageSht data = Singleton<ExcelDataLoader>.GetInstance().Get<LanguageSht>(key1);
    return data == null ? $"@Language_{strs}" : LanguageManager.GetLanguageType(data, "SubText", strs);
  }

  public static string GetText(int languageID, params string[] strs)
  {
    LanguageSht data = (LanguageSht) Singleton<ExcelDataLoader>.GetInstance().Get(languageID, typeof (LanguageSht));
    return data == null ? GameFramework.Utility.Text.Format<int>("@Language_{0}", languageID) : LanguageManager.GetLanguageType(data, "Text", strs);
  }

  public static string GetTextByKey(string key, params string[] strs)
  {
    int key1;
    if (string.IsNullOrEmpty(key) || !LanguageManager.key2ShtDict.TryGetValue(key, out key1))
      return (string) null;
    LanguageSht data = Singleton<ExcelDataLoader>.GetInstance().Get<LanguageSht>(key1);
    return data == null ? (string) null : LanguageManager.GetLanguageType(data, "Text", strs);
  }

  public static string GetBPText(int languageID, params string[] strs)
  {
    LanguageSht data = (LanguageSht) Singleton<ExcelDataLoader>.GetInstance().Get(languageID, typeof (LanguageSht));
    return data == null ? GameFramework.Utility.Text.Format<int>("@Language_{0}", languageID) : LanguageManager.GetLanguageType(data, "BPText", strs);
  }

  public static string GetKey(int languageID)
  {
    LanguageSht languageSht = (LanguageSht) Singleton<ExcelDataLoader>.GetInstance().Get(languageID, typeof (LanguageSht));
    return languageSht == null ? GameFramework.Utility.Text.Format<int>("@Language_{0}", languageID) : languageSht.Key;
  }

  public static string GetLanguageType(LanguageSht data, string languageType, params string[] strs)
  {
    string format = "";
    switch (languageType)
    {
      case "Name":
        switch (GlobalConfig.lType)
        {
          case GlobalConfig.LanguageType.Chinese:
            format = data.Zh_Name;
            break;
          case GlobalConfig.LanguageType.English:
            format = data.En_Name;
            break;
        }
        break;
      case "Text":
        switch (GlobalConfig.lType)
        {
          case GlobalConfig.LanguageType.Chinese:
            format = data.Zh_Text;
            break;
          case GlobalConfig.LanguageType.English:
            format = data.En_Text;
            break;
        }
        break;
      case "SubName":
        switch (GlobalConfig.lType)
        {
          case GlobalConfig.LanguageType.Chinese:
            format = data.Zh_SubName;
            break;
          case GlobalConfig.LanguageType.English:
            format = data.En_Name;
            break;
        }
        break;
      case "SubText":
        switch (GlobalConfig.lType)
        {
          case GlobalConfig.LanguageType.Chinese:
            format = data.Zh_SubText;
            break;
          case GlobalConfig.LanguageType.English:
            format = data.En_Name;
            break;
        }
        break;
      case "BPText":
        switch (GlobalConfig.lType)
        {
          case GlobalConfig.LanguageType.Chinese:
            format = data.Zh_BPText;
            break;
          case GlobalConfig.LanguageType.English:
            format = data.En_Text;
            break;
        }
        break;
    }
    if (strs != null)
    {
      if (strs.Length != 0)
      {
        try
        {
          format = string.Format(format, (object[]) strs);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) $"@xwh language占位符数量与传入参数长度不符!!!!!!!!!! id={data.ID},type={languageType},des={strs},lanuage={format},error={ex.Message}");
        }
      }
    }
    return format;
  }
}
