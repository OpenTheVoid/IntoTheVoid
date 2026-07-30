// Decompiled with JetBrains decompiler
// Type: TPSData.ReturnEventRechargeRewardSht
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
public class ReturnEventRechargeRewardSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private ReturnTimeType _ReturnTimeType;
  [SerializeField]
  private int _PointCount;
  [SerializeField]
  private int[] _Reward;
  [SerializeField]
  private int[] _Amount;

  public int ID => this._ID;

  public ReturnTimeType ReturnTimeType => this._ReturnTimeType;

  public int PointCount => this._PointCount;

  public int[] Reward => this._Reward;

  public int[] Amount => this._Amount;

  public override void OnAfterSerialized()
  {
  }
}
