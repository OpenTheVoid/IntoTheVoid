// Decompiled with JetBrains decompiler
// Type: TPSData.PetSht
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
public class PetSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _PetID;
  [SerializeField]
  private int _EggID;
  [SerializeField]
  private int _LinkAlliedlevelID;
  [SerializeField]
  private TPSData.ModType[] _ModType;
  [SerializeField]
  private string[] _ExtraSlot;
  [SerializeField]
  private float _HpUIHigh;
  [SerializeField]
  private float _HpUILong;
  [SerializeField]
  private int _MiniMapIcon;
  [SerializeField]
  private int _BaseThreat;
  [SerializeField]
  private int _Threat;
  [SerializeField]
  private int _SliceIcon;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _CharacterUI;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _SliceName;
  [SerializeField]
  private RaceType _RaceType;
  [SerializeField]
  private float _Seek;
  [SerializeField]
  private int _DNASlice;
  [SerializeField]
  private float[] _Model_X_Y_Z;
  [SerializeField]
  private float[] _ModelR_X_Y_Z;

  public int ID => this._ID;

  public string Name => this._Name;

  public int PetID => this._PetID;

  public int EggID => this._EggID;

  public int LinkAlliedlevelID => this._LinkAlliedlevelID;

  public TPSData.ModType[] ModType => this._ModType;

  public string[] ExtraSlot => this._ExtraSlot;

  public float HpUIHigh => this._HpUIHigh;

  public float HpUILong => this._HpUILong;

  public int MiniMapIcon => this._MiniMapIcon;

  public int BaseThreat => this._BaseThreat;

  public int Threat => this._Threat;

  public int SliceIcon => this._SliceIcon;

  public int Icon => this._Icon;

  public int CharacterUI => this._CharacterUI;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string SliceName => LanguageManager.GetName(this._SliceName);

  public RaceType RaceType => this._RaceType;

  public float Seek => this._Seek;

  public int DNASlice => this._DNASlice;

  public float[] Model_X_Y_Z => this._Model_X_Y_Z;

  public float[] ModelR_X_Y_Z => this._ModelR_X_Y_Z;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetSliceNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._SliceName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
