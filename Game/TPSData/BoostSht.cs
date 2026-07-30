// Decompiled with JetBrains decompiler
// Type: TPSData.BoostSht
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
public class BoostSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ItemType _BoostType;
  [SerializeField]
  private BoostSystem _BoostSystem;
  [SerializeField]
  private int _Time;

  public int ID => this._ID;

  public string Name => this._Name;

  public ItemType BoostType => this._BoostType;

  public BoostSystem BoostSystem => this._BoostSystem;

  public int Time => this._Time;

  public override void OnAfterSerialized()
  {
  }
}
