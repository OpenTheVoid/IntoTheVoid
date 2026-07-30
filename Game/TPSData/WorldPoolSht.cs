// Decompiled with JetBrains decompiler
// Type: TPSData.WorldPoolSht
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
public class WorldPoolSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _ItemPoolPuny;
  [SerializeField]
  private int _ItemPoolOrdinary;
  [SerializeField]
  private int _ItemPoolElite;
  [SerializeField]
  private int _ItemPoolEpic;
  [SerializeField]
  private int _ItemPoolChest;

  public int ID => this._ID;

  public int ItemPoolPuny => this._ItemPoolPuny;

  public int ItemPoolOrdinary => this._ItemPoolOrdinary;

  public int ItemPoolElite => this._ItemPoolElite;

  public int ItemPoolEpic => this._ItemPoolEpic;

  public int ItemPoolChest => this._ItemPoolChest;

  public override void OnAfterSerialized()
  {
  }
}
