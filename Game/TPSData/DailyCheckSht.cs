// Decompiled with JetBrains decompiler
// Type: TPSData.DailyCheckSht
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
public class DailyCheckSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int[] _ItemPool;
  [SerializeField]
  private int[] _Fix;
  [SerializeField]
  private int[] _MinMax;
  [SerializeField]
  private int _OptionalBox;
  [SerializeField]
  private int _SkipCount;

  public int ID => this._ID;

  public int[] ItemPool => this._ItemPool;

  public int[] Fix => this._Fix;

  public int[] MinMax => this._MinMax;

  public int OptionalBox => this._OptionalBox;

  public int SkipCount => this._SkipCount;

  public override void OnAfterSerialized()
  {
  }
}
