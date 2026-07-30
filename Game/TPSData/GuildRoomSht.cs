// Decompiled with JetBrains decompiler
// Type: TPSData.GuildRoomSht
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
public class GuildRoomSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Memo;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private GuildRoomType _GuildRoomType;
  [SerializeField]
  private int _RepairTime;
  [SerializeField]
  private int[] _RepairCostItemID;
  [SerializeField]
  private int[] _RepairCostItemNum;
  [SerializeField]
  private int _RSpeedUpDiamondNum;
  [SerializeField]
  private int[] _RepairLimit;
  [SerializeField]
  private int[] _Upgrade2CostItemID;
  [SerializeField]
  private int[] _Upgrade2CostItemNum;
  [SerializeField]
  private int _U2SpeedUpDiamondNum;
  [SerializeField]
  private int[] _UpgradeLimit2;
  [SerializeField]
  private int _UpgradeTime2;
  [SerializeField]
  private int[] _Upgrade3CostItemID;
  [SerializeField]
  private int[] _Upgrade3CostItemNum;
  [SerializeField]
  private int _U3SpeedUpDiamondNum;
  [SerializeField]
  private int[] _UpgradeLimit3;
  [SerializeField]
  private int _UpgradeTime3;
  [SerializeField]
  private int[] _Upgrade4CostItemID;
  [SerializeField]
  private int[] _Upgrade4CostItemNum;
  [SerializeField]
  private int _U4SpeedUpDiamondNum;
  [SerializeField]
  private int[] _UpgradeLimit4;
  [SerializeField]
  private int _UpgradeTime4;
  [SerializeField]
  private int[] _Upgrade5CostItemID;
  [SerializeField]
  private int[] _Upgrade5CostItemNum;
  [SerializeField]
  private int _U5SpeedUpDiamondNum;
  [SerializeField]
  private int[] _UpgradeLimit5;
  [SerializeField]
  private int _UpgradeTime5;
  [SerializeField]
  private int _EnergyState;
  [SerializeField]
  private int[] _CostEnergy;
  [SerializeField]
  private int[] _GenerateEnergy;
  [SerializeField]
  private int _MaxLevel;
  [SerializeField]
  private bool _MaxLevelDeleteState;
  [SerializeField]
  private int[] _ContentGroup;
  [SerializeField]
  private int[] _IntereactorState;

  public int ID => this._ID;

  public string Memo => this._Memo;

  public string Name => this._Name;

  public GuildRoomType GuildRoomType => this._GuildRoomType;

  public int RepairTime => this._RepairTime;

  public int[] RepairCostItemID => this._RepairCostItemID;

  public int[] RepairCostItemNum => this._RepairCostItemNum;

  public int RSpeedUpDiamondNum => this._RSpeedUpDiamondNum;

  public int[] RepairLimit => this._RepairLimit;

  public int[] Upgrade2CostItemID => this._Upgrade2CostItemID;

  public int[] Upgrade2CostItemNum => this._Upgrade2CostItemNum;

  public int U2SpeedUpDiamondNum => this._U2SpeedUpDiamondNum;

  public int[] UpgradeLimit2 => this._UpgradeLimit2;

  public int UpgradeTime2 => this._UpgradeTime2;

  public int[] Upgrade3CostItemID => this._Upgrade3CostItemID;

  public int[] Upgrade3CostItemNum => this._Upgrade3CostItemNum;

  public int U3SpeedUpDiamondNum => this._U3SpeedUpDiamondNum;

  public int[] UpgradeLimit3 => this._UpgradeLimit3;

  public int UpgradeTime3 => this._UpgradeTime3;

  public int[] Upgrade4CostItemID => this._Upgrade4CostItemID;

  public int[] Upgrade4CostItemNum => this._Upgrade4CostItemNum;

  public int U4SpeedUpDiamondNum => this._U4SpeedUpDiamondNum;

  public int[] UpgradeLimit4 => this._UpgradeLimit4;

  public int UpgradeTime4 => this._UpgradeTime4;

  public int[] Upgrade5CostItemID => this._Upgrade5CostItemID;

  public int[] Upgrade5CostItemNum => this._Upgrade5CostItemNum;

  public int U5SpeedUpDiamondNum => this._U5SpeedUpDiamondNum;

  public int[] UpgradeLimit5 => this._UpgradeLimit5;

  public int UpgradeTime5 => this._UpgradeTime5;

  public int EnergyState => this._EnergyState;

  public int[] CostEnergy => this._CostEnergy;

  public int[] GenerateEnergy => this._GenerateEnergy;

  public int MaxLevel => this._MaxLevel;

  public bool MaxLevelDeleteState => this._MaxLevelDeleteState;

  public int[] ContentGroup => this._ContentGroup;

  public int[] IntereactorState => this._IntereactorState;

  public override void OnAfterSerialized()
  {
  }
}
