// Decompiled with JetBrains decompiler
// Type: TPSData.EnemyDropSht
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
public class EnemyDropSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _ItemDropPool3;
  [SerializeField]
  private int _ModBuffItemDropPool3;
  [SerializeField]
  private float[] _ItemDropRate3;
  [SerializeField]
  private int[] _ItemDropAmount3;
  [SerializeField]
  private float _WorldPoolRate3;
  [SerializeField]
  private int _ItemDropWorldPool3;
  [SerializeField]
  private int _ModBuffItemDropWorldPool3;
  [SerializeField]
  private int _ItemDropPool2;
  [SerializeField]
  private int _ModBuffItemDropPool2;
  [SerializeField]
  private float[] _ItemDropRate2;
  [SerializeField]
  private int[] _ItemDropAmount2;
  [SerializeField]
  private float _WorldPoolRate2;
  [SerializeField]
  private int _ItemDropWorldPool2;
  [SerializeField]
  private int _ModBuffItemDropWorldPool2;
  [SerializeField]
  private int _ItemDropPool1;
  [SerializeField]
  private int _ModBuffItemDropPool1;
  [SerializeField]
  private float[] _ItemDropRate1;
  [SerializeField]
  private int[] _ItemDropAmount1;
  [SerializeField]
  private float _WorldPoolRate1;
  [SerializeField]
  private int _ItemDropWorldPool1;
  [SerializeField]
  private int _ModBuffItemDropWorldPool1;
  [SerializeField]
  private int _ItemDropPool4;
  [SerializeField]
  private int _ModBuffItemDropPool4;
  [SerializeField]
  private float[] _ItemDropRate4;
  [SerializeField]
  private int[] _ItemDropAmount4;
  [SerializeField]
  private float _WorldPoolRate4;
  [SerializeField]
  private int _ItemDropWorldPool4;
  [SerializeField]
  private int _ModBuffItemDropWorldPool4;
  [SerializeField]
  private int _RewardChestDropPool;
  [SerializeField]
  private int _ModBuffRewardChestDropPool;
  [SerializeField]
  private float[] _RewardChestDropRate;
  [SerializeField]
  private int[] _RewardChestDropAmount;
  [SerializeField]
  private float _RewardChestWorldPoolRate;
  [SerializeField]
  private int _RewardChestDropWorldPool;
  [SerializeField]
  private int _ModBuffRewardChestDropWorldPool;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int ItemDropPool3 => this._ItemDropPool3;

  public int ModBuffItemDropPool3 => this._ModBuffItemDropPool3;

  public float[] ItemDropRate3 => this._ItemDropRate3;

  public int[] ItemDropAmount3 => this._ItemDropAmount3;

  public float WorldPoolRate3 => this._WorldPoolRate3;

  public int ItemDropWorldPool3 => this._ItemDropWorldPool3;

  public int ModBuffItemDropWorldPool3 => this._ModBuffItemDropWorldPool3;

  public int ItemDropPool2 => this._ItemDropPool2;

  public int ModBuffItemDropPool2 => this._ModBuffItemDropPool2;

  public float[] ItemDropRate2 => this._ItemDropRate2;

  public int[] ItemDropAmount2 => this._ItemDropAmount2;

  public float WorldPoolRate2 => this._WorldPoolRate2;

  public int ItemDropWorldPool2 => this._ItemDropWorldPool2;

  public int ModBuffItemDropWorldPool2 => this._ModBuffItemDropWorldPool2;

  public int ItemDropPool1 => this._ItemDropPool1;

  public int ModBuffItemDropPool1 => this._ModBuffItemDropPool1;

  public float[] ItemDropRate1 => this._ItemDropRate1;

  public int[] ItemDropAmount1 => this._ItemDropAmount1;

  public float WorldPoolRate1 => this._WorldPoolRate1;

  public int ItemDropWorldPool1 => this._ItemDropWorldPool1;

  public int ModBuffItemDropWorldPool1 => this._ModBuffItemDropWorldPool1;

  public int ItemDropPool4 => this._ItemDropPool4;

  public int ModBuffItemDropPool4 => this._ModBuffItemDropPool4;

  public float[] ItemDropRate4 => this._ItemDropRate4;

  public int[] ItemDropAmount4 => this._ItemDropAmount4;

  public float WorldPoolRate4 => this._WorldPoolRate4;

  public int ItemDropWorldPool4 => this._ItemDropWorldPool4;

  public int ModBuffItemDropWorldPool4 => this._ModBuffItemDropWorldPool4;

  public int RewardChestDropPool => this._RewardChestDropPool;

  public int ModBuffRewardChestDropPool => this._ModBuffRewardChestDropPool;

  public float[] RewardChestDropRate => this._RewardChestDropRate;

  public int[] RewardChestDropAmount => this._RewardChestDropAmount;

  public float RewardChestWorldPoolRate => this._RewardChestWorldPoolRate;

  public int RewardChestDropWorldPool => this._RewardChestDropWorldPool;

  public int ModBuffRewardChestDropWorldPool => this._ModBuffRewardChestDropWorldPool;

  public override void OnAfterSerialized()
  {
  }
}
