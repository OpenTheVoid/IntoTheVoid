// Decompiled with JetBrains decompiler
// Type: TPSData.PetCaptureRankSht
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
public class PetCaptureRankSht : EERowData
{
  [SerializeField]
  private int _Level;
  [SerializeField]
  private int _MedalNumber;
  [SerializeField]
  private int _TotalMedalNumber;
  [SerializeField]
  private string _Tip;

  public int Level => this._Level;

  public int MedalNumber => this._MedalNumber;

  public int TotalMedalNumber => this._TotalMedalNumber;

  public string Tip => this._Tip;

  public override void OnAfterSerialized()
  {
  }
}
