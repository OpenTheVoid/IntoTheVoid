// Decompiled with JetBrains decompiler
// Type: TPSData.SkinSht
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
public class SkinSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _PrefabShow;
  [SerializeField]
  private int _PrefabCity;
  [SerializeField]
  private int _Character;
  [SerializeField]
  private int[] _StartTimeline;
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

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int Prefab => this._Prefab;

  public int PrefabShow => this._PrefabShow;

  public int PrefabCity => this._PrefabCity;

  public int Character => this._Character;

  public int[] StartTimeline => this._StartTimeline;

  public int ValidColor => this._ValidColor;

  public int ACost => this._ACost;

  public int BCost => this._BCost;

  public int CCost => this._CCost;

  public int DCost => this._DCost;

  public int ECost => this._ECost;

  public int FCost => this._FCost;

  public int GCost => this._GCost;

  public override void OnAfterSerialized()
  {
  }
}
