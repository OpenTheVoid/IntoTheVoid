// Decompiled with JetBrains decompiler
// Type: TPSData.MasteryRankSht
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
public class MasteryRankSht : EERowData
{
  [SerializeField]
  private int _MasteryRank;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Mastery;
  [SerializeField]
  private int _TotalMastery;
  [SerializeField]
  private int _Examination;
  [SerializeField]
  private int _ExamBG;
  [SerializeField]
  private int[] _UnlockQuest;
  [SerializeField]
  private int[] _UnlockServant;
  [SerializeField]
  private int[] _UnlockMecha;
  [SerializeField]
  private int[] _UnlockTower;
  [SerializeField]
  private int[] _UnlockEquip;
  [SerializeField]
  private int[] _UnlockWeapon;
  [SerializeField]
  private int _MiniElectricity;
  [SerializeField]
  private int _WeaponSlotNum;
  [SerializeField]
  private int _MechaSlotNum;
  [SerializeField]
  private int _ServantSlotNum;
  [SerializeField]
  private int _FrameSlotNum;
  [SerializeField]
  private int _TowerSlotNum;
  [SerializeField]
  private int _SquadTowerSlot;
  [SerializeField]
  private int _RivenModSlotNum;
  [SerializeField]
  private int _RivenModSlotLimit;
  [SerializeField]
  private int _PetSlotNum;
  [SerializeField]
  private int _PetSliceSlotNum;
  [SerializeField]
  private int _FurnitureSlotNum;
  [SerializeField]
  private int _MaxModLv;
  [SerializeField]
  private int _OrderDealNum;
  [SerializeField]
  private int _AuctionDealNum;
  [SerializeField]
  private int _MarketCount;
  [SerializeField]
  private int _BGGroup;
  [SerializeField]
  private int _CrystalImage;
  [SerializeField]
  private int _MRNumberImage;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _ShowFrontPage;
  [SerializeField]
  private int _ShowIcon;
  [SerializeField]
  private int _ExamCD;

  public int MasteryRank => this._MasteryRank;

  public string Name => this._Name;

  public int Mastery => this._Mastery;

  public int TotalMastery => this._TotalMastery;

  public int Examination => this._Examination;

  public int ExamBG => this._ExamBG;

  public int[] UnlockQuest => this._UnlockQuest;

  public int[] UnlockServant => this._UnlockServant;

  public int[] UnlockMecha => this._UnlockMecha;

  public int[] UnlockTower => this._UnlockTower;

  public int[] UnlockEquip => this._UnlockEquip;

  public int[] UnlockWeapon => this._UnlockWeapon;

  public int MiniElectricity => this._MiniElectricity;

  public int WeaponSlotNum => this._WeaponSlotNum;

  public int MechaSlotNum => this._MechaSlotNum;

  public int ServantSlotNum => this._ServantSlotNum;

  public int FrameSlotNum => this._FrameSlotNum;

  public int TowerSlotNum => this._TowerSlotNum;

  public int SquadTowerSlot => this._SquadTowerSlot;

  public int RivenModSlotNum => this._RivenModSlotNum;

  public int RivenModSlotLimit => this._RivenModSlotLimit;

  public int PetSlotNum => this._PetSlotNum;

  public int PetSliceSlotNum => this._PetSliceSlotNum;

  public int FurnitureSlotNum => this._FurnitureSlotNum;

  public int MaxModLv => this._MaxModLv;

  public int OrderDealNum => this._OrderDealNum;

  public int AuctionDealNum => this._AuctionDealNum;

  public int MarketCount => this._MarketCount;

  public int BGGroup => this._BGGroup;

  public int CrystalImage => this._CrystalImage;

  public int MRNumberImage => this._MRNumberImage;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int ShowFrontPage => this._ShowFrontPage;

  public int ShowIcon => this._ShowIcon;

  public int ExamCD => this._ExamCD;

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
