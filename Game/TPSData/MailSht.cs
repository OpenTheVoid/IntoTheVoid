// Decompiled with JetBrains decompiler
// Type: TPSData.MailSht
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
public class MailSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private MailType _MailType;
  [SerializeField]
  private int _ReceiveExpires;
  [SerializeField]
  private int _Title;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private MailTriggerEvent _TriggerEventID;
  [SerializeField]
  private int _SendFrom;
  [SerializeField]
  private int _HyperlinkText;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public MailType MailType => this._MailType;

  public int ReceiveExpires => this._ReceiveExpires;

  public string Title => LanguageManager.GetName(this._Title);

  public string Describe => LanguageManager.GetText(this._Describe);

  public MailTriggerEvent TriggerEventID => this._TriggerEventID;

  public string SendFrom => LanguageManager.GetName(this._SendFrom);

  public int HyperlinkText => this._HyperlinkText;

  public string GetTitleLg(params string[] strs) => LanguageManager.GetName(this._Title, strs);

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetSendFromLg(params string[] strs)
  {
    return LanguageManager.GetName(this._SendFrom, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
