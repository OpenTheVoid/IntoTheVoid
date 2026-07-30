// Decompiled with JetBrains decompiler
// Type: TPSData.CharacterPreinstallSht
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
public class CharacterPreinstallSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _FrameLevel;
  [SerializeField]
  private int[] _FrameModList;
  [SerializeField]
  private int[] _FrameModLevelList;
  [SerializeField]
  private int _FrameExtraElectricity;
  [SerializeField]
  private int _WeaponItemID;
  [SerializeField]
  private int _WeaponLevel;
  [SerializeField]
  private int[] _WeaponModList;
  [SerializeField]
  private int[] _WeaponModLevelList;
  [SerializeField]
  private int _SuitItemID;
  [SerializeField]
  private int _SkinItemID;
  [SerializeField]
  private int[] _OtherMod;
  [SerializeField]
  private int _ShowModel;
  [SerializeField]
  private int _RogueItemPool;
  [SerializeField]
  private int _RogueWeaponItemPool;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int FrameLevel => this._FrameLevel;

  public int[] FrameModList => this._FrameModList;

  public int[] FrameModLevelList => this._FrameModLevelList;

  public int FrameExtraElectricity => this._FrameExtraElectricity;

  public int WeaponItemID => this._WeaponItemID;

  public int WeaponLevel => this._WeaponLevel;

  public int[] WeaponModList => this._WeaponModList;

  public int[] WeaponModLevelList => this._WeaponModLevelList;

  public int SuitItemID => this._SuitItemID;

  public int SkinItemID => this._SkinItemID;

  public int[] OtherMod => this._OtherMod;

  public int ShowModel => this._ShowModel;

  public int RogueItemPool => this._RogueItemPool;

  public int RogueWeaponItemPool => this._RogueWeaponItemPool;

  public override void OnAfterSerialized()
  {
  }
}
