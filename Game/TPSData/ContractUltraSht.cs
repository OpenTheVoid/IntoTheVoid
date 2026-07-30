// Decompiled with JetBrains decompiler
// Type: TPSData.ContractUltraSht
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
public class ContractUltraSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ItemType _ConditionType;
  [SerializeField]
  private int _ConditionValue;
  [SerializeField]
  private int _Reward;
  [SerializeField]
  private ActionTag _Action;

  public int ID => this._ID;

  public string Name => this._Name;

  public ItemType ConditionType => this._ConditionType;

  public int ConditionValue => this._ConditionValue;

  public int Reward => this._Reward;

  public ActionTag Action => this._Action;

  public override void OnAfterSerialized()
  {
  }
}
