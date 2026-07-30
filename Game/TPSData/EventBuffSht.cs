// Decompiled with JetBrains decompiler
// Type: TPSData.EventBuffSht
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
public class EventBuffSht : EERowData
{
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ItemType _BuffType;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int _Value;

  public int ItemID => this._ItemID;

  public string Name => this._Name;

  public ItemType BuffType => this._BuffType;

  public int EventID => this._EventID;

  public int Value => this._Value;

  public override void OnAfterSerialized()
  {
  }
}
