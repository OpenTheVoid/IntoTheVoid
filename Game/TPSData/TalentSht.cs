// Decompiled with JetBrains decompiler
// Type: TPSData.TalentSht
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
public class TalentSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Character;
  [SerializeField]
  private int _LinkBuff;
  [SerializeField]
  private int _CostItem;
  [SerializeField]
  private int _CostAmount;
  [SerializeField]
  private int _CharLvRequirement;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Character => this._Character;

  public int LinkBuff => this._LinkBuff;

  public int CostItem => this._CostItem;

  public int CostAmount => this._CostAmount;

  public int CharLvRequirement => this._CharLvRequirement;

  public override void OnAfterSerialized()
  {
  }
}
