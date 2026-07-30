// Decompiled with JetBrains decompiler
// Type: TPSData.EnemyDropNewSht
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
public class EnemyDropNewSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _EquivalentQuantity;
  [SerializeField]
  private int _EpicDropPool;
  [SerializeField]
  private int _EliteDropPool;
  [SerializeField]
  private int _NormalDropPool;
  [SerializeField]
  private int _PunnyDropPool;
  [SerializeField]
  private int _ChestDropPool;
  [SerializeField]
  private int _SpecialTreatment;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int EquivalentQuantity => this._EquivalentQuantity;

  public int EpicDropPool => this._EpicDropPool;

  public int EliteDropPool => this._EliteDropPool;

  public int NormalDropPool => this._NormalDropPool;

  public int PunnyDropPool => this._PunnyDropPool;

  public int ChestDropPool => this._ChestDropPool;

  public int SpecialTreatment => this._SpecialTreatment;

  public override void OnAfterSerialized()
  {
  }
}
