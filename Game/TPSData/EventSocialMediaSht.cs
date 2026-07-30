// Decompiled with JetBrains decompiler
// Type: TPSData.EventSocialMediaSht
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class EventSocialMediaSht : EERowData
{
  [SerializeField]
  private int _SocialMedia;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _Amount;
  [SerializeField]
  private int _Title;
  [SerializeField]
  private int _HyperlinkText;

  public int SocialMedia => this._SocialMedia;

  public string Name => this._Name;

  public int[] Reward => this._Reward;

  public int[] Amount => this._Amount;

  public string Title => LanguageManager.GetName(this._Title);

  public string HyperlinkText => LanguageManager.GetText(this._HyperlinkText);

  public string GetTitleLg(params string[] strs) => LanguageManager.GetName(this._Title, strs);

  public string GetHyperlinkTextLg(params string[] strs)
  {
    return LanguageManager.GetText(this._HyperlinkText, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
