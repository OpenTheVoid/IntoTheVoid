// Decompiled with JetBrains decompiler
// Type: UIShareLinkTMPInputField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
public class UIShareLinkTMPInputField : TMP_InputField, IPointerClickHandler, IEventSystemHandler
{
  [SerializeField]
  private UIShareLinkTMPInputField.ItemClickEvent m_OnItemClick = new UIShareLinkTMPInputField.ItemClickEvent();
  [SerializeField]
  private UIShareLinkTMPInputField.ModBuildClickEvent m_OnModBuildClick = new UIShareLinkTMPInputField.ModBuildClickEvent();
  [SerializeField]
  private UIShareLinkTMPInputField.FrameExteriorClickEvent m_OnFrameExteriorClick = new UIShareLinkTMPInputField.FrameExteriorClickEvent();
  public Action<string, UIShareLinkTMPInputField.ModInfo> OnItemClickEvent;
  public Action<UIShareLinkTMPInputField.ModBuildInfo> OnModBuildClickEvent;
  public Action<UIShareLinkTMPInputField.FrameExteriorInfo> OnFrameExteriorClickEvent;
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
  [Header("转换设置")]
  [SerializeField]
  private bool m_AutoConvert = true;
  [SerializeField]
  private bool m_ShowRawOnEdit = true;
  [Header("非富文本模式设置")]
  [SerializeField]
  private bool m_UseVertexColors = true;
  private readonly List<UIShareLinkTMPInputField.ShareLinkInfo> m_ShareInfos = new List<UIShareLinkTMPInputField.ShareLinkInfo>();
  private static readonly Regex s_ItemRegex = new Regex("<S\\s+I=([^\\s>]+)(?:\\s+MI=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\})?\\s*>(.*?)<S>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private static readonly Regex s_ModBuildRegex = new Regex("<M\\s+I=([^\\s>]+)\\s+LI=([^\\s>]+)\\s+R=([^\\s>]+)\\s+LR=([^\\s>]+)\\s+PC=([^\\s>]+)\\s+PI=\\{([^\\}]*)\\}\\s+MO=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s+LM=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s*>(.*?)<M>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private static readonly Regex s_FeRegex = new Regex("<F\\s+I=([^\\s>]+)\\s+FI=([^\\s>]+)\\s+A=\\{((?:[^{}]|\\{(?:[^{}]|\\{[^\\}]*\\})*\\})*?)\\}\\s*>(.*?)<F>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
  private string m_DisplayText = "";
  private bool m_IsEditing;
  private bool m_NeedUpdateColors;
  private readonly Queue<string> TextQueue = new Queue<string>();
  [Header("动态更新设置")]
  [SerializeField]
  private bool m_EnableDynamicUpdate = true;
  private string m_LastText = "";
  private bool m_IsUpdatingPositions;
  private int _lastCaretPositionInternal;

  public UIShareLinkTMPInputField.ItemClickEvent onItemClick
  {
    get => this.m_OnItemClick;
    set => this.m_OnItemClick = value;
  }

  public UIShareLinkTMPInputField.ModBuildClickEvent onModBuildClick
  {
    get => this.m_OnModBuildClick;
    set => this.m_OnModBuildClick = value;
  }

  public UIShareLinkTMPInputField.FrameExteriorClickEvent onFrameExteriorClick
  {
    get => this.m_OnFrameExteriorClick;
    set => this.m_OnFrameExteriorClick = value;
  }

  public new string text
  {
    set
    {
      this._lastCaretPositionInternal = this.caretPosition;
      this.TextQueue.Enqueue(value);
      UniRx.Async.UniTaskExtensions.Forget(this.UpdateDisplay());
    }
  }

  protected override void Awake()
  {
    base.Awake();
    if ((UnityEngine.Object) this.textComponent != (UnityEngine.Object) null)
      this.textComponent.richText = false;
    this.onValueChanged.AddListener(new UnityAction<string>(this.OnTextChanged));
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.onValueChanged.RemoveListener(new UnityAction<string>(this.OnTextChanged));
  }

  private void OnTextChanged(string newText)
  {
    if (!this.m_EnableDynamicUpdate || this.m_IsUpdatingPositions || this.m_IsEditing || !(newText != this.m_LastText))
      return;
    this.UpdateShareInfoPositions(newText);
    this.m_LastText = newText;
    if (!this.m_UseVertexColors)
      return;
    this.m_NeedUpdateColors = true;
  }

  private void UpdateShareInfoPositions(string currentText)
  {
    if (this.m_ShareInfos.Count == 0)
      return;
    this.m_IsUpdatingPositions = true;
    try
    {
      List<UIShareLinkTMPInputField.ShareLinkInfo> collection = new List<UIShareLinkTMPInputField.ShareLinkInfo>();
      foreach (UIShareLinkTMPInputField.ShareLinkInfo shareInfo in this.m_ShareInfos)
      {
        UIShareLinkTMPInputField.ShareLinkInfo updatedPosition = this.FindUpdatedPosition(shareInfo, currentText);
        if (updatedPosition != null)
          collection.Add(updatedPosition);
      }
      this.m_ShareInfos.Clear();
      this.m_ShareInfos.AddRange((IEnumerable<UIShareLinkTMPInputField.ShareLinkInfo>) collection);
    }
    finally
    {
      this.m_IsUpdatingPositions = false;
    }
  }

  private UIShareLinkTMPInputField.ShareLinkInfo FindUpdatedPosition(
    UIShareLinkTMPInputField.ShareLinkInfo originalInfo,
    string currentText)
  {
    string displayText = originalInfo.displayText;
    int num1 = Math.Max(0, originalInfo.startIndex - 50);
    int num2 = Math.Min(currentText.Length, originalInfo.startIndex + originalInfo.length + 50);
    for (int startIndex = num1; startIndex <= num2 - displayText.Length; ++startIndex)
    {
      if (startIndex + displayText.Length <= currentText.Length && currentText.Substring(startIndex, displayText.Length) == displayText)
        return new UIShareLinkTMPInputField.ShareLinkInfo()
        {
          startIndex = startIndex,
          length = displayText.Length,
          type = originalInfo.type,
          id = originalInfo.id,
          name = originalInfo.name,
          modInfo = originalInfo.modInfo,
          attributes = originalInfo.attributes,
          originalTag = originalInfo.originalTag,
          highlightColor = originalInfo.highlightColor,
          displayText = originalInfo.displayText,
          originalStartIndex = originalInfo.originalStartIndex,
          originalLength = originalInfo.originalLength,
          originalContent = originalInfo.originalContent
        };
    }
    int num3 = currentText.IndexOf(displayText, StringComparison.Ordinal);
    if (num3 < 0)
      return (UIShareLinkTMPInputField.ShareLinkInfo) null;
    return new UIShareLinkTMPInputField.ShareLinkInfo()
    {
      startIndex = num3,
      length = displayText.Length,
      type = originalInfo.type,
      id = originalInfo.id,
      name = originalInfo.name,
      modInfo = originalInfo.modInfo,
      attributes = originalInfo.attributes,
      originalTag = originalInfo.originalTag,
      highlightColor = originalInfo.highlightColor,
      displayText = originalInfo.displayText,
      originalStartIndex = originalInfo.originalStartIndex,
      originalLength = originalInfo.originalLength,
      originalContent = originalInfo.originalContent
    };
  }

  private void SmartUpdatePositions(string currentText)
  {
    if (this.m_ShareInfos.Count == 0)
      return;
    UIShareLinkTMPInputField.TextDifference textDifference = this.CalculateTextDifference(this.m_LastText, currentText);
    foreach (UIShareLinkTMPInputField.ShareLinkInfo shareInfo in this.m_ShareInfos)
      this.UpdateInfoPosition(shareInfo, textDifference);
  }

  private UIShareLinkTMPInputField.TextDifference CalculateTextDifference(
    string oldText,
    string newText)
  {
    int num1 = Math.Min(oldText.Length, newText.Length);
    int num2 = 0;
    for (int index = 0; index < num1; ++index)
    {
      if ((int) oldText[index] != (int) newText[index])
      {
        num2 = index;
        break;
      }
    }
    if (num2 == 0 && num1 > 0)
      num2 = num1;
    return new UIShareLinkTMPInputField.TextDifference()
    {
      changePosition = num2,
      lengthDelta = newText.Length - oldText.Length
    };
  }

  private void UpdateInfoPosition(
    UIShareLinkTMPInputField.ShareLinkInfo info,
    UIShareLinkTMPInputField.TextDifference diff)
  {
    if (diff.changePosition <= info.startIndex)
    {
      info.startIndex = Math.Max(0, info.startIndex + diff.lengthDelta);
    }
    else
    {
      int changePosition = diff.changePosition;
      int num = info.startIndex + info.length;
    }
  }

  public void RefreshLinkPositions()
  {
    if (!this.m_EnableDynamicUpdate)
      return;
    this.UpdateShareInfoPositions(this.text);
    if (!this.m_UseVertexColors)
      return;
    this.m_NeedUpdateColors = true;
  }

  private bool ShouldMoveCaretToEnd(string textToCheck)
  {
    if (string.IsNullOrEmpty(textToCheck))
      return false;
    int length = textToCheck.Length;
    while (length > 0 && char.IsWhiteSpace(textToCheck[length - 1]))
      --length;
    return length > 0 && (this.EndsWithMatch(textToCheck, UIShareLinkTMPInputField.s_ItemRegex, length) || this.EndsWithMatch(textToCheck, UIShareLinkTMPInputField.s_ModBuildRegex, length) || this.EndsWithMatch(textToCheck, UIShareLinkTMPInputField.s_FeRegex, length));
  }

  private bool EndsWithMatch(string text, Regex regex, int end)
  {
    MatchCollection matchCollection1 = regex.Matches(text);
    if (matchCollection1.Count == 0)
      return false;
    MatchCollection matchCollection2 = matchCollection1;
    Match match = matchCollection2[matchCollection2.Count - 1];
    return match.Index + match.Length == end;
  }

  public void SetDynamicUpdateEnabled(bool enabled) => this.m_EnableDynamicUpdate = enabled;

  public void DebugPrintLinkInfos()
  {
    Debug.Log((object) $"当前链接数量: {this.m_ShareInfos.Count}");
    for (int index = 0; index < this.m_ShareInfos.Count; ++index)
    {
      UIShareLinkTMPInputField.ShareLinkInfo shareInfo = this.m_ShareInfos[index];
      Debug.Log((object) $"链接 {index}: 类型={shareInfo.type}, 位置={shareInfo.startIndex}, 长度={shareInfo.length}, 显示文本='{shareInfo.displayText}'");
    }
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.onItemClick.AddListener(new UnityAction<string, UIShareLinkTMPInputField.ModInfo>(this.OnItemClickHandler));
    this.onModBuildClick.AddListener(new UnityAction<UIShareLinkTMPInputField.ModBuildInfo>(this.OnModBuildClickHandler));
    this.onFrameExteriorClick.AddListener(new UnityAction<UIShareLinkTMPInputField.FrameExteriorInfo>(this.OnFrameExteriorClickHandler));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.onItemClick.RemoveListener(new UnityAction<string, UIShareLinkTMPInputField.ModInfo>(this.OnItemClickHandler));
    this.onModBuildClick.RemoveListener(new UnityAction<UIShareLinkTMPInputField.ModBuildInfo>(this.OnModBuildClickHandler));
    this.onFrameExteriorClick.RemoveListener(new UnityAction<UIShareLinkTMPInputField.FrameExteriorInfo>(this.OnFrameExteriorClickHandler));
  }

  private async UniTask UpdateDisplay()
  {
    UIShareLinkTMPInputField linkTmpInputField = this;
    if (linkTmpInputField.m_IsEditing || linkTmpInputField.TextQueue.Count == 0)
      return;
    linkTmpInputField.m_IsEditing = true;
    try
    {
      string currentText = string.Empty;
      while (linkTmpInputField.TextQueue.Count > 0)
      {
        string str = linkTmpInputField.TextQueue.Dequeue();
        if (linkTmpInputField.TextQueue.Count <= 0)
        {
          currentText = str;
          break;
        }
      }
      int num1 = await UniTask.DelayFrame(0);
      if ((UnityEngine.Object) linkTmpInputField == (UnityEngine.Object) null)
        return;
      if (currentText != null)
      {
        if (currentText != linkTmpInputField.m_DisplayText)
        {
          try
          {
            linkTmpInputField.UpdateShareInfoPositions(currentText);
            string currentText1 = LinkCompressor.DecompressAllLinks(currentText);
            string text = linkTmpInputField.RestoreOriginalTags(currentText1);
            string linksToCleanText = linkTmpInputField.ParseShareLinksToCleanText(text);
            linkTmpInputField.m_DisplayText = linksToCleanText;
            linkTmpInputField.SetTextWithoutNotify(linkTmpInputField.m_DisplayText);
            linkTmpInputField.m_NeedUpdateColors = true;
            int num2 = Mathf.Clamp(linkTmpInputField._lastCaretPositionInternal, 0, linkTmpInputField.m_DisplayText.Length);
            linkTmpInputField.caretPosition = num2;
            linkTmpInputField.selectionAnchorPosition = num2;
            linkTmpInputField.selectionFocusPosition = num2;
            if (linkTmpInputField.m_UseVertexColors)
              linkTmpInputField.m_NeedUpdateColors = true;
          }
          catch (Exception ex)
          {
            LogManager.LogError($"UIShareLinkTMPInputField UpdateDisplay Error: {ex.Message} \n {ex.StackTrace}");
          }
        }
      }
      currentText = (string) null;
    }
    finally
    {
      linkTmpInputField.m_IsEditing = false;
      if (linkTmpInputField.TextQueue.Count > 0)
        UniRx.Async.UniTaskExtensions.Forget(linkTmpInputField.UpdateDisplay());
    }
  }

  private string ParseShareLinksToCleanText(string text)
  {
    this.m_ShareInfos.Clear();
    StringBuilder stringBuilder = new StringBuilder();
    int startIndex = 0;
    int num1 = 0;
    List<(Match, string)> valueTupleList = new List<(Match, string)>();
    foreach (Match match in UIShareLinkTMPInputField.s_ItemRegex.Matches(text))
      valueTupleList.Add((match, "item"));
    foreach (Match match in UIShareLinkTMPInputField.s_ModBuildRegex.Matches(text))
      valueTupleList.Add((match, "modbuild"));
    foreach (Match match in UIShareLinkTMPInputField.s_FeRegex.Matches(text))
      valueTupleList.Add((match, "frameExterior"));
    valueTupleList.Sort((Comparison<(Match, string)>) (((Match match, string) a, (Match match, string) b) => a.match.Index.CompareTo(b.match.Index)));
    foreach ((Match match, string str1) in valueTupleList)
    {
      string str2 = text.Substring(startIndex, match.Index - startIndex);
      stringBuilder.Append(str2);
      int num2 = num1 + str2.Length;
      string s = match.Groups[1].Value;
      GroupCollection groups = match.Groups;
      string displayText = groups[groups.Count - 1].Value;
      string str3 = match.Value;
      Dictionary<string, string> dictionary = new Dictionary<string, string>();
      Color color = this.m_CommonColor;
      string str4 = "";
      UIShareLinkTMPInputField.ModInfo modInfo = (UIShareLinkTMPInputField.ModInfo) null;
      UIShareLinkTMPInputField.ModBuildInfo modBuildInfo = (UIShareLinkTMPInputField.ModBuildInfo) null;
      UIShareLinkTMPInputField.FrameExteriorInfo frameExteriorInfo = (UIShareLinkTMPInputField.FrameExteriorInfo) null;
      int result;
      if (str1 == "item" && int.TryParse(s, out result))
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(result);
        if (itemSht == null)
          return string.Empty;
        string modInfoStr = match.Groups[2].Value;
        if (!string.IsNullOrEmpty(modInfoStr))
        {
          modInfo = this.ParseModInfo(modInfoStr);
          displayText = $"[{GameEntry.Lua.GetRivenModName(modInfo.id, modInfo.RivenType, modInfo.CurrentAttributes)}]";
        }
        else
          displayText = $"[{itemSht.ShowName}]";
        str4 = displayText;
        color = this.m_ItemColor;
      }
      else if (str1 == "modbuild" && int.TryParse(s, out result))
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(result);
        if (itemSht == null)
          return string.Empty;
        displayText = ShareTextGenerator.GetModBuildInfoText(itemSht.ShowName);
        str4 = displayText;
        color = this.m_ModBuildColor;
        modBuildInfo = this.ParseModBuildInfo(match, displayText);
      }
      else if (str1 == "frameExterior" && int.TryParse(s, out result))
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(result);
        if (itemSht == null)
          return string.Empty;
        displayText = ShareTextGenerator.GetFrameExteriorInfoText(itemSht.ShowName);
        str4 = displayText;
        color = this.m_FrameExteriorColor;
        frameExteriorInfo = this.ParseFrameExteriorInfo(match, displayText);
      }
      this.m_ShareInfos.Add(new UIShareLinkTMPInputField.ShareLinkInfo()
      {
        startIndex = num2,
        length = displayText.Length,
        originalStartIndex = match.Index,
        originalLength = match.Length,
        originalContent = str3,
        type = str1,
        id = s,
        name = str4,
        modInfo = modInfo,
        modBuildInfo = modBuildInfo,
        frameExteriorInfo = frameExteriorInfo,
        attributes = dictionary,
        originalTag = str3,
        highlightColor = color,
        displayText = displayText
      });
      stringBuilder.Append(displayText);
      num1 = num2 + displayText.Length;
      startIndex = match.Index + match.Length;
    }
    stringBuilder.Append(text.Substring(startIndex));
    return stringBuilder.ToString();
  }

  private UIShareLinkTMPInputField.ModBuildInfo ParseModBuildInfo(Match match, string displayText)
  {
    try
    {
      UIShareLinkTMPInputField.ModBuildInfo modBuildInfo = new UIShareLinkTMPInputField.ModBuildInfo();
      modBuildInfo.id = int.Parse(match.Groups[1].Value);
      modBuildInfo.linkID = int.Parse(match.Groups[2].Value);
      modBuildInfo.Rank = int.Parse(match.Groups[3].Value);
      modBuildInfo.LinkRank = int.Parse(match.Groups[4].Value);
      modBuildInfo.PolarizationCount = int.Parse(match.Groups[5].Value);
      modBuildInfo.displayText = displayText;
      modBuildInfo.PolarityInfo = this.ParsePolarityInfoDictionary(match.Groups[6].Value);
      string modsStr = match.Groups[7].Value;
      modBuildInfo.Mods = this.ParseModsDictionary(modsStr);
      string str = match.Groups[8].Value;
      modBuildInfo.Mods = this.ParseModsDictionary(modsStr);
      return modBuildInfo;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析ModBuildInfo失败: " + ex.Message));
      return new UIShareLinkTMPInputField.ModBuildInfo()
      {
        displayText = displayText,
        PolarityInfo = new Dictionary<int, int>(),
        Mods = new Dictionary<int, UIShareLinkTMPInputField.ModInfo>(),
        LinkMods = new Dictionary<int, UIShareLinkTMPInputField.ModInfo>()
      };
    }
  }

  private Dictionary<int, UIShareLinkTMPInputField.ModInfo> ParseModsDictionary(string modsStr)
  {
    Dictionary<int, UIShareLinkTMPInputField.ModInfo> modsDictionary = new Dictionary<int, UIShareLinkTMPInputField.ModInfo>();
    if (string.IsNullOrEmpty(modsStr))
      return modsDictionary;
    modsStr = modsStr.TrimEnd(',', ' ');
    foreach (Match match in Regex.Matches(modsStr, "(\\d+):\\{((?:[^{}]|\\{[^{}]*\\})*?)\\}"))
    {
      try
      {
        int key = int.Parse(match.Groups[1].Value);
        UIShareLinkTMPInputField.ModInfo singleMod = this.ParseSingleMod(match.Groups[2].Value);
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

  private UIShareLinkTMPInputField.ModInfo ParseModInfo(string modInfoStr)
  {
    UIShareLinkTMPInputField.ModInfo modInfo = new UIShareLinkTMPInputField.ModInfo();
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

  private UIShareLinkTMPInputField.ModInfo ParseSingleMod(string modStr)
  {
    UIShareLinkTMPInputField.ModInfo singleMod = new UIShareLinkTMPInputField.ModInfo();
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

  private UIShareLinkTMPInputField.FrameExteriorInfo ParseFrameExteriorInfo(
    Match match,
    string displayText)
  {
    try
    {
      UIShareLinkTMPInputField.FrameExteriorInfo frameExteriorInfo = new UIShareLinkTMPInputField.FrameExteriorInfo()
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
      return new UIShareLinkTMPInputField.FrameExteriorInfo()
      {
        displayText = displayText,
        Accessory = new Dictionary<int, int>()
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
    List<string> stringList1 = UIShareLinkTMPInputField.SplitTopLevel(accessoryStr, ',');
    bool acDictionary = false;
    foreach (string str1 in stringList1)
    {
      string input1 = str1.Trim();
      if (input1.Length != 0)
      {
        List<string> stringList2 = UIShareLinkTMPInputField.SplitTopLevel(input1, ':');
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
              List<string> stringList3 = UIShareLinkTMPInputField.SplitTopLevel(input2, ',');
              Dictionary<int, ShareAccessoryItem> dictionary = new Dictionary<int, ShareAccessoryItem>();
              foreach (string str2 in stringList3)
              {
                string input3 = str2.Trim();
                if (input3.Length != 0)
                {
                  List<string> stringList4 = UIShareLinkTMPInputField.SplitTopLevel(input3, ':');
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

  private Dictionary<int, UIShareLinkTMPInputField.AccessoryItem> ParseAcDictionary(string acStr)
  {
    Dictionary<int, UIShareLinkTMPInputField.AccessoryItem> acDictionary = new Dictionary<int, UIShareLinkTMPInputField.AccessoryItem>();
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
          UIShareLinkTMPInputField.AccessoryItem accessoryItem = new UIShareLinkTMPInputField.AccessoryItem()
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

  protected override void LateUpdate()
  {
    base.LateUpdate();
    bool flag = this.m_NeedUpdateColors;
    if (!flag && this.m_UseVertexColors && this.m_ShareInfos.Count > 0 && (UnityEngine.Object) this.textComponent != (UnityEngine.Object) null)
      flag = this.CheckIfColorsAreReset();
    if (!flag || !this.m_UseVertexColors)
      return;
    this.ApplyVertexColors();
    this.m_NeedUpdateColors = false;
  }

  private bool CheckIfColorsAreReset()
  {
    if (this.textComponent.textInfo == null || this.textComponent.textInfo.characterCount == 0)
      return false;
    foreach (UIShareLinkTMPInputField.ShareLinkInfo shareInfo in this.m_ShareInfos)
    {
      if (shareInfo.length != 0)
      {
        int startIndex = shareInfo.startIndex;
        if (startIndex < this.textComponent.textInfo.characterCount)
        {
          TMP_CharacterInfo tmpCharacterInfo = this.textComponent.textInfo.characterInfo[startIndex];
          if (tmpCharacterInfo.isVisible)
          {
            int materialReferenceIndex = tmpCharacterInfo.materialReferenceIndex;
            if (materialReferenceIndex < this.textComponent.textInfo.meshInfo.Length)
            {
              Color32[] colors32 = this.textComponent.textInfo.meshInfo[materialReferenceIndex].colors32;
              int vertexIndex = tmpCharacterInfo.vertexIndex;
              if (colors32 != null && vertexIndex + 3 < colors32.Length)
                return !this.IsColorEqual(colors32[vertexIndex], (Color32) shareInfo.highlightColor);
            }
          }
        }
      }
    }
    return false;
  }

  private bool IsColorEqual(Color32 a, Color32 b)
  {
    return (int) a.r == (int) b.r && (int) a.g == (int) b.g && (int) a.b == (int) b.b && (int) a.a == (int) b.a;
  }

  private void ApplyVertexColors()
  {
    if (!(bool) (UnityEngine.Object) this.textComponent || this.m_ShareInfos.Count == 0)
      return;
    if (this.textComponent.textInfo == null || this.textComponent.textInfo.characterCount == 0)
      this.textComponent.ForceMeshUpdate();
    TMP_TextInfo textInfo = this.textComponent.textInfo;
    if (textInfo == null || textInfo.characterCount == 0)
      return;
    for (int index1 = 0; index1 < textInfo.materialCount; ++index1)
    {
      TMP_MeshInfo tmpMeshInfo = textInfo.meshInfo[index1];
      if (!((UnityEngine.Object) tmpMeshInfo.mesh == (UnityEngine.Object) null))
      {
        Color32[] color32Array = tmpMeshInfo.colors32;
        if (color32Array == null || color32Array.Length == 0)
        {
          if (tmpMeshInfo.mesh.vertexCount > 0)
            color32Array = new Color32[tmpMeshInfo.mesh.vertexCount];
          else
            continue;
        }
        for (int index2 = 0; index2 < color32Array.Length; ++index2)
          color32Array[index2] = (Color32) this.m_DefaultColor;
        foreach (UIShareLinkTMPInputField.ShareLinkInfo shareInfo in this.m_ShareInfos)
        {
          int num = Mathf.Min(shareInfo.startIndex + shareInfo.length, textInfo.characterCount);
          for (int startIndex = shareInfo.startIndex; startIndex < num; ++startIndex)
          {
            TMP_CharacterInfo tmpCharacterInfo = textInfo.characterInfo[startIndex];
            if (tmpCharacterInfo.isVisible && tmpCharacterInfo.materialReferenceIndex == index1)
            {
              int vertexIndex = tmpCharacterInfo.vertexIndex;
              if (vertexIndex >= 0 && vertexIndex + 3 < color32Array.Length)
              {
                Color32 highlightColor = (Color32) shareInfo.highlightColor;
                color32Array[vertexIndex] = highlightColor;
                color32Array[vertexIndex + 1] = highlightColor;
                color32Array[vertexIndex + 2] = highlightColor;
                color32Array[vertexIndex + 3] = highlightColor;
              }
            }
          }
        }
        tmpMeshInfo.mesh.colors32 = color32Array;
      }
    }
    this.textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
  }

  public override void OnPointerClick(PointerEventData eventData)
  {
    if (this.m_IsEditing)
      return;
    int intersectingCharacter = TMP_TextUtilities.FindIntersectingCharacter(this.textComponent, (Vector3) eventData.position, eventData.pressEventCamera, true);
    if (intersectingCharacter == -1)
      return;
    foreach (UIShareLinkTMPInputField.ShareLinkInfo shareInfo in this.m_ShareInfos)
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

  private void OnItemClickHandler(string itemId, UIShareLinkTMPInputField.ModInfo modInfo)
  {
    Action<string, UIShareLinkTMPInputField.ModInfo> onItemClickEvent = this.OnItemClickEvent;
    if (onItemClickEvent == null)
      return;
    onItemClickEvent(itemId, modInfo);
  }

  private void OnModBuildClickHandler(UIShareLinkTMPInputField.ModBuildInfo modBuildInfo)
  {
    Action<UIShareLinkTMPInputField.ModBuildInfo> modBuildClickEvent = this.OnModBuildClickEvent;
    if (modBuildClickEvent == null)
      return;
    modBuildClickEvent(modBuildInfo);
  }

  private void OnFrameExteriorClickHandler(
    UIShareLinkTMPInputField.FrameExteriorInfo frameExteriorInfo)
  {
    Action<UIShareLinkTMPInputField.FrameExteriorInfo> exteriorClickEvent = this.OnFrameExteriorClickEvent;
    if (exteriorClickEvent == null)
      return;
    exteriorClickEvent(frameExteriorInfo);
  }

  public string RestoreOriginalTags(string currentText = null)
  {
    if (string.IsNullOrEmpty(currentText) || this.m_ShareInfos.Count == 0)
      return currentText;
    StringBuilder stringBuilder = new StringBuilder();
    int startIndex = 0;
    List<UIShareLinkTMPInputField.ShareLinkInfo> shareLinkInfoList = new List<UIShareLinkTMPInputField.ShareLinkInfo>((IEnumerable<UIShareLinkTMPInputField.ShareLinkInfo>) this.m_ShareInfos);
    shareLinkInfoList.Sort((Comparison<UIShareLinkTMPInputField.ShareLinkInfo>) ((a, b) => a.startIndex.CompareTo(b.startIndex)));
    foreach (UIShareLinkTMPInputField.ShareLinkInfo info in shareLinkInfoList)
    {
      if (info.startIndex > startIndex)
      {
        int length = info.startIndex - startIndex;
        if (startIndex + length <= currentText.Length)
          stringBuilder.Append(currentText.Substring(startIndex, length));
      }
      if (info.startIndex + info.length <= currentText.Length)
      {
        string newDisplayText = currentText.Substring(info.startIndex, info.length);
        if (newDisplayText == info.displayText)
        {
          stringBuilder.Append(info.originalContent);
        }
        else
        {
          string str = this.RebuildTag(info, newDisplayText);
          stringBuilder.Append(str);
        }
      }
      else
        stringBuilder.Append(info.originalContent);
      startIndex = info.startIndex + info.length;
    }
    if (startIndex < currentText.Length)
      stringBuilder.Append(currentText.Substring(startIndex));
    return stringBuilder.ToString();
  }

  private string RebuildTag(UIShareLinkTMPInputField.ShareLinkInfo info, string newDisplayText)
  {
    if (info.type == "item")
    {
      if (info.originalContent.Contains("MI="))
      {
        Match match = Regex.Match(info.originalContent, "MI=\\{([^\\}]*)\\}");
        if (match.Success)
          return $"<S I={info.id} MI={{{match.Groups[1].Value}}}><S>";
      }
      return $"<S I={info.id}><S>";
    }
    if (info.type == "modbuild" && info.modBuildInfo != null)
    {
      UIShareLinkTMPInputField.ModBuildInfo modBuildInfo = info.modBuildInfo;
      string str1 = string.Join(",", modBuildInfo.PolarityInfo.Select<KeyValuePair<int, int>, string>((Func<KeyValuePair<int, int>, string>) (kvp => $"{kvp.Key}:{kvp.Value}")));
      string str2 = "";
      if (modBuildInfo.Mods != null)
        str2 = string.Join(",", modBuildInfo.Mods.Select<KeyValuePair<int, UIShareLinkTMPInputField.ModInfo>, string>((Func<KeyValuePair<int, UIShareLinkTMPInputField.ModInfo>, string>) (kvp =>
        {
          UIShareLinkTMPInputField.ModInfo modInfo = kvp.Value;
          string str3 = string.Join(",", modInfo.CurrentAttributes.Select<KeyValuePair<int, float>, string>((Func<KeyValuePair<int, float>, string>) (attr => $"{attr.Key}:{attr.Value}")));
          return $"{kvp.Key}:{{I:{modInfo.id},L:{modInfo.LevelLv},A:{{{str3}}},P:{modInfo.Polarity},R:{modInfo.RivenType}}}";
        })));
      string str4 = "";
      if (modBuildInfo.LinkMods != null)
        str4 = string.Join(",", modBuildInfo.LinkMods.Select<KeyValuePair<int, UIShareLinkTMPInputField.ModInfo>, string>((Func<KeyValuePair<int, UIShareLinkTMPInputField.ModInfo>, string>) (kvp =>
        {
          UIShareLinkTMPInputField.ModInfo modInfo = kvp.Value;
          string str5 = string.Join(",", modInfo.CurrentAttributes.Select<KeyValuePair<int, float>, string>((Func<KeyValuePair<int, float>, string>) (attr => $"{attr.Key}:{attr.Value}")));
          return $"{kvp.Key}:{{I:{modInfo.id},L:{modInfo.LevelLv},A:{{{str5}}},P:{modInfo.Polarity},R:{modInfo.RivenType}}}";
        })));
      return $"<M I={modBuildInfo.id} LI={modBuildInfo.linkID} R={modBuildInfo.Rank} LR={modBuildInfo.LinkRank} PC={modBuildInfo.PolarizationCount} PI={{{str1}}} MO={{{str2}}} LM={{{str4}}}><M>";
    }
    if (!(info.type == "frameExterior") || info.frameExteriorInfo == null)
      return newDisplayText;
    UIShareLinkTMPInputField.FrameExteriorInfo frameExteriorInfo = info.frameExteriorInfo;
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append("A={");
    for (int key = 1; key <= 8; ++key)
    {
      int num1 = 0;
      int num2;
      if (frameExteriorInfo.Accessory != null && frameExteriorInfo.Accessory.TryGetValue(key, out num2))
        num1 = num2;
      stringBuilder.Append($"{key}:{num1}");
      ShareAccessoryItem shareAccessoryItem;
      if (frameExteriorInfo.ColorInfos != null && frameExteriorInfo.ColorInfos.TryGetValue(key, out shareAccessoryItem))
      {
        if (shareAccessoryItem.GreatColor > 0)
          stringBuilder.Append($":{shareAccessoryItem.GreatColor},");
        else if (!string.IsNullOrEmpty(shareAccessoryItem.CurrentColor))
          stringBuilder.Append($":{shareAccessoryItem.CurrentColor},");
        else
          stringBuilder.Append(",");
      }
      else
        stringBuilder.Append(",");
    }
    if (frameExteriorInfo.Accessory != null)
    {
      foreach (KeyValuePair<int, int> keyValuePair1 in (IEnumerable<KeyValuePair<int, int>>) frameExteriorInfo.Accessory.OrderBy<KeyValuePair<int, int>, int>((Func<KeyValuePair<int, int>, int>) (k => k.Key)))
      {
        int key1 = keyValuePair1.Key;
        if (key1 > 8)
        {
          int key2 = keyValuePair1.Value;
          stringBuilder.Append($"{key1}:{key2}");
          Dictionary<int, ShareAccessoryItem> dictionary;
          if (frameExteriorInfo.AccessoryColorInfos != null && frameExteriorInfo.AccessoryColorInfos.TryGetValue(key2, out dictionary) && dictionary != null && dictionary.Count > 0)
          {
            stringBuilder.Append(":{");
            foreach (KeyValuePair<int, ShareAccessoryItem> keyValuePair2 in dictionary)
            {
              stringBuilder.Append($"{keyValuePair2.Key}:");
              if (keyValuePair2.Value.GreatColor > 0)
                stringBuilder.Append($"{keyValuePair2.Value.GreatColor},");
              else
                stringBuilder.Append(keyValuePair2.Value.CurrentColor + ",");
            }
            stringBuilder.Append("},");
          }
          else
            stringBuilder.Append(",");
        }
      }
    }
    stringBuilder.Append("}");
    string str = stringBuilder.ToString();
    return $"<F I={frameExteriorInfo.id} FI={frameExteriorInfo.frameSuitID} {str}><F>";
  }

  public string GetRawText() => this.CompressMatchedTags(this.RestoreOriginalTags(this.text));

  private string CompressMatchedTags(string text)
  {
    if (string.IsNullOrEmpty(text))
      return text;
    StringBuilder stringBuilder = new StringBuilder();
    int startIndex = 0;
    List<(Match, string)> valueTupleList = new List<(Match, string)>();
    foreach (Match match in UIShareLinkTMPInputField.s_ItemRegex.Matches(text))
      valueTupleList.Add((match, "item"));
    foreach (Match match in UIShareLinkTMPInputField.s_ModBuildRegex.Matches(text))
      valueTupleList.Add((match, "modbuild"));
    foreach (Match match in UIShareLinkTMPInputField.s_FeRegex.Matches(text))
      valueTupleList.Add((match, "frameExterior"));
    valueTupleList.Sort((Comparison<(Match, string)>) (((Match match, string) a, (Match match, string) b) => a.match.Index.CompareTo(b.match.Index)));
    foreach ((Match match, string _) in valueTupleList)
    {
      stringBuilder.Append(text.Substring(startIndex, match.Index - startIndex));
      string str = LinkCompressor.CompressLink(match.Value);
      stringBuilder.Append(str);
      startIndex = match.Index + match.Length;
    }
    stringBuilder.Append(text.Substring(startIndex));
    return stringBuilder.ToString();
  }

  [Serializable]
  public class ItemClickEvent : UnityEvent<string, UIShareLinkTMPInputField.ModInfo>
  {
  }

  [Serializable]
  public class ModBuildClickEvent : UnityEvent<UIShareLinkTMPInputField.ModBuildInfo>
  {
  }

  [Serializable]
  public class FrameExteriorClickEvent : UnityEvent<UIShareLinkTMPInputField.FrameExteriorInfo>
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
    public Dictionary<int, UIShareLinkTMPInputField.ModInfo> Mods;
    public Dictionary<int, UIShareLinkTMPInputField.ModInfo> LinkMods;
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
    public UIShareLinkTMPInputField.ModInfo modInfo;
    public UIShareLinkTMPInputField.ModBuildInfo modBuildInfo;
    public UIShareLinkTMPInputField.FrameExteriorInfo frameExteriorInfo;
    public Dictionary<string, string> attributes;
    public string originalTag;
    public Color highlightColor;
    public int originalStartIndex;
    public int originalLength;
    public string originalContent;
    public string displayText;
  }

  private struct TextDifference
  {
    public int changePosition;
    public int lengthDelta;
  }
}
