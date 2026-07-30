// Decompiled with JetBrains decompiler
// Type: TPSData.RoadSRankSht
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
public class RoadSRankSht : EERowData
{
  [SerializeField]
  private int _RoadSRank;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Exp;
  [SerializeField]
  private int _TotalExp;
  [SerializeField]
  private int _Reward;
  [SerializeField]
  private int[] _UnlockSystem;
  [SerializeField]
  private int[] _OnlyShowUnlockSystem;
  [SerializeField]
  private int[] _UnlockStory;
  [SerializeField]
  private int[] _OnlyShowUnlockStory;
  [SerializeField]
  private int[] _RankBreakCondition;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _ShowIcon;

  public int RoadSRank => this._RoadSRank;

  public string Name => this._Name;

  public int Exp => this._Exp;

  public int TotalExp => this._TotalExp;

  public int Reward => this._Reward;

  public int[] UnlockSystem => this._UnlockSystem;

  public int[] OnlyShowUnlockSystem => this._OnlyShowUnlockSystem;

  public int[] UnlockStory => this._UnlockStory;

  public int[] OnlyShowUnlockStory => this._OnlyShowUnlockStory;

  public int[] RankBreakCondition => this._RankBreakCondition;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int ShowIcon => this._ShowIcon;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
