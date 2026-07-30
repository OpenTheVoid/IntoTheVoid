// Decompiled with JetBrains decompiler
// Type: TPSData.ReactionConfigSht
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
public class ReactionConfigSht : EERowData
{
  [SerializeField]
  private string _ForwardSheet;
  [SerializeField]
  private string _ForwardPK;
  [SerializeField]
  private string _ForwardFK;
  [SerializeField]
  private string _ReverseSheet;
  [SerializeField]
  private string _ReversePK;
  [SerializeField]
  private string _ReverseFK;

  public string ForwardSheet => this._ForwardSheet;

  public string ForwardPK => this._ForwardPK;

  public string ForwardFK => this._ForwardFK;

  public string ReverseSheet => this._ReverseSheet;

  public string ReversePK => this._ReversePK;

  public string ReverseFK => this._ReverseFK;

  public override void OnAfterSerialized()
  {
  }
}
