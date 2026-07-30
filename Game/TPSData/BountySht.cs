// Decompiled with JetBrains decompiler
// Type: TPSData.BountySht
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
public class BountySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private BountyType _BountyType;
  [SerializeField]
  private int _IsActive;
  [SerializeField]
  private int _RandomNum;
  [SerializeField]
  private int _PutBack;
  [SerializeField]
  private string _BountyPrefabName;
  [SerializeField]
  private int _Price;
  [SerializeField]
  private Currency _Currency;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int[] _StageID;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _RewardNum;
  [SerializeField]
  private int[] _LinkBounty;

  public int ID => this._ID;

  public BountyType BountyType => this._BountyType;

  public int IsActive => this._IsActive;

  public int RandomNum => this._RandomNum;

  public int PutBack => this._PutBack;

  public string BountyPrefabName => this._BountyPrefabName;

  public int Price => this._Price;

  public Currency Currency => this._Currency;

  public int EventID => this._EventID;

  public int[] StageID => this._StageID;

  public int[] Reward => this._Reward;

  public int[] RewardNum => this._RewardNum;

  public int[] LinkBounty => this._LinkBounty;

  public override void OnAfterSerialized()
  {
  }
}
