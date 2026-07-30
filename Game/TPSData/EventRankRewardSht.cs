// Decompiled with JetBrains decompiler
// Type: TPSData.EventRankRewardSht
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
public class EventRankRewardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _EventCampID;
  [SerializeField]
  private int _ValueType;
  [SerializeField]
  private int _Value;
  [SerializeField]
  private int[] _RewardID;
  [SerializeField]
  private int[] _RewardAmount;

  public int ID => this._ID;

  public string Name => this._Name;

  public int EventCampID => this._EventCampID;

  public int ValueType => this._ValueType;

  public int Value => this._Value;

  public int[] RewardID => this._RewardID;

  public int[] RewardAmount => this._RewardAmount;

  public override void OnAfterSerialized()
  {
  }
}
