// Decompiled with JetBrains decompiler
// Type: TPSData.FrameSuitSht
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
public class FrameSuitSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _LinkCommonItemID;
  [SerializeField]
  private int _ProItemID;
  [SerializeField]
  private ProSuitSourceType _ProSuitSource;
  [SerializeField]
  private int _ProSuitSource02;
  [SerializeField]
  private int[] _FrameID;
  [SerializeField]
  private int _FrameUIID;
  [SerializeField]
  private int _ShopItemID;
  [SerializeField]
  private int _ShowRole;
  [SerializeField]
  private int _CharacterUIID;
  [SerializeField]
  private int _ResID;
  [SerializeField]
  private int _SuitOrder;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _PrefabShow;
  [SerializeField]
  private int _PrefabCity;
  [SerializeField]
  private int[] _StartTimeline;
  [SerializeField]
  private int _SuitBUFF;
  [SerializeField]
  private int _ShowModeInitialValue;
  [SerializeField]
  private int _SuitName;
  [SerializeField]
  private int _SuitDesc;
  [SerializeField]
  private int _ValidColor;
  [SerializeField]
  private int _ACost;
  [SerializeField]
  private int _BCost;
  [SerializeField]
  private int _CCost;
  [SerializeField]
  private int _DCost;
  [SerializeField]
  private int _ECost;
  [SerializeField]
  private int _FCost;
  [SerializeField]
  private int _GCost;
  [SerializeField]
  private int _AName;
  [SerializeField]
  private int _BName;
  [SerializeField]
  private int _CName;
  [SerializeField]
  private int _DName;
  [SerializeField]
  private int _EName;
  [SerializeField]
  private int _FName;
  [SerializeField]
  private int _GName;
  [SerializeField]
  private int _IsShow;
  [SerializeField]
  private float _DefaultZoom;
  [SerializeField]
  private float[] _MinMaxZoom;
  [SerializeField]
  private float _DefaultY;
  [SerializeField]
  private float[] _MinMaxY;
  [SerializeField]
  private float[] _SuitAxis;
  [SerializeField]
  private int[] _Link_A;
  [SerializeField]
  private int[] _Link_R;
  [SerializeField]
  private int[] _Link_P;
  [SerializeField]
  private int[] _Link_A5;
  [SerializeField]
  private int[] _Link_A4;
  [SerializeField]
  private int[] _Link_QTE;
  [SerializeField]
  private int[] _Link_SkillSummoner;
  [SerializeField]
  private int[] _Voice;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ItemID => this._ItemID;

  public int LinkCommonItemID => this._LinkCommonItemID;

  public int ProItemID => this._ProItemID;

  public ProSuitSourceType ProSuitSource => this._ProSuitSource;

  public int ProSuitSource02 => this._ProSuitSource02;

  public int[] FrameID => this._FrameID;

  public int FrameUIID => this._FrameUIID;

  public int ShopItemID => this._ShopItemID;

  public int ShowRole => this._ShowRole;

  public int CharacterUIID => this._CharacterUIID;

  public int ResID => this._ResID;

  public int SuitOrder => this._SuitOrder;

  public int Prefab => this._Prefab;

  public int PrefabShow => this._PrefabShow;

  public int PrefabCity => this._PrefabCity;

  public int[] StartTimeline => this._StartTimeline;

  public int SuitBUFF => this._SuitBUFF;

  public int ShowModeInitialValue => this._ShowModeInitialValue;

  public string SuitName => LanguageManager.GetName(this._SuitName);

  public string SuitDesc => LanguageManager.GetText(this._SuitDesc);

  public int ValidColor => this._ValidColor;

  public int ACost => this._ACost;

  public int BCost => this._BCost;

  public int CCost => this._CCost;

  public int DCost => this._DCost;

  public int ECost => this._ECost;

  public int FCost => this._FCost;

  public int GCost => this._GCost;

  public string AName => LanguageManager.GetName(this._AName);

  public string BName => LanguageManager.GetName(this._BName);

  public string CName => LanguageManager.GetName(this._CName);

  public string DName => LanguageManager.GetName(this._DName);

  public string EName => LanguageManager.GetName(this._EName);

  public string FName => LanguageManager.GetName(this._FName);

  public string GName => LanguageManager.GetName(this._GName);

  public int IsShow => this._IsShow;

  public float DefaultZoom => this._DefaultZoom;

  public float[] MinMaxZoom => this._MinMaxZoom;

  public float DefaultY => this._DefaultY;

  public float[] MinMaxY => this._MinMaxY;

  public float[] SuitAxis => this._SuitAxis;

  public int[] Link_A => this._Link_A;

  public int[] Link_R => this._Link_R;

  public int[] Link_P => this._Link_P;

  public int[] Link_A5 => this._Link_A5;

  public int[] Link_A4 => this._Link_A4;

  public int[] Link_QTE => this._Link_QTE;

  public int[] Link_SkillSummoner => this._Link_SkillSummoner;

  public int[] Voice => this._Voice;

  public string GetSuitNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._SuitName, strs);
  }

  public string GetSuitDescLg(params string[] strs)
  {
    return LanguageManager.GetText(this._SuitDesc, strs);
  }

  public string GetANameLg(params string[] strs) => LanguageManager.GetName(this._AName, strs);

  public string GetBNameLg(params string[] strs) => LanguageManager.GetName(this._BName, strs);

  public string GetCNameLg(params string[] strs) => LanguageManager.GetName(this._CName, strs);

  public string GetDNameLg(params string[] strs) => LanguageManager.GetName(this._DName, strs);

  public string GetENameLg(params string[] strs) => LanguageManager.GetName(this._EName, strs);

  public string GetFNameLg(params string[] strs) => LanguageManager.GetName(this._FName, strs);

  public string GetGNameLg(params string[] strs) => LanguageManager.GetName(this._GName, strs);

  public override void OnAfterSerialized()
  {
  }
}
