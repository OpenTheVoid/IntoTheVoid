// Decompiled with JetBrains decompiler
// Type: UIShareLinkTMPText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
public class UIShareLinkTMPText : TextMeshProUGUI, IPointerClickHandler, IEventSystemHandler
{
  [SerializeField]
  private UIShareLinkTMPText.ItemClickEvent m_OnItemClick = new UIShareLinkTMPText.ItemClickEvent();
  [SerializeField]
  private UIShareLinkTMPText.ModBuildClickEvent m_OnModBuildClick = new UIShareLinkTMPText.ModBuildClickEvent();
  [SerializeField]
  private UIShareLinkTMPText.FrameExteriorClickEvent m_OnFrameExteriorClick = new UIShareLinkTMPText.FrameExteriorClickEvent();
  public Action<string, UIShareLinkTMPText.ModInfo> OnItemClickEvent;
  public Action<UIShareLinkTMPText.ModBuildInfo> OnModBuildClickEvent;
  public Action<UIShareLinkTMPText.FrameExteriorInfo> OnFrameExteriorClickEvent;
  [Header("颜色设置")]
  [SerializeField]
  private Color m_ItemColor = new Color(0.2f, 0.8f, 0.2f);
  [SerializeField]
  private Color m_ModBuildColor = new Color(0.8f, 0.2f, 0.8f);
  [SerializeField]
  private Color m_FrameExteriorColor = new Color(0.8f, 0.2f, 0.1f);
  [SerializeField]
  private Color m_DefaultColor = Color.white;
  [Header("品质颜色")]
  [SerializeField]
  private Color m_CommonColor = Color.white;
  [SerializeField]
  private Color m_UncommonColor = Color.green;
  [SerializeField]
  private Color m_RareColor = Color.blue;
  [SerializeField]
  private Color m_EpicColor = new Color(0.6f, 0.2f, 0.8f);
  [SerializeField]
  private Color m_LegendaryColor = new Color(1f, 0.5f, 0.0f);
  [Header("非富文本模式设置")]
  [SerializeField]
  private bool m_UseVertexColors = true;
  private readonly List<UIShareLinkTMPText.ShareLinkInfo> m_ShareInfos = new List<UIShareLinkTMPText.ShareLinkInfo>();
  private static readonly Regex s_ItemRegex = new Regex("<S\\s+I=([^\\s>]+)(?:\\s+MI=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\})?\\s*>(.*?)<S>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private static readonly Regex s_ModBuildRegex = new Regex("<M\\s+I=([^\\s>]+)\\s+LI=([^\\s>]+)\\s+R=([^\\s>]+)\\s+LR=([^\\s>]+)\\s+PC=([^\\s>]+)\\s+PI=\\{([^\\}]*)\\}\\s+MO=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s+LM=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s*>(.*?)<M>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private static readonly Regex s_FeRegex = new Regex("<F\\s+I=([^\\s>]+)\\s+FI=([^\\s>]+)\\s+A=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s*>(.*?)<F>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private string m_OriginalText;
  private string m_CleanText;
  private bool m_NeedUpdateColors;

  public UIShareLinkTMPText.ItemClickEvent onItemClick
  {
    get => this.m_OnItemClick;
    set => this.m_OnItemClick = value;
  }

  public UIShareLinkTMPText.ModBuildClickEvent onModBuildClick
  {
    get => this.m_OnModBuildClick;
    set => this.m_OnModBuildClick = value;
  }

  public UIShareLinkTMPText.FrameExteriorClickEvent onFrameExteriorClick
  {
    get => this.m_OnFrameExteriorClick;
    set => this.m_OnFrameExteriorClick = value;
  }

  public new string text
  {
    get => this.m_OriginalText;
    set
    {
      this.m_OriginalText = value;
      this.ProcessText(value);
      if (!this.m_UseVertexColors || !this.isActiveAndEnabled)
        return;
      this.StartCoroutine(this.ApplyVertexColorsDelayed());
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.richText = false;
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.onItemClick.AddListener(new UnityAction<string, UIShareLinkTMPText.ModInfo>(this.OnItemClickHandler));
    this.onModBuildClick.AddListener(new UnityAction<UIShareLinkTMPText.ModBuildInfo>(this.OnModBuildClickHandler));
    this.onFrameExteriorClick.AddListener(new UnityAction<UIShareLinkTMPText.FrameExteriorInfo>(this.OnFrameExteriorClickHandler));
    if (!this.m_UseVertexColors || !this.m_NeedUpdateColors)
      return;
    this.StartCoroutine(this.ApplyVertexColorsDelayed());
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.onItemClick.RemoveListener(new UnityAction<string, UIShareLinkTMPText.ModInfo>(this.OnItemClickHandler));
    this.onModBuildClick.RemoveListener(new UnityAction<UIShareLinkTMPText.ModBuildInfo>(this.OnModBuildClickHandler));
    this.onFrameExteriorClick.RemoveListener(new UnityAction<UIShareLinkTMPText.FrameExteriorInfo>(this.OnFrameExteriorClickHandler));
  }

  private void ProcessText(string content)
  {
    string input = LinkCompressor.DecompressAllLinks(content);
    this.m_ShareInfos.Clear();
    StringBuilder stringBuilder = new StringBuilder();
    int startIndex = 0;
    int num1 = 0;
    List<(Match, string)> valueTupleList = new List<(Match, string)>();
    foreach (Match match in UIShareLinkTMPText.s_ItemRegex.Matches(input))
      valueTupleList.Add((match, "item"));
    foreach (Match match in UIShareLinkTMPText.s_ModBuildRegex.Matches(input))
      valueTupleList.Add((match, "modbuild"));
    foreach (Match match in UIShareLinkTMPText.s_FeRegex.Matches(input))
      valueTupleList.Add((match, "frameExterior"));
    valueTupleList.Sort((Comparison<(Match, string)>) (((Match match, string) a, (Match match, string) b) => a.match.Index.CompareTo(b.match.Index)));
    foreach ((Match match, string str1) in valueTupleList)
    {
      string str2 = input.Substring(startIndex, match.Index - startIndex);
      stringBuilder.Append(str2);
      int num2 = num1 + str2.Length;
      string s = match.Groups[1].Value;
      GroupCollection groups = match.Groups;
      string displayText = groups[groups.Count - 1].Value;
      Dictionary<string, string> dictionary = new Dictionary<string, string>();
      Color color = this.m_CommonColor;
      string str3 = "";
      UIShareLinkTMPText.ModInfo modInfo = (UIShareLinkTMPText.ModInfo) null;
      UIShareLinkTMPText.ModBuildInfo modBuildInfo = (UIShareLinkTMPText.ModBuildInfo) null;
      UIShareLinkTMPText.FrameExteriorInfo frameExteriorInfo = (UIShareLinkTMPText.FrameExteriorInfo) null;
      int result;
      if (str1 == "item" && int.TryParse(s, out result))
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(result);
        if (itemSht == null)
          return;
        string modInfoStr = match.Groups[2].Value;
        if (!string.IsNullOrEmpty(modInfoStr))
        {
          modInfo = this.ParseModInfo(modInfoStr);
          displayText = $"[{GameEntry.Lua.GetRivenModName(modInfo.id, modInfo.RivenType, modInfo.CurrentAttributes)}]";
        }
        else
          displayText = $"[{itemSht.ShowName}]";
        str3 = displayText;
        color = this.m_ItemColor;
      }
      else if (str1 == "modbuild" && int.TryParse(s, out result))
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(result);
        if (itemSht == null)
          return;
        displayText = ShareTextGenerator.GetModBuildInfoText(itemSht.ShowName);
        str3 = displayText;
        color = this.m_ModBuildColor;
        modBuildInfo = this.ParseModBuildInfo(match, displayText);
      }
      else if (str1 == "frameExterior" && int.TryParse(s, out result))
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(result);
        if (itemSht == null)
          return;
        displayText = ShareTextGenerator.GetFrameExteriorInfoText(itemSht.ShowName);
        str3 = displayText;
        color = this.m_FrameExteriorColor;
        frameExteriorInfo = this.ParseFrameExteriorInfo(match, displayText);
      }
      this.m_ShareInfos.Add(new UIShareLinkTMPText.ShareLinkInfo()
      {
        startIndex = num2,
        length = displayText.Length,
        type = str1,
        id = s,
        name = str3,
        modInfo = modInfo,
        modBuildInfo = modBuildInfo,
        frameExteriorInfo = frameExteriorInfo,
        attributes = dictionary,
        highlightColor = color
      });
      stringBuilder.Append(displayText);
      num1 = num2 + displayText.Length;
      startIndex = match.Index + match.Length;
    }
    stringBuilder.Append(input.Substring(startIndex));
    this.m_CleanText = stringBuilder.ToString();
    base.text = this.m_CleanText;
    this.m_NeedUpdateColors = true;
  }

  private UIShareLinkTMPText.ModBuildInfo ParseModBuildInfo(Match match, string displayText)
  {
    try
    {
      return new UIShareLinkTMPText.ModBuildInfo()
      {
        id = int.Parse(match.Groups[1].Value),
        linkID = int.Parse(match.Groups[2].Value),
        Rank = int.Parse(match.Groups[3].Value),
        LinkRank = int.Parse(match.Groups[4].Value),
        PolarizationCount = int.Parse(match.Groups[5].Value),
        displayText = displayText,
        PolarityInfo = this.ParsePolarityInfoDictionary(match.Groups[6].Value),
        Mods = this.ParseModsDictionary(match.Groups[7].Value),
        LinkMods = this.ParseModsDictionary(match.Groups[8].Value)
      };
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析ModBuildInfo失败: " + ex.Message));
      return new UIShareLinkTMPText.ModBuildInfo()
      {
        displayText = displayText,
        PolarityInfo = new Dictionary<int, int>(),
        Mods = new Dictionary<int, UIShareLinkTMPText.ModInfo>(),
        LinkMods = new Dictionary<int, UIShareLinkTMPText.ModInfo>()
      };
    }
  }

  private Dictionary<int, UIShareLinkTMPText.ModInfo> ParseModsDictionary(string modsStr)
  {
    Dictionary<int, UIShareLinkTMPText.ModInfo> modsDictionary = new Dictionary<int, UIShareLinkTMPText.ModInfo>();
    if (string.IsNullOrEmpty(modsStr))
      return modsDictionary;
    modsStr = modsStr.TrimEnd(',', ' ');
    foreach (Match match in Regex.Matches(modsStr, "(\\d+):\\{((?:[^{}]|\\{[^{}]*\\})*?)\\}"))
    {
      try
      {
        int key = int.Parse(match.Groups[1].Value);
        UIShareLinkTMPText.ModInfo singleMod = this.ParseSingleMod(match.Groups[2].Value);
        if (singleMod != null)
          modsDictionary[key] = singleMod;
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("解析单个Mod键值对失败: " + ex.Message));
      }
    }
    return modsDictionary;
  }

  private Dictionary<int, int> ParsePolarityInfoDictionary(string polarityInfoStr)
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

  private UIShareLinkTMPText.ModInfo[] ParseModsArray(string modsStr)
  {
    List<UIShareLinkTMPText.ModInfo> modInfoList = new List<UIShareLinkTMPText.ModInfo>();
    foreach (Match match in Regex.Matches(modsStr, "\\{([^\\}]+)\\}"))
    {
      try
      {
        UIShareLinkTMPText.ModInfo singleMod = this.ParseSingleMod(match.Groups[1].Value);
        if (singleMod != null)
          modInfoList.Add(singleMod);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("解析单个Mod失败: " + ex.Message));
      }
    }
    return modInfoList.ToArray();
  }

  private UIShareLinkTMPText.ModInfo ParseSingleMod(string modStr)
  {
    UIShareLinkTMPText.ModInfo singleMod = new UIShareLinkTMPText.ModInfo();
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

  private UIShareLinkTMPText.ModInfo ParseModInfo(string modInfoStr)
  {
    UIShareLinkTMPText.ModInfo modInfo = new UIShareLinkTMPText.ModInfo();
    Dictionary<int, float> dictionary = new Dictionary<int, float>();
    if (string.IsNullOrEmpty(modInfoStr))
      return modInfo;
    Match match1 = Regex.Match(modInfoStr, "I:(\\d+)");
    Match match2 = Regex.Match(modInfoStr, "L:(\\d+)");
    Match match3 = Regex.Match(modInfoStr, "P:(\\d+)");
    Match match4 = Regex.Match(modInfoStr, "R:(\\d+)");
    if (match1.Success)
      modInfo.id = int.Parse(match1.Groups[1].Value);
    if (match2.Success)
      modInfo.LevelLv = int.Parse(match2.Groups[1].Value);
    if (match3.Success)
      modInfo.Polarity = int.Parse(match3.Groups[1].Value);
    if (match4.Success)
      modInfo.RivenType = int.Parse(match4.Groups[1].Value);
    Match match5 = Regex.Match(modInfoStr, "A:\\{([^\\}]*)\\}");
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
    modInfo.CurrentAttributes = dictionary;
    return modInfo;
  }

  private UIShareLinkTMPText.FrameExteriorInfo ParseFrameExteriorInfo(
    Match match,
    string displayText)
  {
    try
    {
      UIShareLinkTMPText.FrameExteriorInfo frameExteriorInfo = new UIShareLinkTMPText.FrameExteriorInfo()
      {
        id = int.Parse(match.Groups[1].Value),
        frameSuitID = int.Parse(match.Groups[2].Value),
        displayText = displayText
      };
      Dictionary<int, int> accessory;
      Dictionary<int, ShareAccessoryItem> colorInfos;
      Dictionary<int, Dictionary<int, ShareAccessoryItem>> accessoryColorInfos;
      if (this.TryParseAcDictionary(match.Groups[3].Value, out accessory, out colorInfos, out accessoryColorInfos))
      {
        frameExteriorInfo.Accessory = accessory;
        frameExteriorInfo.ColorInfos = colorInfos;
        frameExteriorInfo.AccessoryColorInfos = accessoryColorInfos;
      }
      return frameExteriorInfo;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析FeInfo失败: " + ex.Message));
      return new UIShareLinkTMPText.FrameExteriorInfo()
      {
        displayText = displayText,
        Accessory = new Dictionary<int, int>(),
        ColorInfos = new Dictionary<int, ShareAccessoryItem>(),
        AccessoryColorInfos = new Dictionary<int, Dictionary<int, ShareAccessoryItem>>()
      };
    }
  }

  private bool TryParseAcDictionary(
    string accessoryStr,
    out Dictionary<int, int> accessory,
    out Dictionary<int, ShareAccessoryItem> colorInfos,
    out Dictionary<int, Dictionary<int, ShareAccessoryItem>> accessoryColorInfos)
  {
    accessory = new Dictionary<int, int>();
    colorInfos = new Dictionary<int, ShareAccessoryItem>();
    accessoryColorInfos = new Dictionary<int, Dictionary<int, ShareAccessoryItem>>();
    if (string.IsNullOrEmpty(accessoryStr))
      return false;
    accessoryStr = accessoryStr.TrimEnd(',', ' ');
    List<string> stringList1 = UIShareLinkTMPText.SplitTopLevel(accessoryStr, ',');
    bool acDictionary = false;
    foreach (string str1 in stringList1)
    {
      string input1 = str1.Trim();
      if (input1.Length != 0)
      {
        List<string> stringList2 = UIShareLinkTMPText.SplitTopLevel(input1, ':');
        int result1;
        int result2;
        if (stringList2.Count >= 2 && int.TryParse(stringList2[0].Trim(), out result1) && int.TryParse(stringList2[1].Trim(), out result2))
        {
          accessory[result1] = result2;
          acDictionary = true;
          if (stringList2.Count != 2)
          {
            string s1 = stringList2[2].Trim();
            ShareAccessoryItem shareAccessoryItem1;
            if (result1 <= 8)
            {
              if (!s1.StartsWith("{"))
              {
                shareAccessoryItem1 = new ShareAccessoryItem();
                shareAccessoryItem1.slot = result1;
                ShareAccessoryItem shareAccessoryItem2 = shareAccessoryItem1;
                int result3;
                if (int.TryParse(s1, out result3))
                  shareAccessoryItem2.GreatColor = result3;
                else
                  shareAccessoryItem2.CurrentColor = s1;
                colorInfos[result1] = shareAccessoryItem2;
              }
            }
            else if (s1.StartsWith("{"))
            {
              string input2 = s1;
              if (input2.StartsWith("{"))
                input2 = input2.Substring(1);
              if (input2.EndsWith("}"))
                input2 = input2.Substring(0, input2.Length - 1);
              List<string> stringList3 = UIShareLinkTMPText.SplitTopLevel(input2, ',');
              Dictionary<int, ShareAccessoryItem> dictionary = new Dictionary<int, ShareAccessoryItem>();
              foreach (string str2 in stringList3)
              {
                string input3 = str2.Trim();
                if (input3.Length != 0)
                {
                  List<string> stringList4 = UIShareLinkTMPText.SplitTopLevel(input3, ':');
                  int result4;
                  if (stringList4.Count == 2 && int.TryParse(stringList4[0].Trim(), out result4))
                  {
                    string s2 = stringList4[1].Trim();
                    shareAccessoryItem1 = new ShareAccessoryItem();
                    shareAccessoryItem1.slot = result4;
                    ShareAccessoryItem shareAccessoryItem3 = shareAccessoryItem1;
                    int result5;
                    if (int.TryParse(s2, out result5))
                      shareAccessoryItem3.GreatColor = result5;
                    else
                      shareAccessoryItem3.CurrentColor = s2;
                    dictionary[result4] = shareAccessoryItem3;
                  }
                }
              }
              accessoryColorInfos[result2] = dictionary;
            }
          }
        }
      }
    }
    return acDictionary;
  }

  private static List<string> SplitTopLevel(string input, char separator)
  {
    List<string> stringList = new List<string>();
    if (string.IsNullOrEmpty(input))
      return stringList;
    int num = 0;
    int startIndex = 0;
    for (int index = 0; index < input.Length; ++index)
    {
      char ch = input[index];
      switch (ch)
      {
        case '{':
          ++num;
          break;
        case '}':
          if (num > 0)
          {
            --num;
            break;
          }
          break;
        default:
          if ((int) ch == (int) separator && num == 0)
          {
            stringList.Add(input.Substring(startIndex, index - startIndex));
            startIndex = index + 1;
            break;
          }
          break;
      }
    }
    stringList.Add(input.Substring(startIndex));
    return stringList;
  }

  private Dictionary<int, UIShareLinkTMPText.AccessoryItem> ParseAcDictionary(string acStr)
  {
    Dictionary<int, UIShareLinkTMPText.AccessoryItem> acDictionary = new Dictionary<int, UIShareLinkTMPText.AccessoryItem>();
    if (string.IsNullOrEmpty(acStr))
      return acDictionary;
    acStr = acStr.TrimEnd(',', ' ');
    foreach (string str1 in acStr.Split(',', StringSplitOptions.None))
    {
      if (!string.IsNullOrEmpty(str1.Trim()))
      {
        string[] strArray = str1.Split(':', StringSplitOptions.None);
        int result1;
        if (strArray.Length == 3 && int.TryParse(strArray[0].Trim(), out result1))
        {
          UIShareLinkTMPText.AccessoryItem accessoryItem = new UIShareLinkTMPText.AccessoryItem()
          {
            slot = result1
          };
          int result2;
          if (int.TryParse(strArray[1].Trim(), out result2))
            accessoryItem.id = result2;
          string str2 = strArray[2].Trim();
          accessoryItem.colorData = str2;
          acDictionary[result1] = accessoryItem;
        }
      }
    }
    return acDictionary;
  }

  private Dictionary<int, int> ParseIntDictionary(string dictStr)
  {
    Dictionary<int, int> intDictionary = new Dictionary<int, int>();
    if (string.IsNullOrEmpty(dictStr))
      return intDictionary;
    dictStr = dictStr.TrimEnd(',', ' ');
    foreach (string str in dictStr.Split(',', StringSplitOptions.None))
    {
      if (!string.IsNullOrEmpty(str.Trim()))
      {
        string[] strArray = str.Split(':', StringSplitOptions.None);
        int result1;
        int result2;
        if (strArray.Length == 2 && int.TryParse(strArray[0].Trim(), out result1) && int.TryParse(strArray[1].Trim(), out result2))
          intDictionary[result1] = result2;
      }
    }
    return intDictionary;
  }

  private Dictionary<int, string> ParseSTRDictionary(string dictStr)
  {
    Dictionary<int, string> strDictionary = new Dictionary<int, string>();
    if (string.IsNullOrEmpty(dictStr))
      return strDictionary;
    dictStr = dictStr.TrimEnd(',', ' ');
    foreach (string str in dictStr.Split(',', StringSplitOptions.None))
    {
      if (!string.IsNullOrEmpty(str.Trim()))
      {
        string[] strArray = str.Split(':', StringSplitOptions.None);
        int result;
        if (strArray.Length == 2 && int.TryParse(strArray[0].Trim(), out result))
          strDictionary[result] = strArray[1].Trim();
      }
    }
    return strDictionary;
  }

  private IEnumerator ApplyVertexColorsDelayed()
  {
    yield return (object) null;
    this.ApplyVertexColors();
    this.m_NeedUpdateColors = false;
  }

  private void ApplyVertexColors()
  {
    if (this.m_ShareInfos.Count == 0)
      return;
    this.ForceMeshUpdate(false, false);
    if (this.textInfo == null || this.textInfo.characterCount == 0)
      return;
    for (int index1 = 0; index1 < this.textInfo.materialCount; ++index1)
    {
      TMP_MeshInfo tmpMeshInfo = this.textInfo.meshInfo[index1];
      Color32[] colors32 = tmpMeshInfo.colors32;
      if (colors32 != null && colors32.Length != 0)
      {
        for (int index2 = 0; index2 < colors32.Length; ++index2)
          colors32[index2] = (Color32) this.m_DefaultColor;
        foreach (UIShareLinkTMPText.ShareLinkInfo shareInfo in this.m_ShareInfos)
        {
          int startIndex = shareInfo.startIndex;
          while (true)
          {
            if (startIndex < shareInfo.startIndex + shareInfo.length && startIndex < this.textInfo.characterCount)
            {
              TMP_CharacterInfo tmpCharacterInfo = this.textInfo.characterInfo[startIndex];
              if (tmpCharacterInfo.isVisible && tmpCharacterInfo.materialReferenceIndex == index1)
              {
                int vertexIndex = tmpCharacterInfo.vertexIndex;
                if (vertexIndex >= 0 && vertexIndex + 3 < colors32.Length)
                {
                  Color32 highlightColor = (Color32) shareInfo.highlightColor;
                  colors32[vertexIndex] = highlightColor;
                  colors32[vertexIndex + 1] = highlightColor;
                  colors32[vertexIndex + 2] = highlightColor;
                  colors32[vertexIndex + 3] = highlightColor;
                }
              }
              ++startIndex;
            }
            else
              goto label_16;
          }
label_16:;
        }
        tmpMeshInfo.mesh.colors32 = colors32;
      }
    }
    this.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    int intersectingCharacter = TMP_TextUtilities.FindIntersectingCharacter((TMP_Text) this, (Vector3) eventData.position, eventData.pressEventCamera, true);
    if (intersectingCharacter == -1)
      return;
    foreach (UIShareLinkTMPText.ShareLinkInfo shareInfo in this.m_ShareInfos)
    {
      if (intersectingCharacter >= shareInfo.startIndex && intersectingCharacter < shareInfo.startIndex + shareInfo.length)
      {
        switch (shareInfo.type)
        {
          case "item":
            this.onItemClick?.Invoke(shareInfo.id, shareInfo.modInfo);
            return;
          case "modbuild":
            this.onModBuildClick?.Invoke(shareInfo.modBuildInfo);
            return;
          case "frameExterior":
            this.onFrameExteriorClick?.Invoke(shareInfo.frameExteriorInfo);
            return;
          default:
            return;
        }
      }
    }
  }

  private void OnItemClickHandler(string itemId, UIShareLinkTMPText.ModInfo modInfo)
  {
    Action<string, UIShareLinkTMPText.ModInfo> onItemClickEvent = this.OnItemClickEvent;
    if (onItemClickEvent == null)
      return;
    onItemClickEvent(itemId, modInfo);
  }

  private void OnModBuildClickHandler(UIShareLinkTMPText.ModBuildInfo modBuildInfo)
  {
    Action<UIShareLinkTMPText.ModBuildInfo> modBuildClickEvent = this.OnModBuildClickEvent;
    if (modBuildClickEvent == null)
      return;
    modBuildClickEvent(modBuildInfo);
  }

  private void OnFrameExteriorClickHandler(
    UIShareLinkTMPText.FrameExteriorInfo frameExteriorInfo)
  {
    Action<UIShareLinkTMPText.FrameExteriorInfo> exteriorClickEvent = this.OnFrameExteriorClickEvent;
    if (exteriorClickEvent == null)
      return;
    exteriorClickEvent(frameExteriorInfo);
  }

  public void RefreshHighlight()
  {
    if (!this.m_UseVertexColors)
      return;
    this.m_NeedUpdateColors = true;
    this.StartCoroutine(this.ApplyVertexColorsDelayed());
  }

  public void SetUseVertexColors(bool useVertexColors)
  {
    this.m_UseVertexColors = useVertexColors;
    if (!useVertexColors)
      return;
    this.RefreshHighlight();
  }

  [Serializable]
  public class ItemClickEvent : UnityEvent<string, UIShareLinkTMPText.ModInfo>
  {
  }

  [Serializable]
  public class ModBuildClickEvent : UnityEvent<UIShareLinkTMPText.ModBuildInfo>
  {
  }

  [SerializeField]
  public class FrameExteriorClickEvent : UnityEvent<UIShareLinkTMPText.FrameExteriorInfo>
  {
  }

  [Serializable]
  public class ModInfo
  {
    public int id;
    public int LevelLv;
    public Dictionary<int, float> CurrentAttributes;
    public int Polarity;
    public int RivenType;
  }

  [Serializable]
  public class ModBuildInfo
  {
    public int id;
    public int linkID;
    public int Rank;
    public int LinkRank;
    public int PolarizationCount;
    public Dictionary<int, int> PolarityInfo;
    public Dictionary<int, UIShareLinkTMPText.ModInfo> Mods;
    public Dictionary<int, UIShareLinkTMPText.ModInfo> LinkMods;
    public string displayText;
  }

  [Serializable]
  public class FrameExteriorInfo
  {
    public int id;
    public int frameSuitID;
    public Dictionary<int, int> Accessory;
    public Dictionary<int, ShareAccessoryItem> ColorInfos;
    public Dictionary<int, Dictionary<int, ShareAccessoryItem>> AccessoryColorInfos;
    public string displayText;
  }

  [Serializable]
  public class AccessoryItem
  {
    public int slot;
    public int id;
    public string colorData;
  }

  private class ShareLinkInfo
  {
    public int startIndex;
    public int length;
    public string type;
    public string id;
    public string name;
    public UIShareLinkTMPText.ModInfo modInfo;
    public UIShareLinkTMPText.ModBuildInfo modBuildInfo;
    public UIShareLinkTMPText.FrameExteriorInfo frameExteriorInfo;
    public Dictionary<string, string> attributes;
    public Color highlightColor;
  }
}
