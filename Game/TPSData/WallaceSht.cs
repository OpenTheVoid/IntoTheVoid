// Decompiled with JetBrains decompiler
// Type: TPSData.WallaceSht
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
public class WallaceSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _TreeRank;
  [SerializeField]
  private WallaceType _WallaceType;
  [SerializeField]
  private int _TalentRank;
  [SerializeField]
  private int _TalentMaxRank;
  [SerializeField]
  private int _RootTalent;
  [SerializeField]
  private int _MRCondition;
  [SerializeField]
  private int _QuestCondition;
  [SerializeField]
  private int[] _NeedItems;
  [SerializeField]
  private int[] _NeedAmount;
  [SerializeField]
  private int _BuffID;
  [SerializeField]
  private int _RankUpTo;

  public int ID => this._ID;

  public string Name => this._Name;

  public int TreeRank => this._TreeRank;

  public WallaceType WallaceType => this._WallaceType;

  public int TalentRank => this._TalentRank;

  public int TalentMaxRank => this._TalentMaxRank;

  public int RootTalent => this._RootTalent;

  public int MRCondition => this._MRCondition;

  public int QuestCondition => this._QuestCondition;

  public int[] NeedItems => this._NeedItems;

  public int[] NeedAmount => this._NeedAmount;

  public int BuffID => this._BuffID;

  public int RankUpTo => this._RankUpTo;

  public override void OnAfterSerialized()
  {
  }
}
