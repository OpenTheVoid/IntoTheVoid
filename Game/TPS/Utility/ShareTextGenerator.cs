// Decompiled with JetBrains decompiler
// Type: TPS.Utility.ShareTextGenerator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Utility;

public static class ShareTextGenerator
{
  private static readonly Regex SItemRegex = new Regex("<S\\s+I=([^\\s>]+)(?:\\s+MI=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\})?\\s*>(.*?)<S>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private static readonly Regex SModBuildRegex = new Regex("<M\\s+I=([^\\s>]+)\\s+LI=([^\\s>]+)\\s+R=([^\\s>]+)\\s+LR=([^\\s>]+)\\s+PC=([^\\s>]+)\\s+PI=\\{([^\\}]*)\\}\\s+MO=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s+LM=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s*>(.*?)<M>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private static readonly Regex SFeRegex = new Regex("<F\\s+I=([^\\s>]+)\\s+FI=([^\\s>]+)\\s+A=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s*>(.*?)<F>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private const int LANGUAGE_MODBUILDID = 43198556;
  private const int LANGUAGE_FRAMEEXTERIOR = 43198557;
  private const int LANGUAGE_WEAPONEXTERIOR = 43198558;

  public static string GenerateStuffTypeShareText(int itemID, ShareModInfo modInfo = default (ShareModInfo))
  {
    if (itemID <= 0 || Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID) == null)
      return string.Empty;
    string originalText;
    if (modInfo.id != 0)
    {
      string str1 = string.Join(",", modInfo.CurrentAttributes.Select<KeyValuePair<int, float>, string>((Func<KeyValuePair<int, float>, string>) (kvp => $"{kvp.Key}:{kvp.Value}")));
      string str2 = $"I:{modInfo.id},L:{modInfo.LevelLv},A:{{{str1}}},P:{modInfo.Polarity},R:{modInfo.RivenType}";
      originalText = $"<S I={itemID} MI={{{str2}}}><S>";
    }
    else
      originalText = $"<S I={itemID}><S>";
    string text = LinkCompressor.CompressLink(originalText);
    LuaCSharpBridgeUtil.LuaCopyText(text);
    return text;
  }

  public static string GenerateModBuildTypeShareText(
    ItemData itemData,
    ItemData linkItemData,
    int polarizationCount,
    Dictionary<int, int> polarizationInfo,
    Dictionary<int, ShareModInfo> modsInfo,
    Dictionary<int, ShareModInfo> linkModsInfo)
  {
    if (itemData == null || Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemData.ItemID) == null)
      return string.Empty;
    int itemId = linkItemData != null ? linkItemData.ItemID : 0;
    int rank = linkItemData != null ? linkItemData.Rank : 0;
    string str1 = $"<M I={itemData.ItemID} LI={itemId} R={itemData.Rank} LR={rank} PC={polarizationCount}";
    StringBuilder stringBuilder1 = new StringBuilder();
    stringBuilder1.Append("PI={");
    if (polarizationInfo.Count > 0)
    {
      foreach (KeyValuePair<int, int> keyValuePair in polarizationInfo)
        stringBuilder1.Append($"{keyValuePair.Key}:{keyValuePair.Value},");
    }
    stringBuilder1.Append("}");
    string str2 = stringBuilder1.ToString();
    stringBuilder1.Clear();
    stringBuilder1.Append("MO={");
    if (modsInfo.Count > 0)
    {
      StringBuilder stringBuilder2 = new StringBuilder();
      foreach (KeyValuePair<int, ShareModInfo> keyValuePair in modsInfo)
      {
        stringBuilder2.Clear();
        int key = keyValuePair.Key;
        ShareModInfo shareModInfo = keyValuePair.Value;
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(shareModInfo.id);
        if (itemSht != null && Singleton<ExcelDataLoader>.instance.Get<ModSht>(itemSht.LinkID) != null)
        {
          if (itemSht.ItemType == ItemType.RivenMod)
          {
            stringBuilder2.Append($"I:{shareModInfo.id},L:{shareModInfo.LevelLv},");
            if (shareModInfo.CurrentAttributes.Count > 0)
            {
              stringBuilder2.Append("A:{");
              foreach (KeyValuePair<int, float> currentAttribute in shareModInfo.CurrentAttributes)
                stringBuilder2.Append($"{currentAttribute.Key}:{currentAttribute.Value},");
              stringBuilder2.Append($"}},P:{shareModInfo.Polarity},R:{shareModInfo.RivenType}");
            }
            else
              stringBuilder2.Append($"A:{{}},P:{shareModInfo.Polarity},R:{shareModInfo.RivenType}");
          }
          else
            stringBuilder2.Append($"I:{shareModInfo.id},L:{shareModInfo.LevelLv},A:{{}},P:{shareModInfo.Polarity},R:{shareModInfo.RivenType}");
          stringBuilder1.Append($"{key}:{{");
          stringBuilder1.Append(stringBuilder2);
          stringBuilder1.Append("},");
        }
      }
    }
    stringBuilder1.Append("}");
    string str3 = stringBuilder1.ToString();
    stringBuilder1.Clear();
    stringBuilder1.Append("LM={");
    if (linkModsInfo != null && linkModsInfo.Count > 0)
    {
      StringBuilder stringBuilder3 = new StringBuilder();
      foreach (KeyValuePair<int, ShareModInfo> keyValuePair in linkModsInfo)
      {
        stringBuilder3.Clear();
        int key = keyValuePair.Key;
        ShareModInfo shareModInfo = keyValuePair.Value;
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(shareModInfo.id);
        if (itemSht != null && Singleton<ExcelDataLoader>.instance.Get<ModSht>(itemSht.LinkID) != null)
        {
          if (itemSht.ItemType == ItemType.RivenMod)
          {
            stringBuilder3.Append($"I:{shareModInfo.id},L:{shareModInfo.LevelLv},");
            if (shareModInfo.CurrentAttributes.Count > 0)
            {
              stringBuilder3.Append("A:{");
              foreach (KeyValuePair<int, float> currentAttribute in shareModInfo.CurrentAttributes)
                stringBuilder3.Append($"{currentAttribute.Key}:{currentAttribute.Value},");
              stringBuilder3.Append($"}},P:{shareModInfo.Polarity},R:{shareModInfo.RivenType}");
            }
            else
              stringBuilder3.Append($"A:{{}},P:{shareModInfo.Polarity},R:{shareModInfo.RivenType}");
          }
          else
            stringBuilder3.Append($"I:{shareModInfo.id},L:{shareModInfo.LevelLv},A:{{}},P:{shareModInfo.Polarity},R:{shareModInfo.RivenType}");
          stringBuilder1.Append($"{key}:{{");
          stringBuilder1.Append(stringBuilder3);
          stringBuilder1.Append("},");
        }
      }
    }
    stringBuilder1.Append("}");
    string str4 = stringBuilder1.ToString();
    stringBuilder1.Clear();
    return LinkCompressor.CompressLink($"{str1} {str2} {str3} {str4}><M>");
  }

  public static string GenerateFrameExteriorShareText(
    ItemData itemData,
    Dictionary<int, int> accessory,
    Dictionary<int, ShareAccessoryItem> colorInfos,
    Dictionary<int, Dictionary<int, ShareAccessoryItem>> commonColorInfos)
  {
    if (itemData == null || Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemData.ItemID) == null)
      return string.Empty;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemData.CurrentSkin);
    if (itemSht == null)
      return string.Empty;
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(itemSht.LinkID);
    if (frameSuitSht == null)
      return string.Empty;
    string str1 = $"<F I={itemData.ItemID} FI={frameSuitSht.ID}";
    StringBuilder stringBuilder1 = new StringBuilder();
    StringBuilder stringBuilder2 = new StringBuilder();
    stringBuilder1.Append("A={");
    for (int key1 = 1; key1 <= 8; ++key1)
    {
      stringBuilder2.Clear();
      bool flag = false;
      int key2;
      if (accessory != null && accessory.TryGetValue(key1, out key2))
      {
        FrameAccessorySht frameAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(key2);
        if (frameAccessorySht != null)
        {
          int itemId = frameAccessorySht.ItemID;
          stringBuilder2.Append($"{key1}:{itemId}");
          flag = true;
        }
      }
      ShareAccessoryItem shareAccessoryItem;
      if (colorInfos != null && colorInfos.TryGetValue(key1, out shareAccessoryItem))
      {
        if (!flag)
          stringBuilder2.Append($"{key1}:0");
        if (shareAccessoryItem.GreatColor > 0)
          stringBuilder2.Append($":{shareAccessoryItem.GreatColor},");
        else
          stringBuilder2.Append($":{shareAccessoryItem.CurrentColor},");
      }
      else if (flag)
        stringBuilder2.Append(",");
      else
        continue;
      stringBuilder1.Append(stringBuilder2);
    }
    if (accessory != null)
    {
      foreach (KeyValuePair<int, int> keyValuePair1 in accessory)
      {
        int key3 = keyValuePair1.Key;
        if (key3 > 8)
        {
          int key4 = keyValuePair1.Value;
          FrameCommonAccessorySht commonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(key4);
          if (commonAccessorySht != null)
          {
            int itemId = commonAccessorySht.ItemID;
            stringBuilder2.Clear();
            stringBuilder2.Append($"{key3}:{itemId}");
            Dictionary<int, ShareAccessoryItem> dictionary;
            if (commonColorInfos != null && commonColorInfos.TryGetValue(key4, out dictionary))
            {
              if (dictionary != null && dictionary.Count > 0)
              {
                stringBuilder2.Append(":{");
                foreach (KeyValuePair<int, ShareAccessoryItem> keyValuePair2 in dictionary)
                {
                  int num1;
                  ShareAccessoryItem shareAccessoryItem1;
                  keyValuePair2.Deconstruct(out num1, out shareAccessoryItem1);
                  int num2 = num1;
                  ShareAccessoryItem shareAccessoryItem2 = shareAccessoryItem1;
                  stringBuilder2.Append($"{num2}");
                  if (shareAccessoryItem2.GreatColor > 0)
                    stringBuilder2.Append($":{shareAccessoryItem2.GreatColor},");
                  else
                    stringBuilder2.Append($":{shareAccessoryItem2.CurrentColor},");
                }
                stringBuilder2.Append("},");
              }
              else
                stringBuilder2.Append(",");
            }
            else
              stringBuilder2.Append(",");
            stringBuilder1.Append(stringBuilder2);
          }
        }
      }
    }
    stringBuilder1.Append("}");
    string str2 = stringBuilder1.ToString();
    return LinkCompressor.CompressLink($"{str1} {str2}><F>");
  }

  public static ShareModBuildInfo GenerateModBuildDataFromShareText(string content)
  {
    if (string.IsNullOrEmpty(content))
      return new ShareModBuildInfo();
    string input = LinkCompressor.DecompressAllLinks(content);
    if (string.IsNullOrEmpty(input))
      return new ShareModBuildInfo();
    MatchCollection matchCollection = ShareTextGenerator.SModBuildRegex.Matches(input);
    int count = matchCollection.Count;
    if (count == 0 || count > 1)
      return new ShareModBuildInfo();
    Match match = matchCollection[0];
    GroupCollection groups = match.Groups;
    return ShareTextGenerator.ParseModBuildInfo(match, groups[groups.Count - 1].Value);
  }

  private static ShareModBuildInfo ParseModBuildInfo(Match match, string displayText)
  {
    try
    {
      ShareModBuildInfo modBuildInfo = new ShareModBuildInfo()
      {
        id = int.Parse(match.Groups[1].Value),
        linkID = int.Parse(match.Groups[2].Value),
        Rank = int.Parse(match.Groups[3].Value),
        LinkRank = int.Parse(match.Groups[4].Value),
        PolarizationCount = int.Parse(match.Groups[5].Value),
        displayText = displayText
      };
      string polarityInfoStr = match.Groups[6].Value;
      modBuildInfo.PolarityInfo = ShareTextGenerator.ParsePolarityInfoDictionary(polarityInfoStr);
      string modsStr1 = match.Groups[7].Value;
      modBuildInfo.Mods = ShareTextGenerator.ParseModsDictionary(modsStr1);
      string modsStr2 = match.Groups[8].Value;
      modBuildInfo.LinkMods = ShareTextGenerator.ParseModsDictionary(modsStr2);
      return modBuildInfo;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析ModBuildInfo失败: " + ex.Message));
      return new ShareModBuildInfo()
      {
        displayText = displayText,
        PolarityInfo = new Dictionary<int, int>(),
        Mods = new Dictionary<int, ShareModInfo>()
      };
    }
  }

  private static Dictionary<int, ShareModInfo> ParseModsDictionary(string modsStr)
  {
    Dictionary<int, ShareModInfo> modsDictionary = new Dictionary<int, ShareModInfo>();
    if (string.IsNullOrEmpty(modsStr))
      return modsDictionary;
    modsStr = modsStr.TrimEnd(',', ' ');
    foreach (Match match in Regex.Matches(modsStr, "(\\d+):\\{((?:[^{}]|\\{[^{}]*\\})*?)\\}"))
    {
      try
      {
        int key = int.Parse(match.Groups[1].Value);
        ShareModInfo singleMod = ShareTextGenerator.ParseSingleMod(match.Groups[2].Value);
        modsDictionary[key] = singleMod;
      }
      catch (Exception ex)
      {
        LogManager.LogError("解析单个Mod键值对失败: " + ex.Message);
      }
    }
    return modsDictionary;
  }

  private static Dictionary<int, int> ParsePolarityInfoDictionary(string polarityInfoStr)
  {
    Dictionary<int, int> polarityInfoDictionary = new Dictionary<int, int>();
    if (string.IsNullOrEmpty(polarityInfoStr))
      return polarityInfoDictionary;
    foreach (string str in polarityInfoStr.Split(',', StringSplitOptions.None))
    {
      string[] strArray = str.Split(':', StringSplitOptions.None);
      int result1;
      int result2;
      if (strArray.Length == 2 && int.TryParse(strArray[0].Trim(), out result1) && int.TryParse(strArray[1].Trim(), out result2))
        polarityInfoDictionary[result1] = result2;
    }
    return polarityInfoDictionary;
  }

  private static ShareModInfo ParseSingleMod(string modStr)
  {
    ShareModInfo singleMod = new ShareModInfo();
    Dictionary<int, float> dictionary = new Dictionary<int, float>();
    Match match1 = Regex.Match(modStr, "I:(\\d+)");
    Match match2 = Regex.Match(modStr, "L:(\\d+)");
    Match match3 = Regex.Match(modStr, "P:(\\d+)");
    Match match4 = Regex.Match(modStr, "R:(\\d+)");
    if (match1.Success)
      singleMod.id = int.Parse(match1.Groups[1].Value);
    if (match2.Success)
      singleMod.LevelLv = int.Parse(match2.Groups[1].Value);
    if (match3.Success)
      singleMod.Polarity = int.Parse(match3.Groups[1].Value);
    if (match4.Success)
      singleMod.RivenType = int.Parse(match4.Groups[1].Value);
    Match match5 = Regex.Match(modStr, "A:\\{([^\\}]*)\\}");
    if (match5.Success)
    {
      string str1 = match5.Groups[1].Value.Trim();
      if (!string.IsNullOrEmpty(str1))
      {
        foreach (string str2 in str1.Split(',', StringSplitOptions.None))
        {
          string[] strArray = str2.Split(':', StringSplitOptions.None);
          if (strArray.Length == 2)
          {
            string s1 = strArray[0].Trim();
            string s2 = strArray[1].Trim();
            int key = 0;
            ref int local = ref key;
            float result;
            if (int.TryParse(s1, out local) && float.TryParse(s2, out result))
              dictionary[key] = result;
          }
        }
      }
    }
    singleMod.CurrentAttributes = dictionary;
    return singleMod;
  }

  public static ShareFrameExteriorInfo GenerateFrameExteriorDataFromShareText(string content)
  {
    if (string.IsNullOrEmpty(content))
      return new ShareFrameExteriorInfo();
    string input = LinkCompressor.DecompressAllLinks(content);
    if (string.IsNullOrEmpty(input))
      return new ShareFrameExteriorInfo();
    MatchCollection matchCollection = ShareTextGenerator.SFeRegex.Matches(input);
    int count = matchCollection.Count;
    if (count == 0 || count > 1)
      return new ShareFrameExteriorInfo();
    Match match = matchCollection[0];
    GroupCollection groups = match.Groups;
    return ShareTextGenerator.ParseFrameExteriorInfo(match, groups[groups.Count - 1].Value);
  }

  private static ShareFrameExteriorInfo ParseFrameExteriorInfo(Match match, string displayText)
  {
    try
    {
      ShareFrameExteriorInfo info = new ShareFrameExteriorInfo()
      {
        id = int.Parse(match.Groups[1].Value),
        frameSuitID = int.Parse(match.Groups[2].Value),
        displayText = displayText,
        Accessory = new Dictionary<int, int>(),
        ColorInfos = new Dictionary<int, ShareAccessoryItem>(),
        AccessoryColorInfos = new Dictionary<int, Dictionary<int, ShareAccessoryItem>>()
      };
      ShareTextGenerator.ParseAccessoryString(match.Groups[3].Value, ref info);
      return info;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析FeInfo失败: " + ex.Message));
      return new ShareFrameExteriorInfo()
      {
        displayText = displayText,
        Accessory = new Dictionary<int, int>(),
        ColorInfos = new Dictionary<int, ShareAccessoryItem>(),
        AccessoryColorInfos = new Dictionary<int, Dictionary<int, ShareAccessoryItem>>()
      };
    }
  }

  private static void ParseAccessoryString(string acStr, ref ShareFrameExteriorInfo info)
  {
    if (string.IsNullOrEmpty(acStr))
      return;
    foreach (Match match in Regex.Matches(acStr, "(\\d+):(\\d+)(?::((?:\\{[^\\}]*\\}|[^,]+)))?"))
    {
      int result1;
      int result2;
      if (int.TryParse(match.Groups[1].Value, out result1) && int.TryParse(match.Groups[2].Value, out result2))
      {
        string str = match.Groups[3].Success ? match.Groups[3].Value : "";
        if (result1 <= 8)
        {
          info.Accessory[result1] = result2;
          if (!string.IsNullOrEmpty(str))
          {
            ShareAccessoryItem shareAccessoryItem = new ShareAccessoryItem()
            {
              slot = result1
            };
            int result3;
            if (int.TryParse(str, out result3))
              shareAccessoryItem.GreatColor = result3;
            else
              shareAccessoryItem.CurrentColor = str;
            info.ColorInfos[result1] = shareAccessoryItem;
          }
        }
        else
        {
          info.Accessory[result1] = result2;
          if (str.StartsWith("{"))
            info.AccessoryColorInfos[result2] = ShareTextGenerator.ParseAccessoryColorDictionary(str);
        }
      }
    }
  }

  private static Dictionary<int, ShareAccessoryItem> ParseAccessoryColorDictionary(string dictStr)
  {
    Dictionary<int, ShareAccessoryItem> accessoryColorDictionary = new Dictionary<int, ShareAccessoryItem>();
    if (string.IsNullOrEmpty(dictStr))
      return accessoryColorDictionary;
    dictStr = dictStr.Trim('{', '}');
    foreach (string str in dictStr.Split(',', StringSplitOptions.None))
    {
      string[] strArray = str.Split(':', StringSplitOptions.None);
      int result1;
      if (strArray.Length == 2 && int.TryParse(strArray[0], out result1))
      {
        string s = strArray[1];
        ShareAccessoryItem shareAccessoryItem = new ShareAccessoryItem()
        {
          slot = result1
        };
        int result2;
        if (int.TryParse(s, out result2))
          shareAccessoryItem.GreatColor = result2;
        else
          shareAccessoryItem.CurrentColor = s;
        accessoryColorDictionary[result1] = shareAccessoryItem;
      }
    }
    return accessoryColorDictionary;
  }

  public static string GetModBuildInfoText(string itemName)
  {
    return $"[{string.Format(LanguageManager.GetText(43198556), (object) itemName)}]";
  }

  public static string GetFrameExteriorInfoText(string itemName)
  {
    return $"[{string.Format(LanguageManager.GetText(43198557), (object) itemName)}]";
  }

  public static string GetWeaponExteriorInfoText(string itemName)
  {
    return $"[{string.Format(LanguageManager.GetText(43198558), (object) itemName)}]";
  }
}
