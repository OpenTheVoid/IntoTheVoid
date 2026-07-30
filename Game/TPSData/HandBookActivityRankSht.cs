// Decompiled with JetBrains decompiler
// Type: TPSData.HandBookActivityRankSht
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
public class HandBookActivityRankSht : EERowData
{
  [SerializeField]
  private int _Rank;
  [SerializeField]
  private int _NeedItem;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _RewardNum;
  [SerializeField]
  private int _ShowName;

  public int Rank => this._Rank;

  public int NeedItem => this._NeedItem;

  public int[] Reward => this._Reward;

  public int[] RewardNum => this._RewardNum;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
