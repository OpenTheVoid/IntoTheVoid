// Decompiled with JetBrains decompiler
// Type: UIHyperlinkTMPText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
public class UIHyperlinkTMPText : TextMeshProUGUI, IPointerClickHandler, IEventSystemHandler
{
  [SerializeField]
  private UIHyperlinkTMPText.HrefClickEvent m_OnHrefClick = new UIHyperlinkTMPText.HrefClickEvent();
  [SerializeField]
  private Color m_HrefColor = Color.white;
  private readonly List<UIHyperlinkTMPText.HyperlinkInfo> m_HrefInfos = new List<UIHyperlinkTMPText.HyperlinkInfo>();
  private static readonly Regex s_HrefRegex = new Regex("<a\\s+href=(?:\"(?<href>[^\"]+)\"|(?<href>[^\\s>]+))(?:\\s+color=(?:\"(?<color>#[0-9A-Fa-f]{6,8})\"|(?<color>#[0-9A-Fa-f]{6,8})))?\\s*>(?<content>.*?)</a>", RegexOptions.Singleline);
  private static readonly Regex s_TagStripRegex = new Regex("<.*?>", RegexOptions.Singleline);
  private string m_OriginalText;
  private string m_OutputText;

  public UIHyperlinkTMPText.HrefClickEvent onHrefClick
  {
    get => this.m_OnHrefClick;
    set => this.m_OnHrefClick = value;
  }

  public Color hrefColor
  {
    get => this.m_HrefColor;
    set
    {
      this.m_HrefColor = value;
      this.SetVerticesDirty();
    }
  }

  public new string text
  {
    get => this.m_OriginalText;
    set
    {
      this.m_OriginalText = value;
      this.m_OutputText = this.ParseHyperlinks(value);
      base.text = this.m_OutputText;
    }
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.onHrefClick.AddListener(new UnityAction<string>(this.OnHyperlinkTextInfo));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.onHrefClick.RemoveListener(new UnityAction<string>(this.OnHyperlinkTextInfo));
  }

  private string StripTags(string s)
  {
    return string.IsNullOrEmpty(s) ? s : UIHyperlinkTMPText.s_TagStripRegex.Replace(s, "");
  }

  private string ParseHyperlinks(string text)
  {
    this.m_HrefInfos.Clear();
    StringBuilder stringBuilder = new StringBuilder();
    int startIndex = 0;
    int num1 = 0;
    foreach (Match match in UIHyperlinkTMPText.s_HrefRegex.Matches(text))
    {
      string s1 = text.Substring(startIndex, match.Index - startIndex);
      stringBuilder.Append(s1);
      string str1 = this.StripTags(s1);
      int num2 = num1 + str1.Length;
      string str2 = match.Groups["href"].Value;
      string str3 = match.Groups["color"].Success ? match.Groups["color"].Value : (string) null;
      string s2 = match.Groups["content"].Value ?? "";
      int length = this.StripTags(s2).Length;
      int num3 = num2;
      this.m_HrefInfos.Add(new UIHyperlinkTMPText.HyperlinkInfo()
      {
        startIndex = num3,
        length = length,
        name = str2
      });
      if (!string.IsNullOrEmpty(str3))
        stringBuilder.Append($"<color={str3}>{s2}</color>");
      else
        stringBuilder.Append(s2);
      num1 = num2 + length;
      startIndex = match.Index + match.Length;
    }
    string str = text.Substring(startIndex);
    stringBuilder.Append(str);
    return stringBuilder.ToString();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    int nearestCharacter = TMP_TextUtilities.FindNearestCharacter((TMP_Text) this, (Vector3) eventData.position, eventData.pressEventCamera, true);
    if (nearestCharacter == -1)
      return;
    foreach (UIHyperlinkTMPText.HyperlinkInfo hrefInfo in this.m_HrefInfos)
    {
      if (nearestCharacter >= hrefInfo.startIndex && nearestCharacter < hrefInfo.startIndex + hrefInfo.length)
      {
        this.onHrefClick?.Invoke(hrefInfo.name);
        break;
      }
    }
  }

  private void OnHyperlinkTextInfo(string info)
  {
    if (string.IsNullOrEmpty(info))
      return;
    Application.OpenURL(info);
  }

  [Serializable]
  public class HrefClickEvent : UnityEvent<string>
  {
  }

  private class HyperlinkInfo
  {
    public int startIndex;
    public int length;
    public string name;
  }
}
