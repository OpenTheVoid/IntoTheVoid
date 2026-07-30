// Decompiled with JetBrains decompiler
// Type: TPSData.GuildResearchSht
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
public class GuildResearchSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _NameLang;
  [SerializeField]
  private ResearchTag _ResearchTag;
  [SerializeField]
  private int _GuildScale;
  [SerializeField]
  private int[] _ResearchCostItem;
  [SerializeField]
  private int[] _ResearchCostNum;
  [SerializeField]
  private int[] _BuyCostItem;
  [SerializeField]
  private int[] _BuyCostNum;
  [SerializeField]
  private int _ResearchTime;
  [SerializeField]
  private int _BuyLimit;
  [SerializeField]
  private int _MRLimit;

  public int ID => this._ID;

  public string Name => this._Name;

  public int LinkItemID => this._LinkItemID;

  public int NameLang => this._NameLang;

  public ResearchTag ResearchTag => this._ResearchTag;

  public int GuildScale => this._GuildScale;

  public int[] ResearchCostItem => this._ResearchCostItem;

  public int[] ResearchCostNum => this._ResearchCostNum;

  public int[] BuyCostItem => this._BuyCostItem;

  public int[] BuyCostNum => this._BuyCostNum;

  public int ResearchTime => this._ResearchTime;

  public int BuyLimit => this._BuyLimit;

  public int MRLimit => this._MRLimit;

  public override void OnAfterSerialized()
  {
  }
}
