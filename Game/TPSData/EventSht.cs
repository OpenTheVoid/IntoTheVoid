// Decompiled with JetBrains decompiler
// Type: TPSData.EventSht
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
public class EventSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private EventTypeSystem _EventTypeSystem;
  [SerializeField]
  private EventStyle _EventStyle;
  [SerializeField]
  private string _StartTime;
  [SerializeField]
  private int _Duration;
  [SerializeField]
  private int _IsHaveTab;
  [SerializeField]
  private int _TabWeight;
  [SerializeField]
  private int _Available;
  [SerializeField]
  private string _PanelPreFabName;
  [SerializeField]
  private string _MissionPanelName;
  [SerializeField]
  private int _LinkEvent;
  [SerializeField]
  private ShopCategoryType[] _MainTabCategory;
  [SerializeField]
  private Currency[] _TopCurrencyType;
  [SerializeField]
  private int _CurrencyTrans;
  [SerializeField]
  private int _AutoOpen;
  [SerializeField]
  private string _SubSht;
  [SerializeField]
  private int[] _SubShtID;
  [SerializeField]
  private string _ExternalLink;
  [SerializeField]
  private int _ShowBg;
  [SerializeField]
  private int _TabBg;
  [SerializeField]
  private int _TheBg;
  [SerializeField]
  private int _Banner;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Story;
  [SerializeField]
  private int _ShowInPda;
  [SerializeField]
  private ItemInteractive _GoWindow;
  [SerializeField]
  private int _InteractionLevelID;

  public int ID => this._ID;

  public string Name => this._Name;

  public EventTypeSystem EventTypeSystem => this._EventTypeSystem;

  public EventStyle EventStyle => this._EventStyle;

  public string StartTime => this._StartTime;

  public int Duration => this._Duration;

  public int IsHaveTab => this._IsHaveTab;

  public int TabWeight => this._TabWeight;

  public int Available => this._Available;

  public string PanelPreFabName => this._PanelPreFabName;

  public string MissionPanelName => this._MissionPanelName;

  public int LinkEvent => this._LinkEvent;

  public ShopCategoryType[] MainTabCategory => this._MainTabCategory;

  public Currency[] TopCurrencyType => this._TopCurrencyType;

  public int CurrencyTrans => this._CurrencyTrans;

  public int AutoOpen => this._AutoOpen;

  public string SubSht => this._SubSht;

  public int[] SubShtID => this._SubShtID;

  public string ExternalLink => this._ExternalLink;

  public int ShowBg => this._ShowBg;

  public int TabBg => this._TabBg;

  public int TheBg => this._TheBg;

  public int Banner => this._Banner;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string Story => LanguageManager.GetSubText(this._Story);

  public int ShowInPda => this._ShowInPda;

  public ItemInteractive GoWindow => this._GoWindow;

  public int InteractionLevelID => this._InteractionLevelID;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetStoryLg(params string[] strs) => LanguageManager.GetSubText(this._Story, strs);

  public override void OnAfterSerialized()
  {
  }
}
