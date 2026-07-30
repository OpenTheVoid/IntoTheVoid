// Decompiled with JetBrains decompiler
// Type: TPSData.TechTreeSht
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
public class TechTreeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _PanelPrefabName;
  [SerializeField]
  private int _TabIconResID;
  [SerializeField]
  private int _Active;
  [SerializeField]
  private int _SystemID;
  [SerializeField]
  private int _Weight;

  public int ID => this._ID;

  public string Name => this._Name;

  public string PanelPrefabName => this._PanelPrefabName;

  public int TabIconResID => this._TabIconResID;

  public int Active => this._Active;

  public int SystemID => this._SystemID;

  public int Weight => this._Weight;

  public override void OnAfterSerialized()
  {
  }
}
