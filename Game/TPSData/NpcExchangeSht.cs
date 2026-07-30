// Decompiled with JetBrains decompiler
// Type: TPSData.NpcExchangeSht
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
public class NpcExchangeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _ExchangeID;
  [SerializeField]
  private int _UITitleIcon;
  [SerializeField]
  private int _UITitleText;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] ExchangeID => this._ExchangeID;

  public int UITitleIcon => this._UITitleIcon;

  public string UITitleText => LanguageManager.GetName(this._UITitleText);

  public string GetUITitleTextLg(params string[] strs)
  {
    return LanguageManager.GetName(this._UITitleText, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
